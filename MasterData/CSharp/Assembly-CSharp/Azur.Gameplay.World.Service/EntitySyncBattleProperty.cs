using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Service;

public class EntitySyncBattleProperty
{
	public enum BattleAttrSubType
	{
		BaseValue,
		ExtraValue,
		PercentValue,
		BaseChangeValue,
		ExtraChangeValue,
		ChangePercent,
		ForceValue,
		Max
	}

	private Dictionary<ulong, SyncBattleProperty> m_syncProperty;

	public void Init()
	{
		m_syncProperty = AzurCollectionPool<Dictionary<ulong, SyncBattleProperty>, KeyValuePair<ulong, SyncBattleProperty>>.Get();
		AzurWorld.service.net.AddListener(CSProtoIDType.SCProtoBattleAttrbuteNtf, OnBattleAttrbuteNtf);
	}

	private void OnBattleAttrbuteNtf(int errorcode, object msgdata)
	{
		if (msgdata is SCBattleAttrbute propertyValue)
		{
			SetPropertyValue(propertyValue);
		}
	}

	private void OnBattleAttrbuteChangeSync(int errorcode, object msgdata)
	{
		if (msgdata is SyncBattleAttrbuteChange propertyValue)
		{
			SetPropertyValue(propertyValue);
		}
	}

	private void SetPropertyValue(SCBattleAttrbute scBattleAttrbute)
	{
		SetPropertyValue(scBattleAttrbute.uuid, scBattleAttrbute.attrButeInfos);
	}

	public void SetPropertyValue(ulong uuid, List<BattleAttrbuteChangeInfo> attrbuteChangeInfos)
	{
		if (!m_syncProperty.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<SyncBattleProperty>();
			m_syncProperty.Add(uuid, value);
		}
		value.SetPropertyValue(attrbuteChangeInfos);
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(uuid)?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.isAlive)
		{
			return;
		}
		for (int i = 0; i < attrbuteChangeInfos.Count; i++)
		{
			BattleAttrbuteChangeInfo battleAttrbuteChangeInfo = attrbuteChangeInfos.get_Item(i);
			if (battleAttrbuteChangeInfo.attrValues.Count > 0)
			{
				for (int j = 0; j < battleAttrbuteChangeInfo.attrValues.Count; j++)
				{
					BattleAttrValue battleAttrValue = battleAttrbuteChangeInfo.attrValues.get_Item(j);
					aliveEntity.battlePropertyNetWork?.OnSyncSetBattleProperty(battleAttrValue, battleAttrbuteChangeInfo.attrId);
				}
			}
		}
	}

	private void SetPropertyValue(SyncBattleAttrbuteChange syncBattleAttrbuteChange)
	{
		if (syncBattleAttrbuteChange.attrButeInfos != null)
		{
			SetPropertyValue(syncBattleAttrbuteChange.uuid, syncBattleAttrbuteChange.attrButeInfos);
		}
	}

	public bool TryGetSyncBattlePropertyData(ulong uuid, out SyncBattleProperty syncBattleProperty)
	{
		return m_syncProperty.TryGetValue(uuid, out syncBattleProperty);
	}

	public void RemoveProperty(ulong uuid)
	{
		if (m_syncProperty.Remove(uuid, out var value))
		{
			ClassManager.Free(value);
		}
	}

	public void OnReset()
	{
		AzurWorld.service.net.RemoveListener(CSProtoIDType.SCProtoBattleAttrbuteChangeSync, OnBattleAttrbuteChangeSync);
		AzurWorld.service.net.RemoveListener(CSProtoIDType.SCProtoBattleAttrbuteNtf, OnBattleAttrbuteNtf);
		if (m_syncProperty == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, SyncBattleProperty> item in m_syncProperty)
		{
			ClassManager.Free(item.Value);
		}
		m_syncProperty.Clear();
		AzurCollectionPool<Dictionary<ulong, SyncBattleProperty>, KeyValuePair<ulong, SyncBattleProperty>>.Release(m_syncProperty);
		m_syncProperty = null;
	}

	public void ClearData()
	{
		if (m_syncProperty == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, SyncBattleProperty> item in m_syncProperty)
		{
			ClassManager.Free(item.Value);
		}
		m_syncProperty.Clear();
	}
}
