using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class ReinforceHelper
{
	private static List<string> _0024Xcb;

	public static bool _0024RVb()
	{
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(BattleStaticVar.battleType);
	}

	public static bool _0024sVb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024rld(BattleStaticVar.battleType);
	}

	public static bool _0024SVb(int p1)
	{
		int p2 = 471;
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetConfigDataGameFunctionOpenInfo(p2);
		if (configDataGameFunctionOpenInfo == null || configDataGameFunctionOpenInfo.GameFunctionType != GameFunctionType.GameFunctionType_ReInforceSystem)
		{
			foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo())
			{
				if (item.Value.GameFunctionType == GameFunctionType.GameFunctionType_ReInforceSystem)
				{
					configDataGameFunctionOpenInfo = item.Value;
					break;
				}
			}
		}
		if (configDataGameFunctionOpenInfo == null)
		{
			return true;
		}
		if (configDataGameFunctionOpenInfo.OpenCondition.IsNullOrEmpty())
		{
			return true;
		}
		ConditionInfo conditionInfo = configDataGameFunctionOpenInfo.OpenCondition.get_Item(0);
		if (conditionInfo.CondType != ConditionType.ConditionType_PlayerLevel)
		{
			return true;
		}
		return conditionInfo.P1 <= p1;
	}

	public static int _0024tVb(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p1)?.CharId ?? 0;
	}

	public static int _0024TVb(int p1, int p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return 0;
		}
		foreach (int reInforceId in configDataCharacterInfo.ReInforceIds)
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(reInforceId);
			if (configDataCharacterReInforceInfo.Skill4Star == p2)
			{
				return 4;
			}
			if (configDataCharacterReInforceInfo.Skill56Star == p2)
			{
				return 5;
			}
		}
		return 0;
	}

	public static int _0024uVb(IStaticActor p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = p1._0024AiC();
		if (dictionary.IsNullOrEmpty())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1._0024IJC());
			if (configDataCharacterInfo == null)
			{
				return 0;
			}
			foreach (int reInforceId in configDataCharacterInfo.ReInforceIds)
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(reInforceId);
				if (configDataCharacterReInforceInfo != null)
				{
					return configDataCharacterReInforceInfo.GetSkillId(p1._0024xgC(), p2: true);
				}
			}
		}
		using (Dictionary<int, int>.Enumerator enumerator2 = dictionary.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current.Value;
			}
		}
		return 0;
	}

	public static bool _0024UVb(int p1)
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in BattleStaticVar.mainBattle._0024pvC(BattleStaticVar.hostTeamControllerId))
		{
			if (item.m_charId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public static string _0024vVb(ActorSign p1, int p2, string p3 = "")
	{
		int num = 9;
		if (_0024Xcb.IsNullOrEmpty())
		{
			_0024Xcb = new List<string>(num) { "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_yan_0{0}.png@Houyuan_yan_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_bing_0{0}.png@Houyuan_bing_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_lei_0{0}.png@Houyuan_lei_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_guang_0{0}.png@Houyuan_guang_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_an_0{0}.png@Houyuan_an_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_none_0{0}.png@Houyuan_none_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_you_0{0}.png@Houyuan_you_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_shen_0{0}.png@Houyuan_shen_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_mo_0{0}.png@Houyuan_mo_0{1}" };
		}
		int num2 = (int)p1;
		int num3 = 0;
		while (num2 > 0 && (num2 & 1) != 1 && num3 < num - 1)
		{
			num2 >>= 1;
			num3++;
		}
		return string.Format(_0024Xcb.GetValueSafely(num3), p2, p2, p3);
	}
}
