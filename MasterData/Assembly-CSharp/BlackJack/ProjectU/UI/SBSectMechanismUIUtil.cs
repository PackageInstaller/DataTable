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
			int  = 0;
			bool flag2 = GameStaticVar.gamePlayer._0024Fde(value.ID, out );
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM_ORGANSURGERY_ORGANSURGERYITEM), value.ID.ToString());
			Singleton<RedPointSystem>.Instance._0024ppb(text, (flag2 & flag) ? 1 : 0);
			if (flag2)
			{
				result = true;
			}
		}
		foreach (ConfigDataSelfBuildSectOrganInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganInfo().Values)
		{
			int _2 = 0;
			SBSectOrganInfo sBSectOrganInfo = GameStaticVar.gamePlayer._0024jde(value2.ID);
			bool flag3 = sBSectOrganInfo != null && SelfBuildSectHelper._0024xlb(value2.ID, sBSectOrganInfo.Level) != null && GameStaticVar.gamePlayer._0024Gde(value2.ID, out _2);
			string text2 = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM_ORGAN_ORGANITEM), value2.ID.ToString());
			Singleton<RedPointSystem>.Instance._0024ppb(text2, (flag3 & flag) ? 1 : 0);
			if (flag3)
			{
				result = true;
			}
		}
		if (!flag)
		{
			string text3 = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SBSECT_MECHANISM));
			Singleton<RedPointSystem>.Instance._0024ppb(text3, 0);
			return false;
		}
		return result;
	}

	public static List<int> GetOrganMaxLevelSkill(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganInfo(_1) == null)
		{
			return new List<int>();
		}
		List<ConfigDataSelfBuildSectOrganLevelInfo> organLevelConfigList = GetOrganLevelConfigList(_1);
		if (organLevelConfigList.Any())
		{
			return new List<int>(organLevelConfigList.Last().SkillIdList);
		}
		return new List<int>();
	}

	public static List<ConfigDataSelfBuildSectOrganLevelInfo> GetOrganLevelConfigList(int _1)
	{
		List<ConfigDataSelfBuildSectOrganLevelInfo> list = new List<ConfigDataSelfBuildSectOrganLevelInfo>();
		foreach (ConfigDataSelfBuildSectOrganLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo().Values)
		{
			if (value.OrganId == _1)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo, ConfigDataSelfBuildSectOrganLevelInfo configDataSelfBuildSectOrganLevelInfo2) => configDataSelfBuildSectOrganLevelInfo.OrganLevel - configDataSelfBuildSectOrganLevelInfo2.OrganLevel);
		return list;
	}

	public static ConfigDataSelfBuildSectOrganLevelInfo GetOrganLevelConfig(int _1, int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectOrganLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectOrganLevelInfo())
		{
			ConfigDataSelfBuildSectOrganLevelInfo value = item.Value;
			if (value.OrganId == _1 && value.OrganLevel == _1)
			{
				return value;
			}
		}
		return null;
	}

	public static int GetOrganLevel(int _1)
	{
		if (!IsOrganUnlock(_1))
		{
			return 0;
		}
		return GameStaticVar.gamePlayer._0024jde(_1).Level;
	}

	public static bool IsOrganUnlock(int _1)
	{
		return GameStaticVar.gamePlayer._0024jde(_1) != null;
	}

	public static SkillTypeEnum GetSkillType(int _1)
	{
		if (_1 == 0)
		{
			return SkillTypeEnum.PositiveSkill;
		}
		if (_1 < 64100001)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null)
			{
				return SkillTypeEnum.PositiveSkill;
			}
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo != null)
			{
				return SkillTypeEnum.PassiveSkill;
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo2 != null)
			{
				return SkillTypeEnum.PassiveSkill;
			}
		}
		return SkillTypeEnum.PositiveSkill;
	}

	public static string GetSkillIconPath(int _1)
	{
		if (_1 == 0)
		{
			return string.Empty;
		}
		SkillTypeEnum skillType = GetSkillType(_1);
		string result = string.Empty;
		switch (skillType)
		{
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			result = ((configDataSkillInfo != null) ? configDataSkillInfo.Icon : string.Empty);
			break;
		}
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			result = ((configDataPassiveSkillInfo != null) ? configDataPassiveSkillInfo.Icon : string.Empty);
			break;
		}
		}
		return result;
	}

	public static void ShowSkillDescLink(string _1, string _1, GameObject _1)
	{
		if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			SBSectMechanismOrganSkillUITask.StartUITaskForCommonSkill(null, num, GetSkillType(num));
		}
		else if (_1.Equals("buff"))
		{
			int num2 = int.Parse(_1);
			SBSectMechanismOrganSkillUITask.StartUITaskForCommonSkill(null, 0, SkillTypeEnum.PassiveSkill, num2);
		}
	}

	public static void SetOrganTypeState(CommonUIStateController _1, SBSectOrganType _1)
	{
		switch (_1)
		{
		case SBSectOrganType.SBSectOrganType_Organ:
			_1.SetToUIStateExtra("Organ");
			break;
		case SBSectOrganType.SBSectOrganType_Trap:
			_1.SetToUIStateExtra("Trap");
			break;
		case SBSectOrganType.SBSectOrganType_JuMa:
			_1.SetToUIStateExtra("Organ");
			break;
		case SBSectOrganType.SBSectOrganType_Flag:
			_1.SetToUIStateExtra("Shouyu");
			break;
		}
	}
}
