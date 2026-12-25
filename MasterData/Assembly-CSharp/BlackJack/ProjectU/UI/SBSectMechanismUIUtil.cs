using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class SBSectMechanismUIUtil
{
	public static string GetSecretOrganSurgeryIconPath => "Assets/GameProject/RuntimeAssets/UI/UIImage/SBVBeastImage_ABS/Organ/Jiguan_25.png@Jiguan_25";

	public static bool UpdateRedPoint()
	{
		bool flag = SBSectHomeUIUtil.IsOnSeason();
		bool result = false;
		foreach (ConfigDataSelfBuildSectOrganSurgeryInfo value in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganSurgeryInfo().Values)
		{
			int p = 0;
			bool flag2 = GameStaticVar.gamePlayer._0024oee(value.ID, out p);
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM_ORGANSURGERY_ORGANSURGERYITEM), value.ID.ToString());
			Singleton<RedPointSystem>.Instance._0024WPb(p2, (flag2 & flag) ? 1 : 0);
			if (flag2)
			{
				result = true;
			}
		}
		foreach (ConfigDataSelfBuildSectOrganInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo().Values)
		{
			int p3 = 0;
			SBSectOrganInfo sBSectOrganInfo = GameStaticVar.gamePlayer._0024Ree(value2.ID);
			bool flag3 = sBSectOrganInfo != null && SelfBuildSectHelper._0024dmb(value2.ID, sBSectOrganInfo.Level) != null && GameStaticVar.gamePlayer._0024pee(value2.ID, out p3);
			string p4 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM_ORGAN_ORGANITEM), value2.ID.ToString());
			Singleton<RedPointSystem>.Instance._0024WPb(p4, (flag3 & flag) ? 1 : 0);
			if (flag3)
			{
				result = true;
			}
		}
		if (!flag)
		{
			string p5 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM));
			Singleton<RedPointSystem>.Instance._0024WPb(p5, 0);
			return false;
		}
		return result;
	}

	public static List<int> GetOrganMaxLevelSkill(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(p1) == null)
		{
			return new List<int>();
		}
		List<ConfigDataSelfBuildSectOrganLevelInfo> organLevelConfigList = GetOrganLevelConfigList(p1);
		if (organLevelConfigList.Any())
		{
			return new List<int>(organLevelConfigList.Last().SkillIdList);
		}
		return new List<int>();
	}

	public static List<ConfigDataSelfBuildSectOrganLevelInfo> GetOrganLevelConfigList(int p1)
	{
		List<ConfigDataSelfBuildSectOrganLevelInfo> list = new List<ConfigDataSelfBuildSectOrganLevelInfo>();
		foreach (ConfigDataSelfBuildSectOrganLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo().Values)
		{
			if (value.OrganId == p1)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo, ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo2) => configDataSelfBuildSectOrganLevelInfo.OrganLevel - configDataSelfBuildSectOrganLevelInfo2.OrganLevel);
		return list;
	}

	public static ConfigDataSelfBuildSectOrganLevelInfo GetOrganLevelConfig(int p1, int p2)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo())
		{
			ConfigDataSelfBuildSectOrganLevelInfo value = item.Value;
			if (value.OrganId == p1 && value.OrganLevel == p2)
			{
				return value;
			}
		}
		return null;
	}

	public static int GetOrganLevel(int p1)
	{
		if (!IsOrganUnlock(p1))
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024Ree(p1).Level;
	}

	public static bool IsOrganUnlock(int p1)
	{
		return GameStaticVar.gamePlayer._0024Ree(p1) != null;
	}

	public static SkillTypeEnum GetSkillType(int p1)
	{
		if (p1 == 0)
		{
			return SkillTypeEnum.PositiveSkill;
		}
		if (p1 < 64100001)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo != null)
			{
				return SkillTypeEnum.PositiveSkill;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			if (configDataPassiveSkillInfo != null)
			{
				return SkillTypeEnum.PassiveSkill;
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			if (configDataPassiveSkillInfo2 != null)
			{
				return SkillTypeEnum.PassiveSkill;
			}
		}
		return SkillTypeEnum.PositiveSkill;
	}

	public static string GetSkillIconPath(int p1)
	{
		if (p1 == 0)
		{
			return string.Empty;
		}
		SkillTypeEnum skillType = GetSkillType(p1);
		string result = string.Empty;
		switch (skillType)
		{
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			result = ((configDataSkillInfo != null) ? configDataSkillInfo.Icon : string.Empty);
			break;
		}
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			result = ((configDataPassiveSkillInfo != null) ? configDataPassiveSkillInfo.Icon : string.Empty);
			break;
		}
		}
		return result;
	}

	public static void ShowSkillDescLink(string p1, string p2, GameObject p3)
	{
		if (p1.Equals("skill"))
		{
			int num = int.Parse(p2);
			SBSectMechanismOrganSkillUITask.StartUITaskForCommonSkill(null, num, GetSkillType(num));
		}
		else if (p1.Equals("buff"))
		{
			int p4 = int.Parse(p2);
			SBSectMechanismOrganSkillUITask.StartUITaskForCommonSkill(null, 0, SkillTypeEnum.PassiveSkill, p4);
		}
	}

	public static void SetOrganTypeState(CommonUIStateController p1, SBSectOrganType p2)
	{
		switch (p2)
		{
		case SBSectOrganType.SBSectOrganType_Organ:
			p1.SetToUIStateExtra("Organ");
			break;
		case SBSectOrganType.SBSectOrganType_Trap:
			p1.SetToUIStateExtra("Trap");
			break;
		case SBSectOrganType.SBSectOrganType_JuMa:
			p1.SetToUIStateExtra("Organ");
			break;
		case SBSectOrganType.SBSectOrganType_Flag:
			p1.SetToUIStateExtra("Shouyu");
			break;
		}
	}
}
