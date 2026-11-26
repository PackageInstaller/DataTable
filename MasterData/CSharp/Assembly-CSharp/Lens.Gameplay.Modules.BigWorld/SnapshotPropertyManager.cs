using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SnapshotPropertyManager : Singleton<SnapshotPropertyManager>
{
	public struct SimplePropertyData
	{
		public float externalBaseValue;

		public float externalExtraValue;

		public float externalPercentValue;

		public float baseValue;

		public BattlePropertyData.DynamicBattlePropertyValue dynamicExtraChangeValue;

		public BattlePropertyData.DynamicBattlePropertyValue dynamicChangePercentValue;

		public BattlePropertyData.DynamicBattlePropertyValue dynamicBaseChangeValue;

		public bool isRatio;

		public float ratio;

		public bool isForce;

		public float forceValue;

		public bool useMininumValue;

		public int minimumValue;

		public bool useMaximumValue;

		public int maximumValue;
	}

	private class Snapshot : IClass
	{
		public List<ShieldData> shieldOutputValueList;

		public Dictionary<int, SimplePropertyData> simplePropertyList;

		public float hp;

		public float sp;

		public Dictionary<int, int> consumElementPackCount;

		public float freeTime;

		public int writeFrame;

		public int readHitCount;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void InitData(AliveData data)
		{
			shieldOutputValueList = new List<ShieldData>();
			hp = data.aliveProperty.hp;
			sp = data.aliveProperty.sp;
			consumElementPackCount = new Dictionary<int, int>();
			simplePropertyList = new Dictionary<int, SimplePropertyData>(200);
			foreach (ShieldData shieldOutputValue in data.aliveProperty.shieldOutputValueList)
			{
				ShieldData shieldData = ClassManager.Get<ShieldData>();
				shieldData.Copy(shieldOutputValue);
				shieldOutputValueList.Add(shieldData);
			}
			data.aliveProperty.CloneBattlePropertyTo(ref simplePropertyList);
			foreach (KeyValuePair<int, int> item in data.skillSyncInfo.consumePackElementCount)
			{
				consumElementPackCount.set_Item(item.Key, item.Value);
			}
		}

		public void SetData(AliveData data)
		{
			if (shieldOutputValueList.Count > data.aliveProperty.shieldOutputValueList.Count)
			{
				for (int num = shieldOutputValueList.Count - 1; num >= data.aliveProperty.shieldOutputValueList.Count; num--)
				{
					ClassManager.Free(shieldOutputValueList.get_Item(num));
					shieldOutputValueList.RemoveAt(num);
				}
			}
			for (int i = 0; i < data.aliveProperty.shieldOutputValueList.Count; i++)
			{
				ShieldData shieldData = ((i >= shieldOutputValueList.Count) ? ClassManager.Get<ShieldData>() : shieldOutputValueList.get_Item(i));
				shieldData.Copy(data.aliveProperty.shieldOutputValueList.get_Item(i));
				if (i >= shieldOutputValueList.Count)
				{
					shieldOutputValueList.Add(shieldData);
				}
			}
			hp = data.aliveProperty.hp;
			sp = data.aliveProperty.sp;
			data.aliveProperty.CloneBattlePropertyTo(ref simplePropertyList);
			consumElementPackCount.Clear();
			foreach (KeyValuePair<int, int> item in data.skillSyncInfo.consumePackElementCount)
			{
				consumElementPackCount.set_Item(item.Key, item.Value);
			}
		}

		public void Clear()
		{
			foreach (ShieldData shieldOutputValue in shieldOutputValueList)
			{
				ClassManager.Free(shieldOutputValue);
			}
			shieldOutputValueList.Clear();
			foreach (SimplePropertyData value in simplePropertyList.Values)
			{
				value.dynamicBaseChangeValue.Clear();
				value.dynamicChangePercentValue.Clear();
				value.dynamicExtraChangeValue.Clear();
			}
			simplePropertyList.Clear();
			consumElementPackCount.Clear();
			freeTime = 0f;
			hp = 0f;
			sp = 0f;
			writeFrame = 0;
			readHitCount = 0;
		}

		public void OnReset()
		{
			foreach (ShieldData shieldOutputValue in shieldOutputValueList)
			{
				ClassManager.Free(shieldOutputValue);
			}
			shieldOutputValueList.Clear();
			foreach (SimplePropertyData value in simplePropertyList.Values)
			{
				value.dynamicBaseChangeValue.Clear();
				value.dynamicChangePercentValue.Clear();
				value.dynamicExtraChangeValue.Clear();
			}
			simplePropertyList.Clear();
			consumElementPackCount.Clear();
			freeTime = 0f;
			hp = 0f;
			sp = 0f;
			writeFrame = 0;
			readHitCount = 0;
		}
	}

	private enum ESnapshotMissReason
	{
		EntityNoTable,
		KeyAbsent,
		PropertyAbsent
	}

	private enum ESnapshotClearPhase
	{
		ExitGame,
		Reset
	}

	private Dictionary<int, Dictionary<ulong, Snapshot>> _snapshots = new Dictionary<int, Dictionary<ulong, Snapshot>>();

	private List<Snapshot> _snapshotPool = new List<Snapshot>(20);

	private List<Snapshot> _dynamicSnapshots = new List<Snapshot>();

	private const int MaxSnapshotWatchSlots = 256;

	private readonly HashSet<(int entityId, ulong key)> m_watchSlots = new HashSet<(int, ulong)>();

	private bool m_watchOverflowLogged;

	public override void Update()
	{
		if (_dynamicSnapshots.Count <= 0)
		{
			return;
		}
		for (int num = _dynamicSnapshots.Count - 1; num >= 0; num--)
		{
			if (Time.realtimeSinceStartup - _dynamicSnapshots.get_Item(num).freeTime >= 10f)
			{
				ClassManager.Free(_dynamicSnapshots.get_Item(num));
			}
			_dynamicSnapshots.RemoveAt(num);
		}
		base.Update();
	}

	private Snapshot GetSnapshot(AliveData data)
	{
		if (_dynamicSnapshots.Count > 0)
		{
			List<Snapshot> dynamicSnapshots = _dynamicSnapshots;
			Snapshot snapshot = dynamicSnapshots.get_Item(dynamicSnapshots.Count - 1);
			_dynamicSnapshots.RemoveAt(_dynamicSnapshots.Count - 1);
			snapshot.SetData(data);
			return snapshot;
		}
		if (_snapshotPool.Count > 0)
		{
			List<Snapshot> snapshotPool = _snapshotPool;
			Snapshot snapshot2 = snapshotPool.get_Item(snapshotPool.Count - 1);
			_snapshotPool.RemoveAt(_snapshotPool.Count - 1);
			snapshot2.SetData(data);
			return snapshot2;
		}
		Snapshot snapshot3 = ClassManager.Get<Snapshot>();
		snapshot3.InitData(data);
		return snapshot3;
	}

	public void AddSnapshot(int entityId, ulong key, AliveData data)
	{
		if (!_snapshots.ContainsKey(entityId))
		{
			_snapshots.Add(entityId, new Dictionary<ulong, Snapshot>());
		}
		if (!_snapshots.get_Item(entityId).ContainsKey(key))
		{
			Snapshot snapshot = GetSnapshot(data);
			snapshot.writeFrame = Time.frameCount;
			snapshot.readHitCount = 0;
			_snapshots.get_Item(entityId).Add(key, snapshot);
			if (Macro.IsDpsLogListening)
			{
				m_watchSlots.Contains((entityId, key));
			}
		}
		else if (Macro.IsDpsLogListening && m_watchSlots.Contains((entityId, key)))
		{
			_snapshots.get_Item(entityId).get_Item(key);
		}
	}

	public bool HasSnapshot(int entityId, ulong key)
	{
		if (_snapshots.TryGetValue(entityId, out var value))
		{
			return value.ContainsKey(key);
		}
		return false;
	}

	public float GetHp(int entityId, ulong key)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (value.TryGetValue(key, out var value2))
		{
			return value2.hp;
		}
		return 0f;
	}

	public float GetSp(int entityId, ulong key)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (value.TryGetValue(key, out var value2))
		{
			return value2.sp;
		}
		return 0f;
	}

	public List<ShieldData> GetShieldOutput(int entityId, ulong key)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return null;
		}
		if (value.TryGetValue(key, out var value2))
		{
			return value2.shieldOutputValueList;
		}
		return null;
	}

	public int GetConsumeElementPackCount(int entityId, ulong key, int consumeElementId)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0;
		}
		if (value2.consumElementPackCount.TryGetValue(consumeElementId, out var value3))
		{
			return value3;
		}
		return 0;
	}

	public float GetBattlePropertyCurrentValue(int entityId, ulong key, int id, bool isRatio = false, List<int> tags = null)
	{
		bool flag = Macro.IsDpsLogListening && IsSnapshotTraceProperty(id) && m_watchSlots.Contains((entityId, key));
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			if (flag)
			{
				LogSnapshotReadMiss(entityId, key, id, ESnapshotMissReason.EntityNoTable);
			}
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			if (flag)
			{
				LogSnapshotReadMiss(entityId, key, id, ESnapshotMissReason.KeyAbsent);
			}
			return 0f;
		}
		if (!value2.simplePropertyList.TryGetValue(id, out var value3))
		{
			if (flag)
			{
				LogSnapshotReadMiss(entityId, key, id, ESnapshotMissReason.PropertyAbsent);
			}
			return 0f;
		}
		if (Macro.IsDpsLogListening)
		{
			value2.readHitCount++;
		}
		return GetValue(value3, isRatio, tags);
	}

	public float GetExternalBaseValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.externalBaseValue;
	}

	public float GetExternalExtraValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.externalExtraValue;
	}

	public float GetExternalPercentValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.externalPercentValue;
	}

	public float GetBaseValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.baseValue;
	}

	public float GetDynamicExtraChangeValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.dynamicExtraChangeValue.GetValue();
	}

	public float GetDynamicChangePercentValue(int entityId, ulong key, int id)
	{
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			return 0f;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			return 0f;
		}
		value2.simplePropertyList.TryGetValue(id, out var value3);
		return value3.dynamicChangePercentValue.GetValue();
	}

	private float GetValue(SimplePropertyData data, bool isRatio = false, List<int> tags = null)
	{
		float result = 0f;
		float num = (isRatio ? data.ratio : 1f);
		if (num == 0f)
		{
			return result;
		}
		result = ((!data.isForce) ? (((data.baseValue + data.dynamicBaseChangeValue?.GetValue(tags)).GetValueOrDefault() * (1f + data.dynamicChangePercentValue?.GetValue(tags)).GetValueOrDefault() + data.dynamicExtraChangeValue?.GetValue(tags)).GetValueOrDefault() / num) : (data.forceValue / num));
		float min = result;
		float max = result;
		if (data.useMininumValue)
		{
			min = (float)data.minimumValue / data.ratio;
		}
		if (data.useMaximumValue)
		{
			max = (float)data.maximumValue / data.ratio;
		}
		return Mathf.Clamp(result, min, max);
	}

	public void RemoveSnapShot(int entityId, ulong key)
	{
		bool flag = Macro.IsDpsLogListening && m_watchSlots.Contains((entityId, key));
		Snapshot value2;
		if (!_snapshots.TryGetValue(entityId, out var value))
		{
			if (flag)
			{
				LogSnapshotCleanupMiss(entityId, key, ESnapshotMissReason.EntityNoTable);
			}
		}
		else if (!value.Remove(key, out value2))
		{
			if (flag)
			{
				LogSnapshotCleanupMiss(entityId, key, ESnapshotMissReason.KeyAbsent);
			}
		}
		else if (_snapshotPool.Count < 20)
		{
			value2.Clear();
			_snapshotPool.Add(value2);
		}
		else
		{
			value2.Clear();
			value2.freeTime = Time.realtimeSinceStartup;
			_dynamicSnapshots.Add(value2);
		}
	}

	private static bool IsSnapshotTraceProperty(int propertyId)
	{
		if (propertyId != 1 && propertyId != 7)
		{
			return propertyId == 229;
		}
		return true;
	}

	private static float GetSnapshotBaseValue(Snapshot snapshot, int propertyId)
	{
		if (!snapshot.simplePropertyList.TryGetValue(propertyId, out var value))
		{
			return -1f;
		}
		return value.baseValue;
	}

	private static string GetSnapshotMissReason(ESnapshotMissReason reason)
	{
		return reason switch
		{
			ESnapshotMissReason.EntityNoTable => "entity_no_table", 
			ESnapshotMissReason.KeyAbsent => "key_absent", 
			_ => "property_absent", 
		};
	}

	private static void LogSnapshotReadMiss(int entityId, ulong key, int propertyId, ESnapshotMissReason reason)
	{
	}

	private static void LogSnapshotCleanupMiss(int entityId, ulong key, ESnapshotMissReason reason)
	{
	}

	public void WatchSnapshotSlot(int entityId, ulong key)
	{
		if (!Macro.IsDpsLogListening)
		{
			m_watchSlots.Clear();
			m_watchOverflowLogged = false;
		}
		else if (m_watchSlots.Count >= 256)
		{
			if (!m_watchOverflowLogged)
			{
				m_watchOverflowLogged = true;
			}
		}
		else
		{
			m_watchSlots.Add((entityId, key));
		}
	}

	public bool TryGetSnapshotMeta(int entityId, ulong key, out int writeFrame, out int readHitCount, out int propertyCount)
	{
		writeFrame = 0;
		readHitCount = 0;
		propertyCount = 0;
		if (!_snapshots.TryGetValue(entityId, out var value) || !value.TryGetValue(key, out var value2))
		{
			return false;
		}
		writeFrame = value2.writeFrame;
		readHitCount = value2.readHitCount;
		propertyCount = value2.simplePropertyList.Count;
		return true;
	}

	private void ClearAll(ESnapshotClearPhase phase)
	{
		if (Macro.IsDpsLogListening)
		{
			int num = 0;
			foreach (Dictionary<ulong, Snapshot> value in _snapshots.Values)
			{
				num += value.Count;
			}
		}
		m_watchSlots.Clear();
		m_watchOverflowLogged = false;
		foreach (Dictionary<ulong, Snapshot> value2 in _snapshots.Values)
		{
			foreach (Snapshot value3 in value2.Values)
			{
				ClassManager.Free(value3);
			}
			value2.Clear();
		}
		_snapshots.Clear();
		foreach (Snapshot item in _snapshotPool)
		{
			ClassManager.Free(item);
		}
		_snapshotPool.Clear();
		foreach (Snapshot dynamicSnapshot in _dynamicSnapshots)
		{
			ClassManager.Free(dynamicSnapshot);
		}
		_dynamicSnapshots.Clear();
	}

	public override void ExitGame()
	{
		base.ExitGame();
		ClearAll(ESnapshotClearPhase.ExitGame);
	}

	public override void Reset()
	{
		base.Reset();
		ClearAll(ESnapshotClearPhase.Reset);
	}
}
