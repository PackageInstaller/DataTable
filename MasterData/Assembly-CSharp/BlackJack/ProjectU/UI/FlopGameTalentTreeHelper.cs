using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FlopGameTalentTreeHelper
{
	public static bool CheckOpen(bool _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGateTalentTree, _1))
		{
			return false;
		}
		return true;
	}

	public static void CheckNodeViewsCfg(Transform _1)
	{
		for (int i = 0; i < _1.childCount; i++)
		{
			Transform child = _1.GetChild(i);
			string name = child.name;
			if (name.StartsWith("Group"))
			{
				child.Find("Line").SetActiveSafely(_1: true);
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
						transform.SetActiveSafely(_1: false);
					}
					if (name == "ItemButton2" && (bool)component)
					{
						component.BottomLine = transform;
					}
				}
			}
		}
	}

	public static bool UpdateTalentTreeEntryRedPoint(GameObject _1)
	{
		bool flag = HasTalentTreeEntryRedPoint();
		_1.SetActiveSafely(flag);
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

	public static bool HasTalentTreeNodeRedPoint(ConfigDataTearlessGateFacultyInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int iD = _1.ID;
		if (string.IsNullOrEmpty(_1.UIPath))
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024rWD(iD))
		{
			return false;
		}
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = GameStaticVar.gamePlayer._0024AYd(iD, out var _);
		if (configDataTearlessGateFacultyLevelInfo == null)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024cYd(configDataTearlessGateFacultyLevelInfo))
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024ucD(configDataTearlessGateFacultyLevelInfo.NeedItems))
		{
			return false;
		}
		return true;
	}

	public static string GetLocName(this ConfigDataTearlessGateFacultyInfo _1, string _1 = "")
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameStrKey);
		}
		return _1;
	}

	public static string GetLocDesc(this ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.DescStrKey);
		}
		return string.Empty;
	}

	public static string GetUnlockTips1(int _1)
	{
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTalentTree1), _1);
	}

	public static string GetUnlockTips2(string _1, int _1)
	{
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateTalentTree2), _1, _1);
	}
}
