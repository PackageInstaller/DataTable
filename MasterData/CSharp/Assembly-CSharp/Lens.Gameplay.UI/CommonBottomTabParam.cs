using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class CommonBottomTabParam : IClass
{
	public enum Style
	{
		White,
		Dark
	}

	public List<CommonBottomTabItemData> tabs = new List<CommonBottomTabItemData>();

	public int defaultSelectIndex;

	public Style style;

	public Action<int, CommonBottomTabItemData> onTabSelected;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		tabs?.Clear();
		defaultSelectIndex = 0;
		onTabSelected = null;
	}
}
