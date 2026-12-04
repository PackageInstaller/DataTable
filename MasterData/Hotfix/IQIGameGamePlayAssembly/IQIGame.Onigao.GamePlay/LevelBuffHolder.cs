using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class LevelBuffHolder : IDisposable
{
	public BetterList<int, LevelBuffData> buffs { get; } = new BetterList<int, LevelBuffData>();

	public LevelBuffHostType hostType { get; private set; }

	public long hostId { get; private set; }

	public event Action<LevelBuffData> onBuffRemove;

	public event Action<LevelBuffData, bool, int> onBuffUpdate;

	public LevelBuffHolder(LevelBuffHostType hostType, long hostId)
	{
		this.hostType = hostType;
		this.hostId = hostId;
	}

	public void Init(List<LevelBuffPOD> buffPODs)
	{
		foreach (LevelBuffPOD buffPOD in buffPODs)
		{
			LevelBuffData levelBuffData = LevelBuffData.CreateLevelBuff(buffPOD);
			buffs.Add(levelBuffData.cid, levelBuffData);
		}
	}

	public void ProcessBuffChange(LevelBuffChangePOD changePod)
	{
		if (changePod.removeCid > 0 && buffs.TryGetValue(changePod.removeCid, out var value))
		{
			buffs.Remove(changePod.removeCid);
			DispatchBuffRemoveEvent(value);
			ClassPool.Put(value);
		}
		if (changePod.addOrChangePOD != null)
		{
			if (buffs.TryGetValue(changePod.addOrChangePOD.cid, out var value2))
			{
				int stack = value2.stack;
				value2.RefreshByPod(changePod.addOrChangePOD);
				DispatchBuffUpdateEvent(value2, isNew: false, value2.stack - stack);
			}
			else
			{
				LevelBuffData levelBuffData = LevelBuffData.CreateLevelBuff(changePod.addOrChangePOD);
				buffs.Add(levelBuffData.cid, levelBuffData);
				DispatchBuffUpdateEvent(levelBuffData, isNew: true, 1);
			}
		}
	}

	private void DispatchBuffUpdateEvent(LevelBuffData buffData, bool isNew, int addStack)
	{
		onBuffUpdate?.Invoke(buffData, arg2: true, addStack);
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateBuff, buffData, isNew, hostType, hostId);
	}

	private void DispatchBuffRemoveEvent(LevelBuffData buffData)
	{
		onBuffRemove?.Invoke(buffData);
		MsgDispatcher.Broadcast(MsgEventType.Level_RemoveBuff, buffData, hostType, hostId);
	}

	public bool ContainsBuff(int buffCid)
	{
		return buffs.ContainsKey(buffCid);
	}

	public void Clear(bool isForceClearAll)
	{
		List<int> list = ListPool<int>.Get();
		list.AddRange(buffs.keys);
		foreach (int item in list)
		{
			buffs.TryGetValue(item, out var value);
			if (isForceClearAll || !value.cfgBuff.IsSave)
			{
				ClassPool.Put(value);
				buffs.Remove(item);
			}
		}
		ListPool<int>.Put(list);
	}

	public void Dispose()
	{
		Clear(isForceClearAll: true);
		onBuffRemove = null;
		onBuffUpdate = null;
	}
}
