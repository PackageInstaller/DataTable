using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class ReinforceHelper
{
	private static List<string> _0024acb;

	public static bool _0024kvb()
	{
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(BattleStaticVar.battleType);
	}

	public static bool _0024Kvb()
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024pkd(BattleStaticVar.battleType);
	}

	public static bool _0024lvb(int _1)
	{
		int num = 471;
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetConfigDataGameFunctionOpenInfo(num);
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
		return conditionInfo.P1 <= _1;
	}

	public static int _0024Lvb(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1)?.CharId ?? 0;
	}

	public static int _0024mvb(int _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return 0;
		}
		foreach (int reInforceId in configDataCharacterInfo.ReInforceIds)
		{
			ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(reInforceId);
			if (configDataCharacterReInforceInfo.Skill4Star == _1)
			{
				return 4;
			}
			if (configDataCharacterReInforceInfo.Skill56Star == _1)
			{
				return 5;
			}
		}
		return 0;
	}

	public static int _0024Mvb(IStaticActor _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = _1._0024EhC();
		if (dictionary.IsNullOrEmpty())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1._0024MIC());
			if (configDataCharacterInfo == null)
			{
				return 0;
			}
			foreach (int reInforceId in configDataCharacterInfo.ReInforceIds)
			{
				ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(reInforceId);
				if (configDataCharacterReInforceInfo != null)
				{
					return configDataCharacterReInforceInfo.GetSkillId(_1._0024BFC(), _1: true);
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

	public static bool _0024nvb(int _1)
	{
		if (BattleStaticVar.mainBattle == null)
		{
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem item in BattleStaticVar.mainBattle._0024OuC(BattleStaticVar.hostTeamControllerId))
		{
			if (item.m_charId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static string _0024Nvb(ActorSign _1, int _1, string _1 = "")
	{
		int num = 9;
		if (_0024acb.IsNullOrEmpty())
		{
			_0024acb = new List<string>(num) { "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_yan_0{0}.png@Houyuan_yan_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_bing_0{0}.png@Houyuan_bing_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_lei_0{0}.png@Houyuan_lei_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_guang_0{0}.png@Houyuan_guang_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_an_0{0}.png@Houyuan_an_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_none_0{0}.png@Houyuan_none_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_you_0{0}.png@Houyuan_you_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_shen_0{0}.png@Houyuan_shen_0{1}", "Assets/GameProject/RuntimeAssets/UI/UIImage/BattleHouYuanImage_ABS/{2}Houyuan_mo_0{0}.png@Houyuan_mo_0{1}" };
		}
		int num2 = (int)_1;
		int num3 = 0;
		while (num2 > 0 && (num2 & 1) != 1 && num3 < num - 1)
		{
			num2 >>= 1;
			num3++;
		}
		return string.Format(_0024acb.GetValueSafely(num3), _1, _1, _1);
	}
}
