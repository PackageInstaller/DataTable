using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using NativeTrees;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemCreateCondMgr
{
	public static bool openDebug;

	public static bool noCreateEntity;

	private List<EAOICheckType> m_ExcludeCheckTypeList = new List<EAOICheckType>
	{
		EAOICheckType.MainVisualItem,
		EAOICheckType.ExploreGuideItem,
		EAOICheckType.PlayableItem,
		EAOICheckType.LACollectItem,
		EAOICheckType.LDCollectItem,
		EAOICheckType.OtherItem,
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc
	};

	private List<EAOICheckType> m_FlightExcludeCheckTypeList = new List<EAOICheckType>
	{
		EAOICheckType.MainVisualItem,
		EAOICheckType.ExploreGuideItem,
		EAOICheckType.PlayableItem,
		EAOICheckType.LACollectItem,
		EAOICheckType.LDCollectItem,
		EAOICheckType.OtherItem,
		EAOICheckType.ImportantNpc,
		EAOICheckType.OtherNpc,
		EAOICheckType.ImportantMonster,
		EAOICheckType.RandomEvt,
		EAOICheckType.FlyMonster,
		EAOICheckType.PlayableMonster,
		EAOICheckType.OtherMonster
	};

	private Dictionary<EAOICheckType, AOIItemCreateCondBase> m_CheckDict = new Dictionary<EAOICheckType, AOIItemCreateCondBase>();

	private Dictionary<EAOILogicType, List<EAOICheckType>> m_LogicDict = new Dictionary<EAOILogicType, List<EAOICheckType>>
	{
		{
			EAOILogicType.Enemy,
			new List<EAOICheckType>
			{
				EAOICheckType.ImportantMonster,
				EAOICheckType.RandomEvt,
				EAOICheckType.FlyMonster,
				EAOICheckType.PlayableMonster,
				EAOICheckType.OtherMonster
			}
		},
		{
			EAOILogicType.Npc,
			new List<EAOICheckType>
			{
				EAOICheckType.ImportantNpc,
				EAOICheckType.OtherNpc
			}
		},
		{
			EAOILogicType.Item,
			new List<EAOICheckType>
			{
				EAOICheckType.ImportantItem,
				EAOICheckType.MainVisualItem,
				EAOICheckType.ExploreGuideItem,
				EAOICheckType.ExploreItem,
				EAOICheckType.LDCollectItem,
				EAOICheckType.LACollectItem,
				EAOICheckType.PlayableItem,
				EAOICheckType.OtherItem
			}
		},
		{
			EAOILogicType.OtherPlayer,
			new List<EAOICheckType> { EAOICheckType.OtherPlayer }
		}
	};

	private AOIItemCreateCondOtherItem m_OtherItemCond;

	private int m_AlwaysShowRange = 1024;

	public void Init()
	{
		m_CheckDict.set_Item(EAOICheckType.ImportantMonster, new AOIItemCreateCondImportMonster().Init());
		m_CheckDict.set_Item(EAOICheckType.RandomEvt, new AOIItemCreateCondRandomEvt().Init());
		m_CheckDict.set_Item(EAOICheckType.FlyMonster, new AOIItemCreateCondFlyMonster().Init());
		m_CheckDict.set_Item(EAOICheckType.PlayableMonster, new AOIItemCreateCondPlayableMonster().Init());
		m_CheckDict.set_Item(EAOICheckType.OtherMonster, new AOIItemCreateCondOtherMonster().Init());
		m_CheckDict.set_Item(EAOICheckType.ImportantNpc, new AOIItemCreateCondImportantNpc().Init());
		m_CheckDict.set_Item(EAOICheckType.OtherNpc, new AOIItemCreateCondOtherNpc().Init());
		m_CheckDict.set_Item(EAOICheckType.ImportantItem, new AOIItemCreateCondImportantItem().Init());
		m_CheckDict.set_Item(EAOICheckType.MainVisualItem, new AOIItemCreateCondMainVisualItem().Init());
		m_CheckDict.set_Item(EAOICheckType.ExploreGuideItem, new AOIItemCreateCondExploreGuideItem().Init());
		m_CheckDict.set_Item(EAOICheckType.ExploreItem, new AOIItemCreateCondExploreItem().Init());
		m_CheckDict.set_Item(EAOICheckType.LDCollectItem, new AOIItemCreateCondCollectItem().Init());
		m_CheckDict.set_Item(EAOICheckType.LACollectItem, new AOIItemCreateCondOtherFillItem().Init());
		m_CheckDict.set_Item(EAOICheckType.PlayableItem, new AOIItemCreateCondPlayable().Init());
		m_CheckDict.set_Item(EAOICheckType.OtherPlayer, new AOIItemCreateCondOtherPlayer().Init());
		m_OtherItemCond = new AOIItemCreateCondOtherItem();
		m_OtherItemCond.Init();
		m_CheckDict.set_Item(EAOICheckType.OtherItem, (AOIItemCreateCondBase)m_OtherItemCond);
		m_AlwaysShowRange = TDGameTable.QueryInt(ConstType.AOI_ALWAYS_SHOW_RANGE, 1024);
	}

	public void ApplyParam(AOIQualityData data)
	{
		AzurWorld.worldNpcMgr?.SetGlobalNpcDensityLevel(data.npcLevel);
		AzurWorld.worldNpcMgr?.SetMobileHumanoidNPCMaxLODLv(data.humanoidNPCMaxLODLv);
		foreach (KeyValuePair<EAOICheckType, SingleQualityData> item in data.qualityDataDict)
		{
			if (!m_CheckDict.ContainsKey(item.Key))
			{
				MJLog.LogError("ApplyDebugParam Not exist type [{0}]", item.Key);
				continue;
			}
			m_CheckDict.get_Item(item.Key).ChangeCreateRange(item.Value.range);
			m_CheckDict.get_Item(item.Key).ChangeCreateHeight(item.Value.height);
		}
		if (m_CheckDict.TryGetValue(EAOICheckType.OtherMonster, out var value) && value is AOIItemCreateCondOtherMonster aOIItemCreateCondOtherMonster)
		{
			aOIItemCreateCondOtherMonster.ChangeSpecialRange(data.enemyVisibleRange);
		}
	}

	public void SetCheckTypeDisable(bool disable, EAOICheckType checkType, EAOIDisableType disableType, EAOIDisableReason reason)
	{
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			value.SetDisable(disable, disableType, reason);
		}
	}

	public void ClearAllDisable()
	{
		foreach (KeyValuePair<EAOICheckType, AOIItemCreateCondBase> item in m_CheckDict)
		{
			item.Value.ClearDisable();
		}
	}

	public bool IsCheckTypeDisableAll(EAOICheckType checkType)
	{
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			return (value.disableFlag & EAOIDisableType.DisableAll) != 0;
		}
		return false;
	}

	public void Reset()
	{
		foreach (KeyValuePair<EAOICheckType, AOIItemCreateCondBase> item in m_CheckDict)
		{
			item.Value.Reset();
		}
		m_CheckDict.Clear();
	}

	public bool ShouldExclude(AOIItemBase itemBase, bool isCacheExclude, EAOIExcludeType excludeType = EAOIExcludeType.None)
	{
		if (itemBase == null || itemBase.IsIgnore() || itemBase.IsDynamic() || itemBase.IsAddExcludeEnemy())
		{
			return false;
		}
		if (excludeType == EAOIExcludeType.Ecology || excludeType == EAOIExcludeType.KiboEcology)
		{
			bool flag = excludeType == EAOIExcludeType.KiboEcology;
			if (flag && (WorldAOIMgr.IsPlayableKeepItem(itemBase) || WorldAOIMgr.IsTaskCreatedItem(itemBase) || WorldAOIMgr.IsUnblockRuleItem(itemBase)))
			{
				return false;
			}
			if (IsEcologyKeepObjectType(itemBase, !flag))
			{
				return false;
			}
			if (IsChestObjectType(itemBase))
			{
				return true;
			}
		}
		GetCond(itemBase);
		EAOICheckType checkType = itemBase.GetCheckType();
		if (!isCacheExclude)
		{
			return m_FlightExcludeCheckTypeList.Contains(checkType);
		}
		return m_ExcludeCheckTypeList.Contains(checkType);
	}

	private static bool IsEcologyKeepObjectType(AOIItemBase itemBase, bool keepPlayable)
	{
		if (itemBase.GetObjectType() != EWorldObjectType.TransferPointSmall && itemBase.GetObjectType() != EWorldObjectType.TransferPointSecondary && itemBase.GetLogicType() != EAOILogicType.Enemy)
		{
			if (keepPlayable)
			{
				return itemBase.GetCheckType() == EAOICheckType.PlayableItem;
			}
			return false;
		}
		return true;
	}

	private static bool IsChestObjectType(AOIItemBase itemBase)
	{
		EWorldObjectType objectType = itemBase.GetObjectType();
		if (objectType != EWorldObjectType.Chest && objectType != EWorldObjectType.ChestWooden && objectType != EWorldObjectType.ChestSilver && objectType != EWorldObjectType.ChestIron)
		{
			return objectType == EWorldObjectType.ChestGold;
		}
		return true;
	}

	public AOIItemCreateCondBase GetCond(AOIItemBase itemBase)
	{
		if (itemBase == null)
		{
			return null;
		}
		EAOICheckType checkType = itemBase.GetCheckType();
		itemBase.GetSID();
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			foreach (KeyValuePair<EAOICheckType, AOIItemCreateCondBase> item in m_CheckDict)
			{
				if (item.Value.IsBelongs(itemBase))
				{
					checkType = item.Key;
					itemBase.SetCheckType(checkType);
					value = item.Value;
					return value;
				}
			}
		}
		return value;
	}

	public bool CanCreate(AOIItemBase itemBase, AABB2D playerBounds, out EAOIOutOfRangeReason reason)
	{
		reason = EAOIOutOfRangeReason.None;
		if (itemBase == null)
		{
			reason = EAOIOutOfRangeReason.DirectRemove;
			return false;
		}
		AOIItemCreateCondBase aOIItemCreateCondBase = GetCond(itemBase);
		if (aOIItemCreateCondBase == null)
		{
			aOIItemCreateCondBase = m_OtherItemCond;
		}
		if (aOIItemCreateCondBase != null)
		{
			int num = aOIItemCreateCondBase.GetCreateRange(itemBase);
			if (itemBase.GetBaseInfo().isAlways)
			{
				num = m_AlwaysShowRange;
			}
			AABB2D checkBounds = playerBounds;
			if (num > 0)
			{
				checkBounds = new AABB2D(GetPlayerPos(), num);
				return aOIItemCreateCondBase.CanCreate(itemBase, checkBounds, out reason);
			}
			aOIItemCreateCondBase.GetCreateHeight();
			_ = 0;
			return aOIItemCreateCondBase.CanCreate(itemBase, checkBounds, out reason);
		}
		return false;
	}

	private Vector3 GetPlayerPos()
	{
		return AzurWorld.AOI.GetProbePos();
	}

	public void ChangeCount(bool add, AOIItemBase itemBase)
	{
		if (itemBase == null)
		{
			return;
		}
		EAOICheckType checkType = itemBase.GetCheckType();
		itemBase.GetSID();
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			value.ChangeCount(add, itemBase);
		}
		else
		{
			if (!add)
			{
				return;
			}
			foreach (KeyValuePair<EAOICheckType, AOIItemCreateCondBase> item in m_CheckDict)
			{
				if (item.Value.IsBelongs(itemBase))
				{
					itemBase.SetCheckType(item.Key);
					item.Value.ChangeCount(add: true, itemBase);
					break;
				}
			}
		}
	}

	public void ChangeCreateRange(EAOICheckType checkType, int createRange)
	{
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			value.ChangeCreateRange(createRange);
		}
	}

	public void DumpCheckType(EAOICheckType checkType)
	{
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			value.DumpId();
		}
	}

	public int GetCreateRange(EAOICheckType checkType)
	{
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			return 0;
		}
		return value.GetCreateRange(null);
	}

	public void ChangeCreateHeight(EAOICheckType checkType, int createHeight)
	{
		if (m_CheckDict.TryGetValue(checkType, out var value))
		{
			value.ChangeCreateHeight(createHeight);
		}
	}

	public int GetCreateHeight(EAOICheckType checkType)
	{
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			return 0;
		}
		return value.GetCreateHeight();
	}

	public void ChangeSpecialRange(int range)
	{
		if (m_CheckDict.TryGetValue(EAOICheckType.OtherMonster, out var value))
		{
			(value as AOIItemCreateCondOtherMonster).ChangeSpecialRange(range);
		}
	}

	public int GetSpecialRange()
	{
		if (!m_CheckDict.TryGetValue(EAOICheckType.OtherMonster, out var value))
		{
			return 0;
		}
		return (value as AOIItemCreateCondOtherMonster).GetSpecialRange();
	}

	public void ChangeSpecialCount(int count)
	{
		if (m_CheckDict.TryGetValue(EAOICheckType.OtherMonster, out var value))
		{
			(value as AOIItemCreateCondOtherMonster).ChangeSpecialCount(count);
		}
	}

	public int GetCurCreateCount(EAOILogicType logicType)
	{
		if (!m_LogicDict.TryGetValue(logicType, out var value))
		{
			int num = 0;
			{
				foreach (KeyValuePair<EAOICheckType, AOIItemCreateCondBase> item in m_CheckDict)
				{
					num += item.Value.GetCurCreateCount(logicType);
				}
				return num;
			}
		}
		int num2 = 0;
		foreach (EAOICheckType item2 in value)
		{
			if (m_CheckDict.TryGetValue(item2, out var value2))
			{
				num2 += value2.GetCurCreateCount();
			}
		}
		return num2;
	}

	public int GetCurCreateCount(EAOICheckType checkType)
	{
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			return 0;
		}
		return value.GetCurCreateCount();
	}

	public int GetIgnoreCount(EAOICheckType checkType)
	{
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			return 0;
		}
		return value.GetIgnoreCount();
	}

	public List<(int sid, int entityId)> GetCreatedItemInfos(EAOICheckType checkType)
	{
		if (!m_CheckDict.TryGetValue(checkType, out var value))
		{
			return new List<(int, int)>();
		}
		return value.GetCreatedItemInfos();
	}

	public void OnEntityCreate(AOIItemBase itemBase)
	{
	}

	public void ChangeCanCreateCount(EAOILogicType logicType, EWorldObjectType objType, int canCreateCount)
	{
	}

	public int GetCanCreateCount(EAOILogicType logicType, EWorldObjectType objType)
	{
		return 0;
	}
}
