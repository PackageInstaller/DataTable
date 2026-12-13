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

	public static bool HaveCorrespondingExclusiveMaterial(int _1, int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (keyValuePair.Value.InnerPowerMaterialId == _1)
		{
			return HaveExclusiveInnerPowerMaterial(_1, out _1, out _1);
		}
		if (keyValuePair.Value.DivineWeaponMaterialId == _1)
		{
			return HaveExclusiveDivineWeaponMaterial(_1, out _1, out _1);
		}
		if (keyValuePair.Value.InnerForceMaterialId == _1)
		{
			return HaveExclusiveInnerForceMaterial(_1, out _1, out _1);
		}
		if (keyValuePair.Value.ArcaneSkillMaterialId == _1)
		{
			return HaveExclusiveArcaneSkillMaterial(_1, out _1, out _1);
		}
		if (keyValuePair.Value.StarCrystalAttackSSR == _1)
		{
			return HaveExclusiveStarCrystalAttackSSR(_1, out _1, out _1);
		}
		if (keyValuePair.Value.StarCrystalDefendSSR == _1)
		{
			return HaveExclusiveStarCrystalDefendSSR(_1, out _1, out _1);
		}
		if (keyValuePair.Value.StarCrystalHpSSR == _1)
		{
			return HaveExclusiveStarCrystalHpSSR(_1, out _1, out _1);
		}
		return false;
	}

	public static bool CanBeReplacedByExclusiveMaterial(int _1, out SpecificMaterialType _1)
	{
		_1 = SpecificMaterialType.UnKnow;
		KeyValuePair<int, ConfigDataExclusiveMaterialReplaceInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().LastOrDefault();
		if (keyValuePair.Value == null)
		{
			return false;
		}
		if (keyValuePair.Value.InnerPowerMaterialId == _1)
		{
			_1 = SpecificMaterialType.YunShi;
			return true;
		}
		if (keyValuePair.Value.DivineWeaponMaterialId == _1)
		{
			_1 = SpecificMaterialType.QiRenShi;
			return true;
		}
		if (keyValuePair.Value.InnerForceMaterialId == _1)
		{
			_1 = SpecificMaterialType.HuanSuiPo;
			return true;
		}
		if (keyValuePair.Value.ArcaneSkillMaterialId == _1)
		{
			_1 = SpecificMaterialType.MiChuanShiKe;
			return true;
		}
		return false;
	}

	public static bool HaveExclusiveMaterial(int _1)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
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
			if (GameStaticVar.gamePlayer._0024MOd(item, ItemType.ItemType_Material) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HaveExclusiveArcaneSkillMaterial(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveDivineWeaponMaterial(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveInnerForceMaterial(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveInnerPowerMaterial(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveStarCrystalAttackSSR(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveStarCrystalDefendSSR(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool HaveExclusiveStarCrystalHpSSR(int _1, out int _1, out int[] _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		_1 = new int[configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Count];
		for (int i = 0; i < configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Count; i++)
		{
			int num = configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.get_Item(i);
			_1 += GameStaticVar.gamePlayer._0024MOd(num, ItemType.ItemType_Material);
			_1[i] = num;
		}
		return _1 > 0;
	}

	public static bool IsExclusiveMaterial(int _1, out SpecificMaterialType _1)
	{
		_1 = SpecificMaterialType.UnKnow;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return false;
		}
		return SpecificItemFunTypes.TryGetValue(configDataItemInfo.FunType, out _1);
	}

	public static string GetExclusiveMaterialNames(int[] _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int num in _1)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			stringBuilder.Append(configDataItemInfo.ItemName);
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static bool NeedExclusiveDivineWeaponMaterial(int _1, DivineWeaponEnhanceGroupType _1, int _1)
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
		foreach (ItemInfo needItem in GameStaticVar.gamePlayer._0024ahD(_1)._0024sGd(_1, _1).NeedItems)
		{
			if (needItem.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveDivineWeaponMaterial(int _1, List<ItemInfo> _1)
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
		foreach (ItemInfo item2 in _1)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveArcaneSkillMaterial(int _1, int _1)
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
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = GameStaticVar.gamePlayer._0024ahD(_1)._0024BFC(_1);
		foreach (ItemInfo item2 in (configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveInnerForceMaterial(int _1)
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
		foreach (ItemInfo material in GameStaticVar.gamePlayer._0024ahD(_1)._0024fHd().Materials)
		{
			if (material.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedExclusiveInnerPowerMaterial(IEnumerable<ItemInfo> _1)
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
		foreach (ItemInfo item2 in _1)
		{
			if (item2.ItemId == num)
			{
				return true;
			}
		}
		return false;
	}

	public static bool NeedShowExclusiveMaterialItem(int _1, bool _1 = false)
	{
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return false;
		}
		if (_1)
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

	public static bool IsTimeLimitItem(int _1, out DateTime _1, out string _1)
	{
		_1 = DateTime.MaxValue;
		_1 = string.Empty;
		ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(_1);
		if (configDataItemTimeLimitInfo == null)
		{
			return false;
		}
		_1 = configDataItemTimeLimitInfo.OvertimeDateTime;
		TimeSpan timeSpan = configDataItemTimeLimitInfo.OvertimeDateTime - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan.Days > configDataItemTimeLimitInfo.ExpiredWarning1)
		{
			_1 = TimeLimitStateGreen;
		}
		else if (timeSpan.Days > configDataItemTimeLimitInfo.ExpiredWarning2)
		{
			_1 = TimeLimitStateOrange;
		}
		else
		{
			_1 = TimeLimitStateRed;
		}
		return true;
	}

	public static bool IsTimeLimitItem(int _1, out string _1)
	{
		_1 = string.Empty;
		ConfigDataItemTimeLimitInfo configDataItemTimeLimitInfo = ConfigDataLoader.Instance.GetConfigDataItemTimeLimitInfo(_1);
		if (configDataItemTimeLimitInfo == null)
		{
			return false;
		}
		TimeSpan timeSpan = configDataItemTimeLimitInfo.OvertimeDateTime - GameStaticVar.playerContext.GetCurrServerTime();
		_1 = string.Format(StringTableId.StringTableId_TimeLimitItemExpiredTip.GetString(), UIUtility.TimeSpanToString((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero));
		return true;
	}

	public static bool HaveTimeLimitItemInBag(out string _1)
	{
		_1 = string.Empty;
		DateTime _2 = DateTime.MaxValue;
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataItemTimeLimitInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemTimeLimitInfo())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && GameStaticVar.gamePlayer._0024MOd(configDataItemInfo.ID, configDataItemInfo.ItemType) > 0 && item.Value.OvertimeDateTime < _2)
			{
				num = item.Key;
				_2 = item.Value.OvertimeDateTime;
			}
		}
		return IsTimeLimitItem(num, out _2, out _1);
	}
}
