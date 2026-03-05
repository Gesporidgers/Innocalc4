using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks.Dataflow;
using Microsoft.UI.Xaml.Input;
using SharpProp;
using UnitsNet.NumberExtensions.NumberToAngle;
using UnitsNet.NumberExtensions.NumberToPressure;
using UnitsNet.NumberExtensions.NumberToRatio;
using UnitsNet.NumberExtensions.NumberToTemperature;
using UnitsNet.Units;

namespace Innocalc4
{
	public class Calc
	{
		IFluid water, frehon;
		const double eps3 = 0.2511886431509, eps2 = 2.5, phi = .825, g = 9.8;
		double i1, i0;
		public Calc(double t_water, double t_frehon, float P_frehon, FluidsList currentFreon)
		{
			water = new Fluid(FluidsList.Water).WithState(Input.Temperature(t_water.Kelvins()), Input.Quality(0.Percent()));
			frehon = new Fluid(currentFreon).WithState(Input.Temperature(t_frehon.Kelvins()), Input.Quality(0.Percent()));
		}
		public double c_DeltaT(int Q0, int G_water) => Q0 * 1000 / (G_water / 3600.0 * water.SpecificHeat.JoulesPerKilogramKelvin * water.Density.Value);

		public double c_ThetaM(double Dt, int Tw1, double Tw2, int T_boil) => (Dt) / double.Log((Tw1 - T_boil) / (Tw2 - T_boil));

		public double c_Ssect(float d, float phi) => double.Pi * (d / 2) * (d / 2) * (phi / 360.0) - ((d * d * double.Sin(phi.Degrees().Radians)) / 8);
		public double c_Slive(float d_in, float d_core, int n_ch, double s_trap, double s_sect_out, double s_sect_in) => (double.Pi * (d_in * d_in - d_core * d_core) / 4)
																														 - n_ch *
																														 (s_trap + s_sect_out - s_sect_in);
		public double c_Length(int n_ch, float phi, float d) => ((360.0 / n_ch - phi) * double.Pi * (d / 2)) / 180;

		public double c_DeltaEntalpy(int t_boil, int t_cond)
		{
			i1 = frehon.DewPointAt(t_boil.DegreesCelsius()).Enthalpy.JoulesPerKilogram;
			i0 = frehon.WithState(Input.Temperature(t_cond.DegreesCelsius()), Input.Quality(0.Percent())).Enthalpy.JoulesPerKilogram;
			return  i1 - i0;
		}

		public double I1 => i1;
		public double I0 => i0;

		public double c_frehon_speed(double G, int n, double S_live) => G / (n * S_live * frehon.Density.Value);
		/// <summary>
		/// Расчёт числа Рейнольдса в зависимости от типа жидкости
		/// </summary>
		/// <param name="Speed">Скорость жидкости</param>
		/// <param name="d">Диаметр</param>
		/// <param name="type">0 - Вода
		///					   1 - Фреон</param>
		public double c_Reynolds(double Speed, double d, ushort type)
		{
			switch (type)
			{
				case 0: return Speed * d / water.KinematicViscosity.Value.SquareMetersPerSecond;
				case 1: return Speed * d / frehon.KinematicViscosity.Value.SquareMetersPerSecond;
				default: throw new ArgumentException("Type must be 0 or 1");
			}
		}

		public (double,double,double,double) c_Nusselt(float s1, float d, double Re)
		{
			double a1 = s1 / d;
			double b1 = a1 * (double.Sqrt(3) / 2);
			double C11 = .36 * double.Pow((a1 / b1), .2);
			double Pr = water.Prandtl.Value;
			return (C11 * double.Pow(Re, .6) * double.Pow(Pr, .36),a1,b1,C11);
		}

		public double c_alpha(double Nu, float d_out) => Nu * water.Conductivity.Value.WattsPerMeterKelvin / d_out;
		public double WaterDensity => water.Density.Value;
		public double WaterC => water.SpecificHeat.JoulesPerKilogramKelvin;
		public double Water_KinVisc => water.KinematicViscosity.Value.SquareMetersPerSecond;
		public double Water_Lambda => water.Conductivity.Value.WattsPerMeterKelvin;
		public double Water_Prandl => water.Prandtl.Value;
		public double freon_Density => frehon.Density.Value;
		public double freon_KinVisc => frehon.KinematicViscosity.Value.SquareMetersPerSecond;
		public double freon_Lambda => frehon.Conductivity.Value.WattsPerMeterKelvin;
		public double freon_DynVisc => frehon.DynamicViscosity.Value.PascalSeconds;


		public double c_M1(double F_out, double d_out, double l2) => double.Round(0.75 * double.Sqrt((.75 * F_out) / ((d_out * .001) * l2)));
		public double c_Flive(int Q0, double dT, int V) => Q0 / (dT * water.SpecificHeat.JoulesPerKilogramKelvin * water.Density.Value * V);
		public double c_Nequ(int n11, float s1) => double.Round(1.04 * (double.Sqrt(double.Pi) / 2) * double.Sqrt(n11) *
																double.Sqrt((s1) /
																(s1 * (double.Sqrt(3) / 2))));
		public double c_Lper(double Flive, double Nequ, float s1, float d_out) => Flive / (Nequ * (s1 - d_out));
		public double c_QtyPer(double Lper, double l2) => double.Round(l2 / Lper);
		public double c_deltaP(double QtyPer)
		{
			double a = water.Density.Value / 2;
			double b = eps3 + (QtyPer + 2) * eps2;
			return a * b;
		}
		public double c_deltaP_st(double H) => H * g * frehon.Density.Value * (1 - phi);
		public double c_deltaP_u(double frehon_speed, double T_Boil)
		{
			return double.Pow(frehon_speed * frehon.Density.Value, 2) / (2 * frehon.DewPointAt(T_Boil.DegreesCelsius()).Density.Value);
		}
		public double c_Eps1(double Re_fr) => 0.3164 / double.Pow(Re_fr, .25);
		public double c_deltaP_tr(double l2, double T_Boil, double d_h, double frehon_speed, double eps1) =>
								eps1 * (l2 / d_h) * c_deltaP_u(frehon_speed, T_Boil) * .8;
		public double c_deltaP_M(double frehon_speed, double l2, double T_Boil, double d_h) => .05 * c_deltaP_u(frehon_speed, T_Boil) * (l2 / d_h) * phi;
	}

}