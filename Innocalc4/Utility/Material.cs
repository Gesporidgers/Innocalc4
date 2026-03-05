using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Innocalc4
{
	public class Material : CollectionItem<Material>
	{
		public string? name {  get; set; }
		public float lambda { get; set; }

		public override List<Material> GetCollection() => new List<Material>
		{
			new Material
			{
				name = "Медь",
				lambda = 394f
			},
			new Material
			{
				name = "МНЖМЦ-30",
				lambda = 37f
			},
			new Material
			{
				name = "МНЖМЦ-10",
				lambda = 50f
			},
			new Material
			{
				name = "Нерж. Сталь",
				lambda = 15f
			},
			new Material
			{
				name = "Титан",
				lambda = 21.9f
			},
			new Material
			{
				name = "Сталь Углер.",
				lambda = 54f
			}
		};
	}
}