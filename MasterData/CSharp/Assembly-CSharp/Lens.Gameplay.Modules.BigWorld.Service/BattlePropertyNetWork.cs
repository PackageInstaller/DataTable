using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.World.Service;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class BattlePropertyNetWork : BaseNetwork, INetworkUpdate, INetwork
{
	private Dictionary<int, HashSet<EntitySyncBattleProperty.BattleAttrSubType>> m_propertyChangeValue = new Dictionary<int, HashSet<EntitySyncBattleProperty.BattleAttrSubType>>();

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		InitBattleProperty();
		RegisterDynamicBattlePropertyEvent();
		m_entity.handler.beforeAttackHandler.Add(OnBeforeAttackHandler);
	}

	private void OnBeforeAttackHandler()
	{
		SendPropertyChange();
	}

	private void RegisterDynamicBattlePropertyEvent()
	{
		foreach (KeyValuePair<int, BattlePropertyData> allBattlePropertyDatum in m_entity.data.aliveProperty.GetAllBattlePropertyData())
		{
			OnRegisterPropertyForEach(allBattlePropertyDatum.Key, allBattlePropertyDatum.Value);
		}
	}

	private void OnRegisterPropertyForEach(int arg1, BattlePropertyData propertyData)
	{
		propertyData.RegisterDynamicBattleChangeEvent(OnBattlePropertyChange);
	}

	private void RemoveDynamicBattlePropertyEvent()
	{
		foreach (KeyValuePair<int, BattlePropertyData> allBattlePropertyDatum in m_entity.data.aliveProperty.GetAllBattlePropertyData())
		{
			OnRemovePropertyForEach(allBattlePropertyDatum.Key, allBattlePropertyDatum.Value);
		}
	}

	private void OnRemovePropertyForEach(int arg1, BattlePropertyData propertyData)
	{
		propertyData.RemoveDynamicBattleChangeEvent(OnBattlePropertyChange);
	}

	private void OnBattlePropertyChange(int attributeId, EntitySyncBattleProperty.BattleAttrSubType subType)
	{
		if (m_entity.data.isMainControl)
		{
			if (!m_propertyChangeValue.TryGetValue(attributeId, out var value))
			{
				value = AzurCollectionPool<HashSet<EntitySyncBattleProperty.BattleAttrSubType>, EntitySyncBattleProperty.BattleAttrSubType>.Get();
				m_propertyChangeValue.Add(attributeId, value);
			}
			if (!value.Contains(subType))
			{
				value.Add(subType);
			}
		}
	}

	private void InitBattleProperty()
	{
		if (!AzurWorld.service.entity.TryGetSyncBattlePropertyData(m_entity.data.UUID, out var syncBattleProperty))
		{
			return;
		}
		AliveProperty aliveProperty = m_entity.data.aliveProperty;
		foreach (SyncBattlePropertyDataBlock value in syncBattleProperty.battlePropertyDataBlocks.Values)
		{
			aliveProperty.SetSyncProperty(value);
		}
		aliveProperty.SetHp(aliveProperty.GetBattlePropertyCurrentValue(5), fromServer: true);
		if (AzurWorld.service.entity.TryGetEntityFightInfo(m_entity.data.UUID, out var entityFightInfo) && entityFightInfo.GetBreakValue(out var breakValue))
		{
			aliveProperty.SetWeaknessPoint(breakValue, force: true);
		}
		else
		{
			aliveProperty.SetWeaknessPoint(aliveProperty.GetBattlePropertyCurrentValue(201));
		}
	}

	private void SendPropertyChange()
	{
		if (!m_entity.data.isMainControl || !AzurWorld.Instance.IsMulitPlayerOnlineMode || m_propertyChangeValue.Count == 0)
		{
			return;
		}
		CSBattleAttrbuteChange cSBattleAttrbuteChange = ProtoFactory.Get<CSBattleAttrbuteChange>();
		cSBattleAttrbuteChange.uuid = m_entity.data.UUID;
		foreach (KeyValuePair<int, HashSet<EntitySyncBattleProperty.BattleAttrSubType>> item in m_propertyChangeValue)
		{
			BattleAttrbuteChangeInfo battleAttrbuteChangeInfo = ProtoFactory.Get<BattleAttrbuteChangeInfo>();
			battleAttrbuteChangeInfo.attrId = (uint)item.Key;
			BattlePropertyData battlePropertyData = m_entity.data.aliveProperty.GetBattlePropertyData(item.Key);
			if (battlePropertyData == null)
			{
				continue;
			}
			foreach (EntitySyncBattleProperty.BattleAttrSubType item2 in item.Value)
			{
				switch (item2)
				{
				case EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue:
					battlePropertyData.dynamicBaseChangeValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, (int)item2);
					break;
				case EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue:
					battlePropertyData.dynamicExtraChangeValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, (int)item2);
					break;
				case EntitySyncBattleProperty.BattleAttrSubType.ChangePercent:
					battlePropertyData.dynamicChangePercentValue.ToSyncBattleAttributeChangeInfo(battleAttrbuteChangeInfo.attrValues, (int)item2);
					break;
				case EntitySyncBattleProperty.BattleAttrSubType.ForceValue:
				{
					BattleAttrValue battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
					battleAttrValue = ProtoFactory.Get<BattleAttrValue>();
					battleAttrValue.attrType = (uint)item2;
					battleAttrValue.value = battlePropertyData.forceValue;
					battleAttrbuteChangeInfo.attrValues.Add(battleAttrValue);
					break;
				}
				}
			}
			cSBattleAttrbuteChange.attrButeInfos.Add(battleAttrbuteChangeInfo);
		}
		m_propertyChangeValue.Clear();
		BattleService.AddAttrChangeInfo(cSBattleAttrbuteChange);
	}

	public void OnSyncSetBattleProperty(BattleAttrValue battleAttrValue, uint attrId)
	{
		if (m_entity.data.isMainControl)
		{
			return;
		}
		_ = 21;
		BattlePropertyData battlePropertyData = m_entity.data.aliveProperty.GetBattlePropertyData((int)attrId);
		if (battlePropertyData != null)
		{
			switch ((EntitySyncBattleProperty.BattleAttrSubType)battleAttrValue.attrType)
			{
			case EntitySyncBattleProperty.BattleAttrSubType.BaseChangeValue:
				battlePropertyData.dynamicBaseChangeValue.SetValue((int)battleAttrValue.attrTag, battleAttrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraChangeValue:
				battlePropertyData.dynamicExtraChangeValue.SetValue((int)battleAttrValue.attrTag, battleAttrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ChangePercent:
				battlePropertyData.dynamicChangePercentValue.SetValue((int)battleAttrValue.attrTag, battleAttrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.ForceValue:
				battlePropertyData.SetForceValue(battleAttrValue.value);
				break;
			case EntitySyncBattleProperty.BattleAttrSubType.BaseValue:
			case EntitySyncBattleProperty.BattleAttrSubType.ExtraValue:
			case EntitySyncBattleProperty.BattleAttrSubType.PercentValue:
				break;
			}
		}
	}

	private void ClearPropertyChange()
	{
		foreach (KeyValuePair<int, HashSet<EntitySyncBattleProperty.BattleAttrSubType>> item in m_propertyChangeValue)
		{
			AzurCollectionPool<HashSet<EntitySyncBattleProperty.BattleAttrSubType>, EntitySyncBattleProperty.BattleAttrSubType>.Release(item.Value);
		}
		m_propertyChangeValue.Clear();
	}

	public override void Dispose()
	{
		if (m_entity != null)
		{
			ClearPropertyChange();
			RemoveDynamicBattlePropertyEvent();
			m_entity.handler.beforeAttackHandler.Remove(OnBeforeAttackHandler);
		}
		base.Dispose();
	}

	public void OnUpdate()
	{
		SendPropertyChange();
	}

	public void ClearPauseData()
	{
	}
}
