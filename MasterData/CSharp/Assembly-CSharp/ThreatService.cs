using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.World.Service;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

public class ThreatService : BaseService, IServiceUpdate, IService
{
	private Dictionary<ulong, EntitySyncThreatDataBlock> m_ThreatInfosCache = new Dictionary<ulong, EntitySyncThreatDataBlock>();

	public float updateFrequency => 0.5f;

	public override void InitService()
	{
		base.InitService();
		EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.OnEntityThreatSync, OnEntityThreatSync);
		EntityManager.entityBirthHandler.Add(OnBrith);
	}

	private void OnEntityThreatSync(EServiceEvent id, VarList args)
	{
		ulong uuid = args.GetUlong(0);
		AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(uuid);
		if (aliveEntityByUUID != null && aliveEntityByUUID.IsValid() && AzurWorld.service.entity.TryGetEntityThreatInfosByUUID(uuid, out var syncBattleProperty))
		{
			aliveEntityByUUID.data.aiProperty.InitAITargetList(syncBattleProperty);
		}
	}

	private void OnBrith(EntityHandle obj)
	{
		if (obj.entity is AliveEntity aliveEntity && AzurWorld.service.entity.TryGetEntityThreatInfosByUUID(aliveEntity.data.UUID, out var syncBattleProperty))
		{
			aliveEntity.data.aiProperty.InitAITargetList(syncBattleProperty);
		}
	}

	public override void Dispose()
	{
		ClearCache();
		EntityManager.entityBirthHandler.Remove(OnBrith);
		base.Dispose();
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_ThreatInfosCache.Count != 0)
		{
			SendCache();
		}
	}

	private void SendCache()
	{
		using (new ProfilerScopeName("ThreatService.SendCache"))
		{
			HateListInfoChange hateListInfoChange = ProtoFactory.Get<HateListInfoChange>();
			foreach (KeyValuePair<ulong, EntitySyncThreatDataBlock> item in m_ThreatInfosCache)
			{
				HateListInfo hateListInfo = ProtoFactory.Get<HateListInfo>();
				hateListInfo.uuid = item.Value.uuid;
				foreach (EntityThreatInfo value in item.Value.threatInfos.Values)
				{
					HateInfo hateInfo = ProtoFactory.Get<HateInfo>();
					hateInfo.uuid = value.uuid;
					hateInfo.value = value.threatValue;
					hateInfo.opTime = value.attackTimeValue;
					hateListInfo.infoes.Add(hateInfo);
				}
				hateListInfoChange.infoes.Add(hateListInfo);
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoBattleHateListInfoChange, hateListInfoChange, null, isMask: false);
			ClearCache();
		}
	}

	private void ClearCache()
	{
		foreach (EntitySyncThreatDataBlock value in m_ThreatInfosCache.Values)
		{
			ClassManager.Free(value);
		}
		m_ThreatInfosCache.Clear();
	}

	public void AddAttackTimeInfo(ulong uuid, Dictionary<ulong, double> addData)
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return;
		}
		if (!m_ThreatInfosCache.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntitySyncThreatDataBlock>();
			value.uuid = uuid;
		}
		foreach (KeyValuePair<ulong, double> addDatum in addData)
		{
			if (!value.threatInfos.TryGetValue(addDatum.Key, out var value2))
			{
				value2 = ClassManager.Get<EntityThreatInfo>();
				value.threatInfos.Add(addDatum.Key, value2);
			}
			value2.uuid = addDatum.Key;
			value2.attackTimeValue = (uint)addDatum.Value;
		}
		m_ThreatInfosCache.set_Item(uuid, value);
	}

	public void AddThreatInfo(ulong uuid, Dictionary<ulong, float> addData)
	{
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return;
		}
		if (!m_ThreatInfosCache.TryGetValue(uuid, out var value))
		{
			value = ClassManager.Get<EntitySyncThreatDataBlock>();
			value.uuid = uuid;
		}
		foreach (KeyValuePair<ulong, float> addDatum in addData)
		{
			if (!value.threatInfos.TryGetValue(addDatum.Key, out var value2))
			{
				value2 = ClassManager.Get<EntityThreatInfo>();
				value.threatInfos.Add(addDatum.Key, value2);
			}
			value2.uuid = addDatum.Key;
			value2.threatValue = (uint)addDatum.Value;
		}
		m_ThreatInfosCache.set_Item(uuid, value);
	}

	public void ClearPauseData()
	{
	}
}
