using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class SettingWindowSubPageData
{
	public bool subPageNeedRoleShowPanel;

	public ulong subPageName;

	public string iconPath;

	public Func<bool> refreshRedDotFunc;

	public string redDot;

	public int redParam;

	public Func<int, int> redCustomRefreshFunc;

	public List<SettingItemData> itemDataList;
}
