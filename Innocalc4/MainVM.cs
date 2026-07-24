using Innocalc2.Utility;
using Innocalc4.Utility;
using LiveChartsCore.Motion;
using MathNet.Numerics.Integration;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitsNet.NumberExtensions.NumberToLeakRate;
using UnitsNet.NumberExtensions.NumberToTemperature;

namespace Innocalc4
{
	public class MainVM : BindHelper
	{
		private Calc calc;
		private int _t_w1, _t_boil, _t_cond, _q0, _g_water, _n_ch, _n_tubes, _n_hod;
		private float _p_boil, _phi_1, _phi_2, _sigma_0, _sigma_1;
		private float _d_in, _d_out, _d_core, _h_rs, _s1;
		private double _l2, _lper, _deltaP_w, _summaryDeltaP;
		private int _qtyPer, _dBig, _n11;
		private Visibility _outputVisibility;
		private Material _selectedMat = new Material();
		private Freon _selectedFreon = new Freon();

		private Dictionary<string, string> TexData;

		public int TW1
		{
			get => _t_w1;
			set
			{
				_t_w1 = value;
				OnPropertyChanged(nameof(TW1));
			}
		}
		public int TBoil
		{
			get => _t_boil;
			set
			{
				_t_boil = value;
				OnPropertyChanged(nameof(TBoil));
			}
		}
		public int TCond
		{
			get => _t_cond;
			set
			{
				_t_cond = value;
				OnPropertyChanged(nameof(TCond));
			}
		}
		public int Q0
		{
			get => _q0;
			set
			{
				_q0 = value;
				OnPropertyChanged(nameof(Q0));
			}
		}
		public int G_water
		{
			get => _g_water;
			set
			{
				_g_water = value;
				OnPropertyChanged(nameof(G_water));
			}
		}
		public int N_ch
		{
			get => _n_ch;
			set
			{
				_n_ch = value;
				OnPropertyChanged(nameof(N_ch));
			}
		}
		public int N_tubes
		{
			get => _n_tubes;
			set
			{
				_n_tubes = value;
				OnPropertyChanged(nameof(N_tubes));
			}
		}
		public int N_hod
		{
			get => _n_hod;
			set
			{
				_n_hod = value;
				OnPropertyChanged(nameof(N_hod));
			}
		}

		public float P_boil
		{
			get => _p_boil;
			set
			{
				_p_boil = value;
				OnPropertyChanged(nameof(P_boil));
			}
		}
		public float Phi1
		{
			get => _phi_1;
			set
			{
				_phi_1 = value;
				OnPropertyChanged(nameof(Phi1));
			}
		}
		public float Phi2
		{
			get => _phi_2;
			set
			{
				_phi_2 = value;
				OnPropertyChanged(nameof(Phi2));
			}
		}
		public float Sigma0
		{
			get => _sigma_0;
			set
			{
				_sigma_0 = value;
				OnPropertyChanged(nameof(Sigma0));
			}
		}
		public float Sigma1
		{
			get => _sigma_1;
			set
			{
				_sigma_1 = value;
				OnPropertyChanged(nameof(Sigma1));
			}
		}

		public float D_in
		{
			get => _d_in;
			set
			{
				_d_in = value;
				OnPropertyChanged(nameof(D_in));
			}
		}
		public float D_out
		{
			get => _d_out;
			set
			{
				_d_out = value;
				OnPropertyChanged(nameof(D_out));
			}
		}
		public float D_core
		{
			get => _d_core;
			set
			{
				_d_core = value;
				OnPropertyChanged(nameof(D_core));
			}
		}
		public float H_rs
		{
			get => _h_rs;
			set
			{
				_h_rs = value;
				OnPropertyChanged(nameof(H_rs));
			}
		}
		public float S1
		{
			get => _s1;
			set
			{
				_s1 = value;
				OnPropertyChanged(nameof(S1));
			}
		}

		public Material SelectedMat
		{
			get => _selectedMat;
			set
			{
				if (_selectedMat.name != value.name)
				{
					_selectedMat = value;
					OnPropertyChanged(nameof(SelectedMat));
				}
			}
		}

		public Freon SelectedFreon
		{
			get => _selectedFreon;
			set
			{
				if (_selectedFreon.name != value.name)
				{
					_selectedFreon = value;
					OnPropertyChanged(nameof(SelectedFreon));
				}
			}
		}

		public List<Material> Materials => _selectedMat.GetCollection();
		public List<Freon> Freons => _selectedFreon.GetCollection();

		/*OUTPUT*/
		public double L2
		{
			get => _l2;
			set
			{
				_l2 = value;
				OnPropertyChanged(nameof(L2));
			}
		}
		public double LPer
		{
			get => _lper;
			set
			{
				_lper = value;
				OnPropertyChanged(nameof(LPer));
			}
		}
		public double DeltaPW
		{
			get => _deltaP_w;
			set
			{
				_deltaP_w = value;
				OnPropertyChanged(nameof(DeltaPW));
			}
		}
		public double SummaryDeltaP
		{
			get => _summaryDeltaP;
			set
			{
				_summaryDeltaP = value;
				OnPropertyChanged(nameof(SummaryDeltaP));
			}
		}
		public int QtyPer
		{
			get => _qtyPer;
			set
			{
				_qtyPer = value;
				OnPropertyChanged(nameof(QtyPer));
			}
		}
		public int D
		{
			get => _dBig;
			set
			{
				_dBig = value;
				OnPropertyChanged(nameof(D));
			}
		}
		public int N11
		{
			get => _n11;
			set
			{
				_n11 = value;
				OnPropertyChanged(nameof(N11));
			}
		}

		public Visibility OutputVisibility
		{
			get => _outputVisibility;
			set
			{
				_outputVisibility = value;
				OnPropertyChanged(nameof(OutputVisibility));
			}
		}

		public MainVM()
		{
			OutputVisibility = Visibility.Collapsed;
		}

		public async void DoCalculation()
		{
			double Dt, ThetaM, Tw2, S_trap, Ssect_in, Ssect_out, Slive, Length_out, Length_in, G_frehon, v_frehon,
			P1pr, Psumm, beta, hydro_d, dI, Re_fr, Re_w, Nu_w, alpha_w;
			calc = new Calc(TW1.DegreesCelsius().Kelvins, TBoil.DegreesCelsius().Kelvins, (float)P_boil, SelectedFreon.index);
			Dt = calc.c_DeltaT(Q0, G_water);
			Tw2 = (TW1 + 273.15) + Dt;
			ThetaM = calc.c_ThetaM(Dt, TW1 + 273, Tw2, TBoil + 273);
			S_trap = ((Sigma0 + Sigma1) * .001) / 2 * (H_rs * .001);
			Ssect_out = calc.c_Ssect(D_in * .001f, Phi1);

			Ssect_in = calc.c_Ssect(D_core * .001f, Phi2);
			Slive = calc.c_Slive(D_in * .001f, D_core * .001f, N_ch, S_trap, Ssect_out, Ssect_in);

			Length_out = calc.c_Length(N_ch, Phi1, D_in * .001f);
			Length_in = calc.c_Length(N_ch, Phi2, D_core * .001f);
			P1pr = 2 * (H_rs * .001) + Length_in + Length_out;
			Psumm = N_ch * P1pr;
			beta = Psumm / (double.Pi * (D_out * .001));
			hydro_d = 4 * Slive / Psumm;
			dI = calc.c_DeltaEntalpy(TBoil, TCond);
			G_frehon = Q0 * 1000 / dI;
			v_frehon = calc.c_frehon_speed(G_frehon, N_tubes, Slive);
			Re_w = calc.c_Reynolds(1, D_out * .001, 0); // Останется ли скорость воды 1 или нет?
			Re_fr = calc.c_Reynolds(v_frehon, hydro_d, 1); // Останется ли скорость воды 1 или нет?
			var temp = calc.c_Nusselt(S1 * .001f, D_out * .001f, Re_w);
			Nu_w = temp.Item1; // Останется ли скорость воды 1 или нет?
			alpha_w = calc.c_alpha(Nu_w, D_out * .001f);
			double siglam = ((Sigma0 * .001 + Sigma1 * .001) / 2) / SelectedMat.lambda;
			PlotWindow plot = new PlotWindow(ThetaM, beta, alpha_w, .25 * .001, v_frehon, calc.WaterDensity, hydro_d, TBoil, siglam);
			plot.Activate();
			double theta_a = plot.Root;
			double F_inner = Q0 * 1000 / plot.qfnar;
			double l_pipe = F_inner / (double.Pi * D_out * .001);
			double l1 = l_pipe / N_tubes;
			double l2 = l1 / N_hod;
			L2 = l2;
			int n11 = N_tubes * N_hod;
			N11 = n11;
			double M1 = calc.c_M1(F_inner, D_out, l2);
			double D = S1 * M1;
			this.D = (int)D;
			double FLive = calc.c_Flive(Q0 * 1000, Dt, 1);
			int n_treq = (int)(calc.c_Nequ(n11, S1 * .001f));
			double l_per = calc.c_Lper(FLive, n_treq, S1 * .001f, D_out * .001f);
			LPer = l_per;
			int z_per = (int)(calc.c_QtyPer(l_per, l2));
			QtyPer = z_per;
			double dP = calc.c_deltaP(z_per);
			DeltaPW = dP;
			double H = D + 200;
			double P_dfst = calc.c_deltaP_st(H * .001);
			double P_dfy = calc.c_deltaP_u(v_frehon, TBoil);
			double eps1 = calc.c_Eps1(Re_fr);
			double P_dftr = calc.c_deltaP_tr(l2, TBoil, hydro_d, v_frehon, eps1);
			double P_dfm = calc.c_deltaP_M(v_frehon, l2, TBoil, hydro_d);
			double Summary_deltaP = P_dfm + P_dfst + P_dftr + P_dfy;
			this.SummaryDeltaP = Summary_deltaP;
			OutputVisibility = Visibility.Visible;
			await Task.Run(() =>
			{
				TexData = new Dictionary<string, string> {
					{"<<frehon>>", SelectedFreon.name},
					{"<<Q0>>", Q0.ToString() },
					{ "<<Twater>>",  TW1.ToString()},
					{ "<<Gwater>>",  G_water.ToString() },
					{ "<<c_w>>",  calc.WaterC.ToString("F1")},
					{ "<<rho_w>>", calc.WaterDensity.ToString("F1") },
					{ "<<rho_fr>>",  calc.freon_Density.ToString("F2")},
					{ "<<v_w>>",  calc.Water_KinVisc.ToString("e3")},
					{ "<<v_fr>>",  calc.freon_KinVisc.ToString("e3")},
					{ "<<lambda_w>>", calc.Water_Lambda.ToString("F3") },
					{ "<<lambda_fr>>", calc.freon_Lambda.ToString("F3") },
					{ "<<mu_fr>>",  calc.freon_DynVisc.ToString("E2")},
					{ "<<Dt>>",  Dt.ToString("F1")},
					{ "<<Tw2>>",  Tw2.Kelvins().DegreesCelsius.ToString("F1")},
					{ "<<Tboil>>", TBoil.ToString() },
					{ "<<Dout>>",  D_out.ToString("F")},
					{ "<<Din>>",  D_in.ToString("F")},
					{ "<<Ntubes>>",  N_tubes.ToString()},
					{ "<<Nch>>",  N_ch.ToString()},
					{ "<<sig0>>",  Sigma0.ToString()},
					{ "<<sig1>>",  Sigma1.ToString()},
					{ "<<s1>>", S1.ToString() },
					{ "<<Dcore>>",  D_core.ToString()},
					{ "<<Hcore>>",  H_rs.ToString()},
					{ "<<phi1>>",  Phi1.ToString()},
					{ "<<phi2>>",  Phi2.ToString()},
					{ "<<s_tr>>",  S_trap.ToString("e3")},
					{ "<<Ssect_in>>",  Ssect_in.ToString("e3")},
					{ "<<Ssect_out>>", Ssect_out.ToString("e3") },
					{ "<<Slive>>",  Slive.ToString("e3")},
					{ "<<Length_out>>",  Length_out.ToString("e3")},
					{ "<<Length_in>>",  Length_in.ToString("e2")},
					{ "<<P1pr>>",  P1pr.ToString("F3")},
					{ "<<Psumm>>",  Psumm.ToString("F3")},
					{ "<<beta>>",  beta.ToString("F3")},
					{ "<<hydro_d>>",  hydro_d.ToString("e3")},
					{ "<<Ent1>>",  calc.I1.ToString("e3")},
					{ "<<Ent0>>",  calc.I0.ToString("e3")},
					{ "<<G_fr>>",  G_frehon.ToString("F3")},
					{ "<<speed_fr>>",  v_frehon.ToString("F3")},
					{ "<<Re_w>>",  Re_w.ToString("F0")},
					{ "<<Re_fr>>",  Re_fr.ToString("F0")},
					{ "<<Pr_w>>",  calc.Water_Prandl.ToString("F3")},
					{ "<<a_1>>",  temp.Item2.ToString("F3")},
					{ "<<b_1>>",  temp.Item3.ToString("F3")},
					{ "<<c_1>>",  temp.Item4.ToString("F3")},
					{ "<<Nu_w>>", Nu_w.ToString("F2")},
					{ "<<alpha_w>>",  alpha_w.ToString("F2")},
					{ "<<lambda_wall>>",  SelectedMat.lambda.ToString()},
					{ "<<theta_a>>",  theta_a.ToString("F2")},
					{ "<<q_ha>>",  plot.qfnar.ToString("F0")},
					{ "<<Finner>>", F_inner.ToString("F3")},
					{ "<<len_tr>>",  l_pipe.ToString("F2")},
					{ "<<n_hod>>",  N_hod.ToString()},
					{ "<<l_1>>", l1.ToString("F2") },
					{ "<<l_2>>", l2.ToString("F2")},
					{ "<<n_11>>", N11.ToString()},
					{ "<<M1>>",  M1.ToString()},
					{ "<<D>>", D.ToString() },
					{ "<<Flive>>",  FLive.ToString("F3")},
					{ "<<n_treq>>",  n_treq.ToString("F0")},
					{ "<<Lper>>",  LPer.ToString("F3")},
					{ "<<QtyPer>>", QtyPer.ToString() },
					{ "<<dP>>", dP.ToString("E3") },
					{ "<<Dplushunded>>",  H.ToString()},
					{ "<<dP_dfst>>",  P_dfst.ToString("e3")},
					{ "<<dP_dfy>>",  P_dfy.ToString("e3")},
					{ "<<dP_dftr>>", P_dftr.ToString("e3") },
					{ "<<dP_dfm>>",  P_dfm.ToString("e3")},
					{ "<<dP_summ>>", SummaryDeltaP.ToString("e3") }
				};
			});
		}
		public void OpenTexGenerator()
		{
			GeneratorWindow generatorWindow = new GeneratorWindow(TexData);
			generatorWindow.Activate();
		}
	}
}