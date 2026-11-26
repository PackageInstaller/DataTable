using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;

namespace Lens.Gameplay.UI;

public class HomeLevelComparedData : IClass
{
	public class Comparer : IComparer<HomeLevelComparedData>
	{
		public int Compare(HomeLevelComparedData x, HomeLevelComparedData y)
		{
			if (x == null)
			{
				return (y?.Property?.Weight).GetValueOrDefault();
			}
			if (y == null)
			{
				return x.Property.Weight;
			}
			return -HomeLevelProperty.COMPARER.Compare(x.Property, y.Property);
		}
	}

	public int LatestLevel;

	public int OldLevel;

	public EHomeLevelPropertyType PropertyType;

	public HomeLevelProperty Property;

	public object OldValue;

	public object LatestValue;

	public string title;

	public static Comparer COMPARER = new Comparer();

	public bool IsSpacial
	{
		get
		{
			EHomeLevelPropertyType propertyType = PropertyType;
			return propertyType == EHomeLevelPropertyType.HomeTaskID || propertyType == EHomeLevelPropertyType.RewardTitle || propertyType == EHomeLevelPropertyType.BuildingNumMax;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		LatestLevel = 0;
		OldLevel = 0;
		LatestValue = null;
		OldValue = null;
		PropertyType = EHomeLevelPropertyType.Max;
		Property = null;
		title = null;
	}
}
