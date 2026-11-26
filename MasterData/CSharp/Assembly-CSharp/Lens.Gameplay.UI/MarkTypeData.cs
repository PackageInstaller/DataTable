using System;

namespace Lens.Gameplay.UI;

public class MarkTypeData : IComparable<MarkTypeData>
{
	public int mapPointType;

	public string mapIcon;

	public int mapPointCount;

	public bool isSelected;

	public int CompareTo(MarkTypeData other)
	{
		return mapPointType.CompareTo(other.mapPointType);
	}
}
