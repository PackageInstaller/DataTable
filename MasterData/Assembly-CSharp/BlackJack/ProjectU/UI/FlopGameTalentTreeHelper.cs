using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FlopGameTalentTreeHelper
{
	public static bool CheckOpen(bool p1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGateTalentTree, p1))
		{
			return false;
		}
		return true;
	}

	public static void CheckNodeViewsCfg(Transform p1)
	{
		for (int i = 0; i < p1.childCount; i++)
		{
			Transform child = p1.GetChild(i);
			string name = child.name;
			if (name.StartsWith("Group"))
			{
				child.Find("Line").SetActiveSafely(p2: true);
				CheckNodeViewsCfg(child);
			}
			else
			{
				if (!name.StartsWith("ItemButton"))
				{
					continue;
				}
				FlopGameTalentTreeNodeView component = child.gameObject.GetComponent<FlopGameTalentTreeNodeView>();
				bool flag = (bool)component && component.FacultyCfg != null;
				child.gameObject.SetActive(flag);
				if (child.parent.name.StartsWith("Group"))
				{
					Transform transform = child.parent.Find("Line");
					if (!flag)
					{
						transform.SetActiveSafely(p2: false);
					}
					if (name == "ItemButton2" && (bool)component)
					{
						component.BottomLine = transform;
					}
				}
			}
		}
	}

	public static bool UpdateTalentTreeEntryRedPoint(GameObject p1)
	{
		bool flag = HasTalentTreeEntryRedPoint();
		p1.SetActiveSafely(flag);
		return flag;
	}

	public static bool HasTalentTreeEntryRedPoint()
	{
		foreach (KeyValuePair<int, ConfigDataTearlessGateFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFacultyInfo())
		{
			if (HasTalentTreeNodeRedPoint(item.Value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasTalentTreeNodeRedPoint(ConfigDataTearlessGateFacultyInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int iD = p1.ID;
		if (string.IsNullOrEmpty(p1.UIPath))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024Kde(iD))
		{
			return false;
		}
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = GameStaticVar.gamePlayer._0024MeD(iD, out var _);
		if (configDataTearlessGateFacultyLevelInfo == null)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024oeD(configDataTearlessGateFacultyLevelInfo))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024UiD(configDataTearlessGateFacultyLevelInfo.NeedItems))
		{
			return false;
		}
		return true;
	}

	public static string GetLocName(this ConfigDataTearlessGateFacultyInfo p1, string p2 = "")
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameStrKey);
		}
		return p2;
	}

	public static string GetLocDesc(this ConfigDataTearlessGateFacultyLevelInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescStrKey);
		}
		return string.Empty;
	}

	public static string GetUnlockTips1(int p1)
	{
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTalentTree1), p1);
	}

	public static string GetUnlockTips2(string p1, int p2)
	{
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateTalentTree2), p1, p2);
	}
}
