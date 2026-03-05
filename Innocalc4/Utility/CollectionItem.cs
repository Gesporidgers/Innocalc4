using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Innocalc4
{
	public abstract class CollectionItem<T>
	{
		abstract public List<T> GetCollection();
	}
}