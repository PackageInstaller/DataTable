using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class HuanShouUtils
{
	public static int HuanShouTipIConId = 800030000;

	public static string HuanShouBigItemPreab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouCrystallizationPlate/HuanShouCrystallizationPlateUIPrefab.prefab";

	public static string HuanShouCryItemPreab = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouCrystallizeIconPrefab.prefab";

	public static string HuanShouIconBgEvolve1 = "Assets/GameProject/RuntimeAssets/UI/UIImage/HuanShou_ABS/Jiejing_03.png@Jiejing_03";

	public static string HuanShouIconBgEvolve2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/HuanShou_ABS/Jiejing_02.png@Jiejing_02";

	public static string HuanShouIconBgEvolve3 = "Assets/GameProject/RuntimeAssets/UI/UIImage/HuanShou_ABS/Jiejing_01.png@Jiejing_01";

	public static string HuanShouIconBgEvolve4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/HuanShou_ABS/Jiejing_04.png@Jiejing_04";

	private static List<SBSectHuanShouCrystalInstance> m_equipCrystals = new List<SBSectHuanShouCrystalInstance>();

	public static string GetIconBgStr(int _1)
	{
		return _1 switch
		{
			1 => HuanShouIconBgEvolve1, 
			2 => HuanShouIconBgEvolve2, 
			3 => HuanShouIconBgEvolve3, 
			4 => HuanShouIconBgEvolve4, 
			_ => HuanShouIconBgEvolve1, 
		};
	}

	public static List<SBSectHuanShouPrefabInstance> GetValidPrefabLst()
	{
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024WXD();
		List<SBSectHuanShouPrefabInstance> result = new List<SBSectHuanShouPrefabInstance>();
		if (list != null && list.Count != 0)
		{
			result = list.FindAll((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance?._0024zEc() ?? false);
		}
		return result;
	}

	public static int GetEmptyPlateNum()
	{
		List<SBSectHuanShouPrefabInstance> list = GameStaticVar.gamePlayer._0024WXD();
		if (list != null && list.Count != 0)
		{
			list = list.FindAll((SBSectHuanShouPrefabInstance sBSectHuanShouPrefabInstance) => sBSectHuanShouPrefabInstance != null && sBSectHuanShouPrefabInstance._0024fge() == 0);
			return list.Count;
		}
		return 0;
	}

	public static bool CanSave(out int _1)
	{
		_1 = 0;
		for (int i = 0; i < 3; i++)
		{
			if (!GameStaticVar.gamePlayer._0024yXD(i, out _1))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckJieJinCanIn(bool _1 = false)
	{
		bool flag = false;
		foreach (SBSectHuanShouCrystalPlanInfo item in GameStaticVar.gamePlayer._0024wXD())
		{
			if (item != null && item.PlateId != 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag & _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HuanShouTip4);
		}
		return flag;
	}

	public static void SetRareImg(Image _1, SBSectHuanShouCrystalTermRarity _1)
	{
		_1.sprite = AssetUtility.GetSprite(_1 switch
		{
			SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1 => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N", 
			SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier2 => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R", 
			SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier3 => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR", 
			SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier4 => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR_P.png@Font_SR_P", 
			SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier5 => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR", 
		});
	}

	public static bool IsCrystalEquip(SBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (SBSectHuanShouPrefabInstance item in GameStaticVar.gamePlayer._0024WXD())
		{
			if (item != null)
			{
				if (item._0024Fge().Contains(_1))
				{
					return true;
				}
				if (item._0024Fge().Find((SBSectHuanShouCrystalInstance sBSectHuanShouCrystalInstance) => sBSectHuanShouCrystalInstance != null && sBSectHuanShouCrystalInstance._0024uFe() == _1._0024uFe()) != null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static string GetPrefabName(string _1, int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouTip5), UIUtility.GetChineseNumbers(_1 + 1));
		}
		return _1;
	}

	public static string GetPlanName(string _1, int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HuanShouTip7), UIUtility.GetChineseNumbers(_1 + 1));
		}
		return _1;
	}

	public static int GetValidPlanIdx()
	{
		return 0;
	}

	public static bool CheckPlayerNameValid(string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -9;
			return false;
		}
		if (_1.IndexOf(" ") > -1)
		{
			_1 = 2001;
			return false;
		}
		_1 = _1.Trim();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SBSectHuanShouNameMinLength);
		if (_1.Length < configDataConfigableConstInt)
		{
			_1 = 13626;
			return false;
		}
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_UpperLimitOfPlayerNameLength);
		if (_1.Length > configDataConfigableConstInt2)
		{
			_1 = 13593;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024Jdb("", _1))
		{
			_1 = 13592;
			return false;
		}
		_1 = 0;
		return true;
	}

	public static ConfigDataSBSectHuanShouCrystalEvolutionInfo GetEvolveInfoCfg(ISBSectHuanShouCrystalInstance _1)
	{
		if (_1 == null || _1._0024TFe() == null)
		{
			return null;
		}
		int valueSafely = _1._0024TFe().EvolutionData.GetValueSafely(_1._0024vFe(), 0);
		if (valueSafely <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionInfo(valueSafely);
	}

	public static string GetCrystalCiTiaoDesc(SBSectHuanShouCrystalTermInfo _1)
	{
		ConfigDataSBSectHuanShouCrystalTermEffectInfo configDataSBSectHuanShouCrystalTermEffectInfo = null;
		if (_1 != null)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo configDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(_1.TermType);
			if (configDataSBSectHuanShouCrystalTermInfo != null)
			{
				configDataSBSectHuanShouCrystalTermEffectInfo = configDataSBSectHuanShouCrystalTermInfo.GetEffectInfoByRarity(_1.Rarity);
			}
		}
		if (configDataSBSectHuanShouCrystalTermEffectInfo == null)
		{
			return "";
		}
		return configDataSBSectHuanShouCrystalTermEffectInfo.Desc;
	}

	public static int GetCrystalCiTiaoSlotUnlockNeedStage(int _1)
	{
		if (_1 <= 0)
		{
			return 1;
		}
		int count = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalEvolutionCommonInfo().Count;
		for (int i = 1; i <= count; i++)
		{
			ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo configDataSBSectHuanShouCrystalEvolutionCommonInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(i);
			if (configDataSBSectHuanShouCrystalEvolutionCommonInfo != null && configDataSBSectHuanShouCrystalEvolutionCommonInfo.UnLockAbilityIndex > _1)
			{
				return i + 1;
			}
		}
		return int.MaxValue;
	}

	public static bool IsSnapSet(List<SBSectHuanShouSnapshotInfo> _1)
	{
		bool result = false;
		_1.Clear();
		for (int i = 0; i < 3; i++)
		{
			SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = GameStaticVar.gamePlayer._0024gXD(i);
			_1.Add(sBSectHuanShouSnapshotInfo);
			if (sBSectHuanShouSnapshotInfo != null)
			{
				result = true;
			}
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		bool flag = false;
		flag = HuanShouHangUpUtil.CanTakeResourcePoint();
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HuanShou_HangUp, flag ? 1 : 0);
		if (SBSectHomeUIUtil.IsInReward())
		{
			bool flag2 = false;
			List<SBSectHuanShouSnapshotInfo> list = new List<SBSectHuanShouSnapshotInfo>();
			for (int i = 0; i < 3; i++)
			{
				SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = GameStaticVar.gamePlayer._0024gXD(i);
				list.Add(sBSectHuanShouSnapshotInfo);
				if (sBSectHuanShouSnapshotInfo != null)
				{
					flag2 = true;
				}
			}
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HuanShou_Save, (!flag2) ? 1 : 0);
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HuanShou_Save, 0);
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_Main_HuanShou_StarCry, IsCrystalGrowShowRedPoint() ? 1 : 0);
	}

	public static bool IsCrystalGrowShowRedPoint()
	{
		if (!SBSectHomeUIUtil.IsOnSeason())
		{
			return false;
		}
		try
		{
			foreach (SBSectHuanShouCrystalInstance item in GameStaticVar.gamePlayer._0024Cwd())
			{
				if (item != null && GameStaticVar.gamePlayer._0024TXD(item._0024uFe(), out var _))
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	public static string GetSeasonLvName(int _1)
	{
		ConfigDataSelfBuildSectSeasonInfo curSeasonConfig = SBSectHomeUIUtil.GetCurSeasonConfig();
		if (curSeasonConfig == null)
		{
			return _1.ToString();
		}
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(curSeasonConfig.ID);
		if (sBSectReputationSeasonInfo == null)
		{
			return _1.ToString();
		}
		ConfigDataSBSectReputationInfo value = null;
		if (!sBSectReputationSeasonInfo.ReputationLevelInfoMap.TryGetValue(_1, out value))
		{
			return _1.ToString();
		}
		return $"{ConfigDataUtils._0024kGb(value.NameStrKey)}·{ConfigDataUtils._0024kGb(value.LevelNameStrKey)}";
	}

	public static bool IsActiveCondMatch(ActiveCondition _1, SBSectHuanShouCrystalPlanInfo _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_1.PlateId) == null)
		{
			return false;
		}
		m_equipCrystals.Clear();
		for (int i = 0; i < _1.SlotCrystalIdList.Count; i++)
		{
			m_equipCrystals.Add(GameStaticVar.gamePlayer._0024RXD(_1.SlotCrystalIdList.get_Item(i)));
		}
		switch (_1.Type)
		{
		case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_CrystalTypeAmount:
		{
			int p4 = _1.P1;
			int p5 = _1.P2;
			int p6 = _1.P3;
			int num2 = 0;
			for (int k = 0; k < m_equipCrystals.Count; k++)
			{
				if (m_equipCrystals.get_Item(k) != null && m_equipCrystals.get_Item(k)._0024TFe().Type == (SBSectHuanShouCrystalType)p4 && (p6 != 1 || k == 0) && (p6 != 2 || k != 0))
				{
					num2++;
				}
			}
			if (num2 < p5)
			{
				return false;
			}
			return true;
		}
		case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_TotalElementAmount:
		{
			int p = _1.P1;
			int p2 = _1.P2;
			int p3 = _1.P3;
			int num = 0;
			for (int j = 0; j < m_equipCrystals.Count; j++)
			{
				if (m_equipCrystals.get_Item(j) != null && (p3 != 1 || j == 0) && (p3 != 2 || j != 0))
				{
					num += m_equipCrystals.get_Item(j)._0024Cge((ActorSign)p);
				}
			}
			if (num < p2)
			{
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	public static bool IsCrystalPlateActive(SBSectHuanShouCrystalPlanInfo _1)
	{
		ConfigDataSBSectHuanShouCrystalPlateInfo configDataSBSectHuanShouCrystalPlateInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalPlateInfo(_1.PlateId);
		if (configDataSBSectHuanShouCrystalPlateInfo == null)
		{
			return false;
		}
		m_equipCrystals.Clear();
		for (int i = 0; i < _1.SlotCrystalIdList.Count; i++)
		{
			m_equipCrystals.Add(GameStaticVar.gamePlayer._0024RXD(_1.SlotCrystalIdList.get_Item(i)));
		}
		for (int j = 0; j < configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.Count; j++)
		{
			switch (configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).Type)
			{
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_CrystalTypeAmount:
			{
				int p4 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P1;
				int p5 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P2;
				int p6 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P3;
				int num2 = 0;
				for (int l = 0; l < m_equipCrystals.Count; l++)
				{
					if (m_equipCrystals.get_Item(l) != null && m_equipCrystals.get_Item(l)._0024TFe().Type == (SBSectHuanShouCrystalType)p4 && (p6 != 1 || l == 0) && (p6 != 2 || l != 0))
					{
						num2++;
					}
				}
				if (num2 < p5)
				{
					return false;
				}
				break;
			}
			case SBSectHuanShouCrystalPlateActiveConditionType.SBSectHuanShouCrystalPlateActiveConditionType_TotalElementAmount:
			{
				int p = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P1;
				int p2 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P2;
				int p3 = configDataSBSectHuanShouCrystalPlateInfo.FeatureActiveConditions.get_Item(j).P3;
				int num = 0;
				for (int k = 0; k < m_equipCrystals.Count; k++)
				{
					if (m_equipCrystals.get_Item(k) != null && (p3 != 1 || k == 0) && (p3 != 2 || k != 0))
					{
						num += m_equipCrystals.get_Item(k)._0024Cge((ActorSign)p);
					}
				}
				if (num < p2)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	public static SBSectHuanShouCrystalTermRarity GetSBPlanRarity(SBSectHuanShouCrystalPlanInfo _1, int _1)
	{
		SBSectHuanShouCrystalTermRarity result = SBSectHuanShouCrystalTermRarity.SBSectHuanShouCrystalTermRarity_Tier1;
		m_equipCrystals.Clear();
		for (int i = 0; i < _1.SlotCrystalIdList.Count; i++)
		{
			m_equipCrystals.Add(GameStaticVar.gamePlayer._0024RXD(_1.SlotCrystalIdList.get_Item(i)));
		}
		foreach (SBSectHuanShouCrystalInstance equipCrystal in m_equipCrystals)
		{
			if (equipCrystal == null)
			{
				continue;
			}
			foreach (SBSectHuanShouCrystalTermInfo item in equipCrystal._0024XFe())
			{
				if (item != null && item.TermType == _1)
				{
					result = item.Rarity;
					break;
				}
			}
		}
		return result;
	}

	public static void GetCombineTerms(List<KeyValuePair<int, int>> _1, ref List<Turple<int, int, int>> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataSBSectHuanShouCrystalTermInfo conf = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermInfo(item.Key);
			if (conf.TermFuncType == SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_AddBuff)
			{
				_1.Add(new Turple<int, int, int>((int)conf.TermFuncType, item.Key, item.Value));
				continue;
			}
			Turple<int, int, int> turple = _1.Find((Turple<int, int, int> turple2) => turple2.Elem1 == (int)conf.TermFuncType);
			if (turple != null)
			{
				turple.Elem3 += item.Value;
			}
			else
			{
				_1.Add(new Turple<int, int, int>((int)conf.TermFuncType, item.Key, item.Value));
			}
		}
	}

	public static int GetElementValue(ActorSign _1, List<SBSectHuanShouCrystalInstance> _1)
	{
		int num = 0;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				num += item._0024Cge(_1);
			}
		}
		return num;
	}

	public static Fix64 GetBaseHp(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024ZFe();
			}
		}
		return zero;
	}

	public static Fix64 GetBasePhyAtk(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024age();
			}
		}
		return zero;
	}

	public static Fix64 GetBasePhyDef(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024Age();
			}
		}
		return zero;
	}

	public static Fix64 GetBaseMagAtk(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024bge();
			}
		}
		return zero;
	}

	public static Fix64 GetBaseMagDef(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024Bge();
			}
		}
		return zero;
	}

	public static Fix64 GetBaseCrit(List<SBSectHuanShouCrystalInstance> _1)
	{
		Fix64 zero = Fix64.Zero;
		foreach (SBSectHuanShouCrystalInstance item in _1)
		{
			if (item != null)
			{
				zero += item._0024cge();
			}
		}
		return zero;
	}
}
