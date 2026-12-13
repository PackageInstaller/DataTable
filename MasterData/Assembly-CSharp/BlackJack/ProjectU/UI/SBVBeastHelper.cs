using System;
using System.Collections.Generic;
using System.Globalization;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public static class SBVBeastHelper
{
	public static SBSectHuanShouPrefabInstance GetPlayerHuanShouPrefabInstance(int _1)
	{
		Debug.Log("GetPlayerHuanShouPrefabInstance index" + _1);
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024WXD();
		if (_1 < 0 || _1 >= list.Count)
		{
			return null;
		}
		return list.get_Item(_1);
	}

	public static string HuanShouAttackRangeStr(this SBSectHuanShouPrefabInstance _1)
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(_1._0024ige()).SkillSelectRange;
	}

	public static string HuanShouAttackRangeValue(this SBSectHuanShouPrefabInstance _1)
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(_1._0024ige()).SkillSelectRange;
	}

	public static string HuanShouMoveRange(this SBSectHuanShouPrefabInstance _1)
	{
		return ((float)(int)(long)_1._0024Hge() / 1000f).ToString(CultureInfo.CurrentCulture);
	}

	public static bool PlayerHasHuanShouPrefab()
	{
		return GameStaticVar.gamePlayer._0024cwd() >= 0;
	}

	public static void ChangeBeastInFormation(int _1, Action<bool> _1)
	{
		new SBSectHuanShouSaveFormationPrefabNetTask(_1).Send((SBSectHuanShouSaveFormationPrefabNetTask sBSectHuanShouSaveFormationPrefabNetTask) =>
		{
			if (sBSectHuanShouSaveFormationPrefabNetTask.Result != 0)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				bool obj = GameStaticVar.playerContext.SetHuanShouItemInFormation(BattleStaticVar.hostTeamControllerId, _1, out var _);
				if (_1 != null)
				{
					_1(obj);
				}
			}
		});
	}
}
