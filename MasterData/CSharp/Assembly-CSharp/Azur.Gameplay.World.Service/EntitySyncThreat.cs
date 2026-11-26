using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service;

public class EntitySyncThreat : IClass
{
	private Dictionary<ulong, EntitySyncThreatDataBlock> syncThreatDataBlocks = new Dictionary<ulong, EntitySyncThreatDataBlock>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init()
	{
	}

	public void OnSyncThreat(ClientControlData clientControlDatas)
	{
		VarList varList = VarList.Get();
		if (syncThreatDataBlocks.TryGetValue(clientControlDatas.uuid, out var value))
		{
			value.OnReset();
			value.uuid = clientControlDatas.uuid;
		}
		else
		{
			value = ClassManager.Get<EntitySyncThreatDataBlock>();
			syncThreatDataBlocks.Add(clientControlDatas.uuid, value);
		}
		InsertThreatInfo(clientControlDatas, value);
		EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.OnEntityThreatSync, varList.AddULong(clientControlDatas.uuid));
	}

	private void InsertThreatInfo(ClientControlData item, EntitySyncThreatDataBlock syncThreatDataBlock)
	{
		foreach (HateInfo info in item.infoes)
		{
			if (!syncThreatDataBlock.threatInfos.TryGetValue(info.uuid, out var value))
			{
				value = ClassManager.Get<EntityThreatInfo>();
				syncThreatDataBlock.threatInfos.Add(info.uuid, value);
			}
			value.uuid = info.uuid;
			value.threatValue = info.value;
			value.attackTimeValue = info.opTime;
		}
	}

	public bool TryGetEntityThreatInfosByUUID(ulong uuid, out EntitySyncThreatDataBlock threatDataBlock)
	{
		return syncThreatDataBlocks.TryGetValue(uuid, out threatDataBlock);
	}

	public void OnReset()
	{
		if (syncThreatDataBlocks == null)
		{
			return;
		}
		foreach (KeyValuePair<ulong, EntitySyncThreatDataBlock> syncThreatDataBlock in syncThreatDataBlocks)
		{
			ClassManager.Free(syncThreatDataBlock.Value);
		}
		syncThreatDataBlocks.Clear();
	}

	public void GetAllUUID(List<ulong> uuidList)
	{
		if (syncThreatDataBlocks != null)
		{
			uuidList.AddRange(syncThreatDataBlocks.Keys);
		}
	}
}
