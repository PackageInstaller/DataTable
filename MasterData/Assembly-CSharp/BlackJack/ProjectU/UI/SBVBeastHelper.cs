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
	public static SBSectHuanShouPrefabInstance GetPlayerHuanShouPrefabInstance(int p1)
	{
		Debug.Log("GetPlayerHuanShouPrefabInstance index" + p1);
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024dEe();
		if (p1 < 0 || p1 >= list.Count)
		{
			return null;
		}
		return list.get_Item(p1);
	}

	public static string HuanShouAttackRangeStr(this SBSectHuanShouPrefabInstance p1)
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(p1._0024jNe()).SkillSelectRange;
	}

	public static string HuanShouAttackRangeValue(this SBSectHuanShouPrefabInstance p1)
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(p1._0024jNe()).SkillSelectRange;
	}

	public static string HuanShouMoveRange(this SBSectHuanShouPrefabInstance p1)
	{
		return ((float)(int)(long)p1._0024INe() / 1000f).ToString(CultureInfo.CurrentCulture);
	}

	public static bool PlayerHasHuanShouPrefab()
	{
		return GameStaticVar.gamePlayer._0024oBD() >= 0;
	}

	public static void ChangeBeastInFormation(int p1, Action<bool> p2)
	{
		new SBSectHuanShouSaveFormationPrefabNetTask(p1).Send((SBSectHuanShouSaveFormationPrefabNetTask sBSectHuanShouSaveFormationPrefabNetTask) =>
		{
			if (sBSectHuanShouSaveFormationPrefabNetTask.Result != 0)
			{
				if (p2 != null)
				{
					p2(obj: false);
				}
			}
			else
			{
				bool obj = GameStaticVar.playerContext.SetHuanShouItemInFormation(BattleStaticVar.hostTeamControllerId, p1, out var _);
				if (p2 != null)
				{
					p2(obj);
				}
			}
		});
	}
}
