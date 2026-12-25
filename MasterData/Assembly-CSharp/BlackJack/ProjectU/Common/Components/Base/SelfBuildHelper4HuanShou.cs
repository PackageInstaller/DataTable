using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelfBuildHelper4HuanShou
{
	public static List<PropertiesId> s_HuanShouStatus2PropertyIdBase = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_HpBaseMax,
		PropertiesId.PropertiesId_PhysicDefendBase,
		PropertiesId.PropertiesId_AttackBase,
		PropertiesId.PropertiesId_MagicDefendBase,
		PropertiesId.PropertiesId_SpiritBase,
		PropertiesId.PropertiesId_CriticalRateBase_S
	};

	public static List<PropertiesId> s_HuanShouStatus2PropertyIdAdd = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_HpAdditional_S,
		PropertiesId.PropertiesId_PhysicDefendAdditional_S,
		PropertiesId.PropertiesId_AttackAdditional_S,
		PropertiesId.PropertiesId_MagicDefendAdditional_S,
		PropertiesId.PropertiesId_SpiritAdditional_S,
		PropertiesId.PropertiesId_CriticalRateAdditional_S
	};

	public static List<PropertiesId> s_HuanShouStatus2PropertyIdMult = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_HpMaxMult_S,
		PropertiesId.PropertiesId_PhysicDefendMult_S,
		PropertiesId.PropertiesId_AttackMult_S,
		PropertiesId.PropertiesId_MagicDefendMult_S,
		PropertiesId.PropertiesId_SpiritMult_S,
		PropertiesId.PropertiesId_CriticalRateMult_S
	};

	public static Dictionary<SBSectHuanShouCrystalTermFuncType, PropertiesId> s_TermFuncType2Property = new Dictionary<SBSectHuanShouCrystalTermFuncType, PropertiesId>
	{
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixHp,
			PropertiesId.PropertiesId_HpAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixPAtk,
			PropertiesId.PropertiesId_AttackAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixPDef,
			PropertiesId.PropertiesId_PhysicDefendAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixMAtk,
			PropertiesId.PropertiesId_SpiritAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixMDef,
			PropertiesId.PropertiesId_MagicDefendAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_FixCrit,
			PropertiesId.PropertiesId_CriticalRateAdditional_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultHp,
			PropertiesId.PropertiesId_HpMaxMult_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultPAtk,
			PropertiesId.PropertiesId_AttackMult_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultPDef,
			PropertiesId.PropertiesId_PhysicDefendMult_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultMAtk,
			PropertiesId.PropertiesId_SpiritMult_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultMDef,
			PropertiesId.PropertiesId_MagicDefendMult_S
		},
		{
			SBSectHuanShouCrystalTermFuncType.SBSectHuanShouCrystalTermFuncType_MultCrit,
			PropertiesId.PropertiesId_CriticalRateMult_S
		}
	};

	public static int s_HuanShouCrystalSlotCount = 5;

	public static int s_HuanShouSnapshotMaxSlot = 3;

	public static int s_HuanShouBaseStatusCount = 6;

	public static int s_HuanShouCrystalTermIdxMin = 1;

	public static int s_HuanShouCrystalTermIdxMax = 4;

	public static int s_HuanShouCrystalStrengthenMaxUseItemCount = 10000;

	public static SBSectHuanShouCrystalTermInfo _0024HIc(Random p1, SBSectHuanShouCrystalType p2, int p3, List<int> p4)
	{
		Dictionary<int, ConfigDataSBSectHuanShouCrystalTermInfo> allConfigDataSBSectHuanShouCrystalTermInfo = ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalTermInfo();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ConfigDataSBSectHuanShouCrystalTermSlotInfo configDataSBSectHuanShouCrystalTermSlotInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermSlotInfo(p3);
		if (configDataSBSectHuanShouCrystalTermSlotInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataSBSectHuanShouCrystalTermInfo> item in allConfigDataSBSectHuanShouCrystalTermInfo)
		{
			if (configDataSBSectHuanShouCrystalTermSlotInfo.TermGroupList.Contains(item.Value.TermGroup) && (p4 == null || !p4.Contains(item.Key)) && (item.Value.SpecificCrystalType == SBSectHuanShouCrystalType.SBSectHuanShouCrystalType_None || item.Value.SpecificCrystalType == p2))
			{
				dictionary.set_Item(item.Key, item.Value.RandomWeight);
			}
		}
		if (dictionary.Count == 0)
		{
			return null;
		}
		int randomBumberByAccumulateWeight = p1.GetRandomBumberByAccumulateWeight(dictionary);
		ConfigDataSBSectHuanShouCrystalTermRandInfo configDataSBSectHuanShouCrystalTermRandInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouCrystalTermRandInfo(randomBumberByAccumulateWeight);
		if (configDataSBSectHuanShouCrystalTermRandInfo == null)
		{
			return null;
		}
		int randomBumberByAccumulateWeight2 = p1.GetRandomBumberByAccumulateWeight(configDataSBSectHuanShouCrystalTermRandInfo.m_rarityweightDict);
		return new SBSectHuanShouCrystalTermInfo
		{
			SlotIdx = p3,
			Rarity = (SBSectHuanShouCrystalTermRarity)randomBumberByAccumulateWeight2,
			TermType = randomBumberByAccumulateWeight
		};
	}
}
