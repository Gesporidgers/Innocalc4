using SharpProp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innocalc4.Utility
{
	public class Freon : CollectionItem<Freon>
	{
		public string name {  get; set; }
		public FluidsList index { get; set; }

		public override List<Freon> GetCollection() => new List<Freon>
		{
			new Freon
			{
				index = FluidsList.R134a,
				name = "R134a"
			},
			new Freon
			{
				index = FluidsList.R404A,
				name = "R404a"
			},
			new Freon
			{
				index = FluidsList.R12,
				name = "R12"
			},
			new Freon
			{
				index = FluidsList.R22,
				name = "R22"
			},
			new Freon
			{
				index = FluidsList.R410A,
				name = "R410a"
			},
			new Freon
			{
				index = FluidsList.R410B,
				name = "R410b"
			},
			new Freon
			{
				index = FluidsList.R717,
				name = "R717"
			},
			new Freon
			{
				index = FluidsList.R407C,
				name = "R407C"
			},
			new Freon
			{
				index = FluidsList.R407A,
				name = "R407A"
			},
			new Freon
			{
				index = FluidsList.R407B,
				name = "R407B"
			}
		};
	}
}
