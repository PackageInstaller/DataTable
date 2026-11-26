using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.AreaTriggerBuff;

public class AreaTriggerBuffManager : BasePlay
{
	private class TriggeredBuff
	{
		private Dictionary<int, HashSet<(int, int, int)>> m_TriggeredBuffElements = new Dictionary<int, HashSet<(int, int, int)>>();

		public IReadOnlyCollection<int> BuffElementIds => m_TriggeredBuffElements.Keys;

		public bool HasAnyData => m_TriggeredBuffElements.Count > 0;

		public bool OnTriggerAdd(int buffElementId, int worldMapId, int triggerEntityId, int worldBuffId)
		{
			bool result = false;
			(int, int, int) item = (worldMapId, triggerEntityId, worldBuffId);
			if (m_TriggeredBuffElements.TryGetValue(buffElementId, out var value))
			{
				value.Add(item);
			}
			else
			{
				result = true;
				value = AzurCollectionPool<HashSet<(int, int, int)>, (int, int, int)>.Get();
				value.Add(item);
				m_TriggeredBuffElements.Add(buffElementId, value);
			}
			return result;
		}

		public bool OnTriggerRemove(int buffElementId, int worldMapId, int triggerEntityId, int worldBuffId)
		{
			bool result = false;
			(int, int, int) item = (worldMapId, triggerEntityId, worldBuffId);
			if (m_TriggeredBuffElements.TryGetValue(buffElementId, out var value))
			{
				value.Remove(item);
				if (value.Count == 0)
				{
					result = true;
					AzurCollectionPool<HashSet<(int, int, int)>, (int, int, int)>.Release(value);
					m_TriggeredBuffElements.Remove(buffElementId);
				}
			}
			return result;
		}

		public void GetAllTrigger(ref HashSet<(int, int, int)> triggers)
		{
			triggers.Clear();
			foreach (int key in m_TriggeredBuffElements.Keys)
			{
				HashSet<(int, int, int)> other = m_TriggeredBuffElements.get_Item(key);
				triggers.UnionWith(other);
			}
		}

		public bool HasBuffElement(int buffElementId)
		{
			return m_TriggeredBuffElements.ContainsKey(buffElementId);
		}

		public bool IsTriggerEntityAdded(int buffElementId, int triggerWorldMapId, int triggerEntityId, int worldBuffId)
		{
			if (!m_TriggeredBuffElements.TryGetValue(buffElementId, out var value))
			{
				return false;
			}
			return value.Contains((triggerWorldMapId, triggerEntityId, worldBuffId));
		}

		public void OnReset()
		{
			foreach (KeyValuePair<int, HashSet<(int, int, int)>> triggeredBuffElement in m_TriggeredBuffElements)
			{
				AzurCollectionPool<HashSet<(int, int, int)>, (int, int, int)>.Release(triggeredBuffElement.Value);
			}
			m_TriggeredBuffElements.Clear();
		}
	}

	private struct QueuedBuffData(int worldMapId, int triggerEntityId, int targetEntityId, int buffId, bool isAdd) : IEquatable<QueuedBuffData>
	{
		public int WorldMapId = worldMapId;

		public int WorldBuffId = buffId;

		public int TriggerEntityId = triggerEntityId;

		public int TargetEntityId = targetEntityId;

		public bool IsAdd = isAdd;

		public bool Equals(QueuedBuffData other)
		{
			if (WorldMapId == other.WorldMapId && TriggerEntityId == other.TriggerEntityId && TargetEntityId == other.TargetEntityId)
			{
				return IsAdd == other.IsAdd;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(WorldMapId, TriggerEntityId, TargetEntityId, IsAdd);
		}
	}

	private Dictionary<int, TriggeredBuff> m_AddedBuffMap = new Dictionary<int, TriggeredBuff>();

	private List<QueuedBuffData> m_BuffQueue = new List<QueuedBuffData>();

	private bool m_IsCheckingQueue;

	private string LogTag => "AreaTriggerBuffManager";

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	protected override void OnUpdate(float deltaTime)
	{
		UpdateQueue();
	}

	public void TryTriggerAddBuff(int triggerEntityId, int targetEntityId, int worldMapId, int buffId = 0)
	{
		if (TryGetBuffElementId(worldMapId, buffId, out var buffElementId) && !CheckQueueHasOpposite(triggerEntityId, targetEntityId, worldMapId, buffId, isAdd: true) && (!TryGetTriggeredBuff(targetEntityId, out var buffData) || !buffData.IsTriggerEntityAdded(buffElementId, worldMapId, triggerEntityId, buffId) || CheckIsProcessingDataOpposite(triggerEntityId, targetEntityId, worldMapId, buffId, isAdd: true)))
		{
			ProcessAfterServerResponse(new QueuedBuffData(worldMapId, triggerEntityId, targetEntityId, buffId, isAdd: true), isSucceeded: true);
		}
	}

	public void TryTriggerRemoveBuff(int triggerEntityId, int targetEntityId, int worldMapId, int buffId = 0)
	{
		if (TryGetBuffElementId(worldMapId, buffId, out var buffElementId) && !CheckQueueHasOpposite(triggerEntityId, targetEntityId, worldMapId, buffId, isAdd: false) && (CheckIsProcessingDataOpposite(triggerEntityId, targetEntityId, worldMapId, buffId, isAdd: false) || (TryGetTriggeredBuff(targetEntityId, out var buffData) && buffData.HasBuffElement(buffElementId))))
		{
			ProcessAfterServerResponse(new QueuedBuffData(worldMapId, triggerEntityId, targetEntityId, buffId, isAdd: false), isSucceeded: true);
		}
	}

	private TriggeredBuff GetOrCreateBuffData(int targetEntityId)
	{
		if (!m_AddedBuffMap.TryGetValue(targetEntityId, out var value))
		{
			value = PoolManager.Instance.FastGet<TriggeredBuff>();
			m_AddedBuffMap.set_Item(targetEntityId, value);
		}
		return value;
	}

	private bool TryGetTriggeredBuff(int targetEntityId, out TriggeredBuff buffData)
	{
		return m_AddedBuffMap.TryGetValue(targetEntityId, out buffData);
	}

	private void ReleaseBuffData(int targetEntityId)
	{
		if (m_AddedBuffMap.TryGetValue(targetEntityId, out var value))
		{
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
			m_AddedBuffMap.Remove(targetEntityId);
		}
	}

	private void ClearData()
	{
		foreach (KeyValuePair<int, TriggeredBuff> item in m_AddedBuffMap)
		{
			TriggeredBuff value = item.Value;
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
		}
		m_AddedBuffMap.Clear();
	}

	public void OnExitMap()
	{
		RemoveAllBuffs();
	}

	private void AddIntoQueue(int triggerEntityId, int targetEntityId, int worldMapId, int buffId, bool isAdd)
	{
		QueuedBuffData item = new QueuedBuffData(worldMapId, triggerEntityId, targetEntityId, buffId, isAdd);
		if (!m_BuffQueue.Contains(item))
		{
			m_BuffQueue.Add(item);
		}
	}

	private bool CheckQueueHasOpposite(int triggerEntityId, int targetEntityId, int worldMapId, int buffId, bool isAdd)
	{
		QueuedBuffData other = new QueuedBuffData(worldMapId, triggerEntityId, targetEntityId, buffId, !isAdd);
		for (int num = m_BuffQueue.Count - 1; num > 0; num--)
		{
			if (m_BuffQueue.get_Item(num).Equals(other))
			{
				m_BuffQueue.RemoveAt(num);
				return true;
			}
		}
		return false;
	}

	private bool CheckIsProcessingDataOpposite(int triggerEntityId, int targetEntityId, int worldMapId, int buffId, bool isAdd)
	{
		if (m_BuffQueue.Count == 0)
		{
			return false;
		}
		QueuedBuffData other = new QueuedBuffData(worldMapId, triggerEntityId, targetEntityId, buffId, !isAdd);
		return m_BuffQueue.get_Item(0).Equals(other);
	}

	private void UpdateQueue()
	{
		if (!m_IsCheckingQueue && m_BuffQueue.Count != 0)
		{
			m_IsCheckingQueue = true;
			QueuedBuffData buffData = m_BuffQueue.First();
			ProcessQueuedBuffData(buffData);
		}
	}

	private void ProcessQueuedBuffData(QueuedBuffData buffData)
	{
		CSWorldCheckAreaBuff cSWorldCheckAreaBuff = ProtoFactory.Get<CSWorldCheckAreaBuff>();
		cSWorldCheckAreaBuff.objId = (uint)buffData.WorldMapId;
		cSWorldCheckAreaBuff.bIn = buffData.IsAdd;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldCheckAreaBuff, cSWorldCheckAreaBuff, AreaTriggerServerRsp, isMask: false);
	}

	private void AreaTriggerServerRsp(int errorCode, object msgData)
	{
		if (m_BuffQueue.Count == 0)
		{
			MJLog.LogError("AreaTriggerBuff: AreaTriggerServerRsp 队列为空, 请检查逻辑", ELogModule.AreaTriggerBuff);
			return;
		}
		QueuedBuffData buffData = m_BuffQueue.First();
		m_BuffQueue.RemoveAt(0);
		m_IsCheckingQueue = false;
		ProcessAfterServerResponse(in buffData, errorCode == 0);
	}

	private void ProcessAfterServerResponse(in QueuedBuffData buffData, bool isSucceeded)
	{
		if (TryGetBuffElementId(buffData.WorldMapId, buffData.WorldBuffId, out var buffElementId) && isSucceeded)
		{
			if (buffData.IsAdd)
			{
				AddBuffElement(buffData.TargetEntityId, buffElementId, buffData.TriggerEntityId, buffData.WorldMapId, buffData.WorldBuffId);
			}
			else
			{
				RemoveBuffElement(buffData.TargetEntityId, buffElementId, buffData.TriggerEntityId, buffData.WorldMapId, buffData.WorldBuffId);
			}
		}
	}

	private void AddBuffElement(int targetEntityId, int buffElementId, int triggerEntityId, int worldMapId, int worldBuffId)
	{
		if (GetOrCreateBuffData(targetEntityId).OnTriggerAdd(buffElementId, worldMapId, triggerEntityId, worldBuffId))
		{
			AliveElementSystem.InjectElement(buffElementId, 0, triggerEntityId, targetEntityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
			{
				relatedIndex = 0uL,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 12L,
				opTime = (ulong)TimeUtility.NowMillisecond
			}, null, 0, null, 0, 0uL);
		}
	}

	private void RemoveBuffElement(int targetEntityId, int buffElementId, int triggerEntityId = 0, int worldMapId = 0, int worldBuffId = 0)
	{
		if (!TryGetTriggeredBuff(targetEntityId, out var buffData))
		{
			return;
		}
		bool flag = true;
		if (worldMapId != 0 || worldBuffId != 0)
		{
			flag = buffData.OnTriggerRemove(buffElementId, worldMapId, triggerEntityId, worldBuffId);
			if (!buffData.HasAnyData)
			{
				ReleaseBuffData(targetEntityId);
			}
		}
		if (flag)
		{
			AliveElementSystem.FreeElementByConfigID(buffElementId, targetEntityId);
		}
	}

	private void RemoveAllBuffs()
	{
		foreach (KeyValuePair<int, TriggeredBuff> item in m_AddedBuffMap)
		{
			int key = item.Key;
			foreach (int buffElementId in item.Value.BuffElementIds)
			{
				RemoveBuffElement(key, buffElementId);
			}
		}
		ClearData();
	}

	private bool TryGetBuffElementId(int worldMapId, int buffId, out int buffElementId)
	{
		buffElementId = 0;
		if (worldMapId == 0)
		{
			if (buffId <= 0)
			{
				return false;
			}
			TDWorldBuff data = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData(buffId);
			if (data == null)
			{
				return false;
			}
			buffElementId = data.buffElementId;
			return buffElementId != 0;
		}
		TDWorldmap data2 = TDWorldmapTable.GetData(worldMapId, AzurWorld.Instance.CurWorldId);
		if (data2 == null)
		{
			return false;
		}
		int num = ((buffId <= 0) ? data2.expandId : buffId);
		if (num == 0)
		{
			return false;
		}
		TDWorldBuff data3 = TDBaseTable<TDWorldBuffTable, TDWorldBuff, int>.GetData(num);
		if (data3 == null)
		{
			return false;
		}
		buffElementId = data3.buffElementId;
		return buffElementId != 0;
	}
}
