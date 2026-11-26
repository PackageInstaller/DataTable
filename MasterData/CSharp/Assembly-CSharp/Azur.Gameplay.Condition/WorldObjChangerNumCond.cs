using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class WorldObjChangerNumCond : WorldCondBase
{
	private int m_SpawnerId;

	private int m_MapId;

	private int m_ObjId;

	private int m_MaxCount;

	private int m_CurrentCount;

	private bool m_CareDel;

	private string m_SpawnerName;

	private List<int> m_WorldMapList = new List<int>();

	protected override ECondType OnGetCondType()
	{
		return ECondType.WorldObjChangerNum;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond.Count >= 5)
		{
			m_SpawnerId = cond.get_Item(1);
			m_MapId = cond.get_Item(2);
			m_ObjId = cond.get_Item(3);
			m_MaxCount = cond.get_Item(4);
			m_CareDel = cond.Count > 5 && cond.get_Item(5) == 1;
			GetSpawnerName();
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDynamicObjDel, OnServerDelWorldObj);
			m_WorldMapList.Clear();
		}
	}

	private void GetSpawnerName()
	{
		if (m_SpawnerId != 0)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerId);
			if (data == null)
			{
				return;
			}
			m_SpawnerName = data.name.value;
		}
		if (m_ObjId == 0)
		{
			return;
		}
		if (m_MapId == 0)
		{
			m_MapId = AzurWorld.Instance.CurWorldId;
		}
		TDWorldmap data2 = TDWorldmapTable.GetData(m_ObjId, m_MapId);
		if (!(data2 == null))
		{
			TDWorldSpawner data3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data2.spawnerId);
			if (!(data3 == null))
			{
				m_SpawnerName = data3.name.value;
			}
		}
	}

	protected override bool OnCheckCond()
	{
		return m_CurrentCount >= m_MaxCount;
	}

	protected override string OnShowMsg()
	{
		if (string.IsNullOrEmpty(GetLanguageKey()))
		{
			return string.Empty;
		}
		TDWords data = TDWordsTable.GetData(GetLanguageKey());
		if (data == null)
		{
			return string.Empty;
		}
		return StringTool.Format(data.words.value, m_SpawnerName, m_CurrentCount, m_MaxCount);
	}

	protected override void OnClear()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDynamicObjDel, OnServerDelWorldObj);
		m_CurrentCount = 0;
		m_SpawnerName = string.Empty;
		m_SpawnerId = 0;
		m_ObjId = 0;
		m_WorldMapList.Clear();
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int objId = args.GetInt(0);
		if (args.GetObject(1) is ObjectServerData { complete: not false } objectServerData)
		{
			OnMapObjectRefresh(objId, objectServerData.mapId);
		}
	}

	private void OnServerDelWorldObj(EWorldObjectEvent id, VarList args)
	{
		if (m_CareDel && (m_ObjId != 0 || m_SpawnerId != 0))
		{
			int objId = args.GetInt(0);
			int mapId = args.GetInt(1);
			OnMapObjectRefresh(objId, mapId);
		}
	}

	private void OnMapObjectRefresh(int objId, int mapId)
	{
		if ((m_MapId != 0 && mapId != m_MapId) || m_WorldMapList.Contains(objId))
		{
			return;
		}
		if (objId == m_ObjId)
		{
			ExecCheckFunc(objId);
		}
		else if (m_SpawnerId != 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(objId, mapId);
			if (!(data == null) && data.spawnerId == m_SpawnerId)
			{
				ExecCheckFunc(objId);
			}
		}
		else if (m_ObjId == 0 && m_SpawnerId == 0)
		{
			ExecCheckFunc(objId);
		}
	}

	private void ExecCheckFunc(int objId)
	{
		if (m_CurrentCount < m_MaxCount)
		{
			m_WorldMapList.Add(objId);
			m_CurrentCount++;
		}
		GetChangeCallback?.Invoke(GetId());
	}

	protected override void OnSetVariable<T>(T value)
	{
		if (!(value is List<int> list) || list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			if (!m_WorldMapList.Contains(item))
			{
				ExecCheckFunc(item);
			}
		}
	}
}
