using Microsoft.UI.Xaml.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.VisualStudio.TestTools.UnitTesting.AppContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using Innocalc4;
using System.Diagnostics;

namespace UnitTestApp1
{
	/// <summary>
	/// Тесты расчётного класса Calc, в соответствии с исходным расчётом
	/// </summary>
	[TestClass]
	public partial class UnitTest1
	{
		static Calc calc = new Calc(10 + 273, 0 + 273, 2.9282f);
		static double Dt, ThetaM, Tw2, S_trap, Ssect_in, Ssect_out, Flive, Length_out, Length_in, G_frehon, v_frehon,
			P1pr, Psumm, beta, hydro_d, dI, Re_fr, Re_w, Nu_w;
			
		static float phi_1 = 10.36f, phi_2 = 27.68f, sigma0 = 1.5f * .001f, sigma1 = 1.1f * .001f;
		static float d_in = 16.6f * .001f, d_core = 4.6f * .001f, h_rs = 6.033f * .001f, d_out = 18.5f * .001f, s1 = 24 * .001f;
		static int n_tubes = 112, n_ch = 10, t_buble = 273 + 0, t_cond = 40 + 273, Q0 = 363, G_water = 100;


		[TestMethod]
		public void Test_1()
		{
			Dt = calc.c_DeltaT(Q0, G_water);
			Debug.WriteLine(Dt);
			Tw2 = (10 + 273) - Dt;
			Assert.AreEqual(3.119, Dt, 1);
		}

		[TestMethod]
		public void Test_2()
		{
			ThetaM = calc.c_ThetaM(Dt, 10 + 273, Tw2, 0 + 273);
			Debug.WriteLine(ThetaM);
			Assert.AreEqual(8.344, ThetaM, 1);
		}
		[TestMethod]
		public void Test_3()
		{
			S_trap = (sigma0 + sigma1) / 2 * h_rs;
			Ssect_out = calc.c_Ssect(d_in, phi_1);
			Debug.WriteLine($"Sтрап: {S_trap}");
			Debug.WriteLine($"Sвнут: {Ssect_out}");
			Assert.AreEqual(3.388 * 0.00000001, Ssect_out, 0.00000002);
		}
		[TestMethod]
		public void Test_4()
		{
			Ssect_in = calc.c_Ssect(d_core, phi_2);
			Debug.WriteLine(Ssect_in);
			Assert.AreEqual(4.193 * 0.00000001, Ssect_in, 0.00000002);
		}

		[TestMethod]
		public void Test_5()
		{
			Flive = calc.c_Slive(d_in, d_core, n_ch, S_trap, Ssect_out, Ssect_in);
			Debug.WriteLine(Flive);
			Assert.AreEqual(1.215 * .0001f, Flive, .0002);
		}

		[TestMethod]
		public void Test_6()
		{
			Length_out = calc.c_Length(n_ch, phi_1, d_in);
			Debug.WriteLine(Length_out);
			Assert.AreEqual(3.714 * .001, Length_out, .001);
		}

		[TestMethod]
		public void Test_7()
		{
			Length_in = calc.c_Length(n_ch, phi_2, d_core);
			Debug.WriteLine(Length_in);
			Assert.AreEqual(3.34 * .0001, Length_in, .0001);
		}

		[TestMethod]
		public void Test_8()
		{
			P1pr = 2 * h_rs + Length_in + Length_out;
			Psumm = n_ch * P1pr;
			beta = Psumm / (double.Pi * d_out);
			hydro_d = 4 * Flive / Psumm;
			Debug.WriteLine(P1pr);
			Debug.WriteLine(Psumm);
			Debug.WriteLine(beta);
			Debug.WriteLine(hydro_d);
			Assert.AreEqual(2.773, beta, 1);
			Assert.AreEqual(3.017 * .001, hydro_d, .001);
		}

		[TestMethod]
		public void Test_9()
		{
			dI = calc.c_DeltaEntalpy(t_buble, t_cond);
			Debug.WriteLine(dI);
			Assert.AreEqual(180000, dI, 50000);
		}

		[TestMethod]
		public void Test_a()
		{
			
			G_frehon = Q0*1000 / dI;
			Debug.WriteLine(G_frehon);
			Assert.AreEqual(2.565, G_frehon, 1.5);
		}

		[TestMethod]
		public void Test_b()
		{
			v_frehon = calc.c_frehon_speed(G_frehon, n_tubes, Flive);
			Debug.WriteLine(v_frehon);
			Assert.AreEqual(0.146, v_frehon, 0.5);
		}

		[TestMethod]
		public void Test_c()
		{
			Re_fr = calc.c_Reynolds(v_frehon,hydro_d,1);
			Debug.WriteLine(Re_fr);
			Assert.AreEqual(2901, Re_fr, 1000);
		}

		[TestMethod]
		public void Test_d()
		{
			Re_w = calc.c_Reynolds(1, d_out,0); // Останется ли скорость воды 1 или нет?
			Debug.WriteLine(Re_w);
			Assert.AreEqual(14170,Re_w, 5000);
		}
		[TestMethod]
		public void Test_e()
		{
			Nu_w = calc.c_Nusselt(s1, d_out, Re_w); // Останется ли скорость воды 1 или нет?
			Debug.WriteLine(Nu_w);
			Assert.AreEqual(258.257,Nu_w,100);
		}
		// Use the UITestMethod attribute for tests that need to run on the UI thread.
	}
}
