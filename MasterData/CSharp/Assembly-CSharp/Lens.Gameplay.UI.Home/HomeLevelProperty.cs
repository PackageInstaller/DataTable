using System.Collections.Generic;

namespace Lens.Gameplay.UI.Home;

public class HomeLevelProperty
{
	public class Comparer : IComparer<HomeLevelProperty>
	{
		public int Compare(HomeLevelProperty x, HomeLevelProperty y)
		{
			if (x == null)
			{
				return y?.Weight ?? 0;
			}
			if (y == null)
			{
				return x.Weight;
			}
			int weight = x.Weight;
			return weight.CompareTo(y.Weight);
		}
	}

	public readonly int Weight;

	public readonly string WordsKey;

	public readonly string Icon;

	public static readonly Comparer COMPARER = new Comparer();

	public HomeLevelProperty(int weight, string wordsKey, string icon)
	{
		Weight = weight;
		WordsKey = wordsKey;
		Icon = icon;
	}
}
