using System;
using System.Collections.Generic;

namespace CSnap.Client;

public class SettingVideoItemData : SettingChildItemData
{
	public ulong contentStr;

	public Action<bool> onClick;

	public List<int> iconList;

	public SettingVideoItemData()
	{
		UsePrefab = "SettingVideoItem";
	}
}
