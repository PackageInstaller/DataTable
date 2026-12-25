using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public class SpecificMaterialUtility
{
	public static readonly string TimeLimitStateGreen = "Green";

	public static readonly string TimeLimitStateOrange = "Orange";

	public static readonly string TimeLimitStateRed = "Red";

	public static readonly Dictionary<ItemFunType, SpecificMaterialType> SpecificItemFunTypes = new Dictionary<ItemFunType, SpecificMaterialType>
	{
		{
			ItemFunType.ItemFunType_InnerPowerExclusiveMaterial,
			SpecificMaterialType.YunShi
		},
		{
			ItemFunType.ItemFunType_DivineWeaponExclusiveMaterial,
			SpecificMaterialType.YunShi
		},
		{
			ItemFunType.ItemFunType_InnerForceExclusiveMaterial,
			SpecificMaterialType.HuanSuiPo
		},
		{
			ItemFunType.ItemFunType_ArcaneSkillExclusiveMaterial,
			SpecificMaterialType.MiChuanShiKe
		},
		{
			ItemFunType.ItemFunType_StarCrystalUpExclusiveMaterial,
			SpecificMaterialType.StarCrystal
		}
	};

	public static ConfigDataItemInfo InnerPowerMaterialItemConfig
	{
		get
		{
			KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
			if (keyValuePair.Value == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataItemInfo(keyValuePair.Value.InnerPowerMaterialId);
		}
	}

	public static bool HaveCorrespondingExclusiveMaterial(int p1, int p2, out int p3, out int[] p4)
	{
		p3 = 0;
		p4 = null;
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (keyValuePair.Value.InnerPowerMaterialId == p2)
		{
			return HaveExclusiveInnerPowerMaterial(p1, out p3, out p4);
		}
		if (keyValuePair.Value.DivineWeaponMaterialId == p2)
		{
			return HaveExclusiveDivineWeaponMaterial(p1, out p3, out p4);
		}
		if (keyValuePair.Value.InnerForceMaterialId == p2)
		{
			return HaveExclusiveInnerForceMaterial(p1, out p3, out p4);
		}
		if (keyValuePair.Value.ArcaneSkillMaterialId == p2)
		{
			return HaveExclusiveArcaneSkillMaterial(p1, out p3, out p4);
		}
		if (keyValuePair.Value.StarCrystalAttackSSR == p2)
		{
			return HaveExclusiveStarCrystalAttackSSR(p1, out p3, out p4);
		}
		if (keyValuePair.Value.StarCrystalDefendSSR == p2)
		{
			return HaveExclusiveStarCrystalDefendSSR(p1, out p3, out p4);
		}
		if (keyValuePair.Value.StarCrystalHpSSR == p2)
		{
			return HaveExclusiveStarCrystalHpSSR(p1, out p3, out p4);
		}
		return false;
	}

	public static bool CanBeReplacedByExclusiveMaterial(int p1, out SpecificMaterialType p2)
	{
		p2 = SpecificMaterialType.UnKnow;
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (keyValuePair.Value.InnerPowerMaterialId == p1)
		{
			p2 = SpecificMaterialType.YunShi;
			return true;
		}
		if (keyValuePair.Value.DivineWeaponMaterialId == p1)
		{
			p2 = SpecificMaterialType.QiRenShi;
			return true;
		}
		if (keyValuePair.Value.InnerForceMaterialId == p1)
		{
			p2 = SpecificMaterialType.HuanSuiPo;
			return true;
		}
		if (keyValuePair.Value.ArcaneSkillMaterialId == p1)
		{
			p2 = SpecificMaterialType.MiChuanShiKe;
			return true;
		}
		return false;
	}

	public static bool HaveExclusiveMaterial(int p1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR);
		foreach (int item in hashSet)
		{
			if (GameStaticVar.gamePlayer._0024Sud(item, ItemType.ItemType_Material) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HaveExclusiveArcaneSkillMaterial(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveDivineWeaponMaterial(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveInnerForceMaterial(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveInnerPowerMaterial(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveStarCrystalAttackSSR(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveStarCrystalDefendSSR(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool HaveExclusiveStarCrystalHpSSR(int p1, out int p2, out int[] p3)
	{
		p2 = 0;
		p3 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		p3 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.get_Item(i);
			p2 += GameStaticVar.gamePlayer._0024Sud(num, ItemType.ItemType_Material);
			p3[i] = num;
		}
		return p2 > 0;
	}

	public static bool IsExclusiveMaterial(int p1, out SpecificMaterialType p2)
	{
		p2 = SpecificMaterialType.UnKnow;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return false;
		}
		return SpecificItemFunTypes.TryGetValue(configDataItemInfo.FunType, out p2);
	}

	public static string GetExclusiveMaterialNames(int[] p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int p2 in p1)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			stringBuilder.Append(configDataItemInfo.ItemName);
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static bool NeedExclusiveDivineWeaponMaterial(int p1, DivineWeaponEnhanceGroupType p2, int p3)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				num = item.Value.DivineWeaponMaterialId;
			}
		}
		if (num == 0)
		{
			return false;
		}
		foreach (ItemInfo needItem in GameStaticVar.gamePlayer._0024snD(p1)._0024Wmd(p2, p3).NeedItems)
		{
			if (needItem.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveDivineWeaponMaterial(int p1, List<ItemInfo> p2)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				num = item.Value.DivineWeaponMaterialId;
			}
		}
		if (num == 0)
		{
			return false;
		}
		foreach (ItemInfo item2 in p2)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveArcaneSkillMaterial(int p1, int p2)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				num = item.Value.ArcaneSkillMaterialId;
			}
		}
		if (num == 0)
		{
			return false;
		}
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = GameStaticVar.gamePlayer._0024snD(p1)._0024VKC(p2);
		foreach (ItemInfo item2 in (configDataInnerForceArcaneSkillInfo.Skill1 == p2) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveInnerForceMaterial(int p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				num = item.Value.InnerForceMaterialId;
			}
		}
		if (num == 0)
		{
			return false;
		}
		foreach (ItemInfo material in GameStaticVar.gamePlayer._0024snD(p1)._0024Jnd().Materials)
		{
			if (material.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveInnerPowerMaterial(IEnumerable<ItemInfo> p1)
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo())
		{
			if (item.Value != null)
			{
				num = item.Value.InnerPowerMaterialId;
			}
		}
		if (num == 0)
		{
			return false;
		}
		foreach (ItemInfo item2 in p1)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedShowExclusiveMaterialItem(int p1, bool p2 = false)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		if (p2)
		{
			return true;
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId);
		hashSet.AddRange(configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId);
		foreach (int item in hashSet)
		{
			ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(item);
			if (configDataItemTimeLimitInfo != null && configDataItemTimeLimitInfo.OvertimeDateTime > GameStaticVar.playerContext.GetCurrServerTime())
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTimeLimitItem(int p1, out DateTime p2, out string p3)
	{
		p2 = DateTime.MaxValue;
		p3 = string.Empty;
		ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(p1);
		if (configDataItemTimeLimitInfo == null)
		{
			return false;
		}
		p2 = configDataItemTimeLimitInfo.OvertimeDateTime;
		TimeSpan timeSpan = configDataItemTimeLimitInfo.OvertimeDateTime - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan.Days > configDataItemTimeLimitInfo.ExpiredWarning1)
		{
			p3 = TimeLimitStateGreen;
		}
		else if (timeSpan.Days > configDataItemTimeLimitInfo.ExpiredWarning2)
		{
			p3 = TimeLimitStateOrange;
		}
		else
		{
			p3 = TimeLimitStateRed;
		}
		return true;
	}

	public static bool IsTimeLimitItem(int p1, out string p2)
	{
		p2 = string.Empty;
		ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(p1);
		if (configDataItemTimeLimitInfo == null)
		{
			return false;
		}
		TimeSpan timeSpan = configDataItemTimeLimitInfo.OvertimeDateTime - GameStaticVar.playerContext.GetCurrServerTime();
		p2 = string.Format(StringTableId.StringTableId_TimeLimitItemExpiredTip.GetString(), UIUtility.TimeSpanToString((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero));
		return true;
	}

	public static bool HaveTimeLimitItemInBag(out string p1)
	{
		p1 = string.Empty;
		DateTime p2 = DateTime.MaxValue;
		int p3 = 0;
		foreach (KeyValuePair<int, ConfigDataItemTimeLimitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemTimeLimitInfo())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType) > 0 && item.Value.OvertimeDateTime < p2)
			{
				p3 = item.Key;
				p2 = item.Value.OvertimeDateTime;
			}
		}
		return IsTimeLimitItem(p3, out p2, out p1);
	}
}
