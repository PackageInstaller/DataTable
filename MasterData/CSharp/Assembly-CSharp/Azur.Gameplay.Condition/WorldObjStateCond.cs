using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Condition;

public class WorldObjStateCond : WorldCondBase
{
	private int m_MapId;

	private int m_WorldObjId;

	private bool m_State;

	private string m_SpawnerName;

	protected override ECondType OnGetCondType()
	{
		return ECondType.WorldObjState;
	}

	protected override void OnInit(List<int> cond)
	{
		m_MapId = cond.get_Item(1);
		m_WorldObjId = cond.get_Item(2);
		m_State = cond.get_Item(3) == 1;
		GetSpawnerName(m_MapId, m_WorldObjId);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
	}

	private void GetSpawnerName(int mapId, int worldMapId)
	{
		if (mapId == 0)
		{
			mapId = AzurWorld.Instance.CurWorldId;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (!(data == null))
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (!(data2 == null))
			{
				m_SpawnerName = data2.name.value;
			}
		}
	}

	protected override bool OnCheckCond()
	{
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(m_WorldObjId);
		if (serverData == null)
		{
			return false;
		}
		return serverData.complete == m_State;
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
		return StringTool.Format(data.words.value, m_SpawnerName);
	}

	protected override void OnClear()
	{
		m_MapId = 0;
		m_WorldObjId = 0;
		m_State = false;
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnServerDataSync);
	}

	private void OnServerDataSync(EWorldObjectEvent id, VarList args)
	{
		if (args.GetInt(0) == m_WorldObjId && args.GetObject(1) is ObjectServerData objectServerData && (m_MapId == 0 || objectServerData.mapId == m_MapId) && objectServerData.complete == m_State)
		{
			GetChangeCallback?.Invoke(GetId());
		}
	}
}
