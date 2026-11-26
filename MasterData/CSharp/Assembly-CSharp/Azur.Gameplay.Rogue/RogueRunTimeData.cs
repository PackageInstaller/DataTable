using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueRunTimeData : BaseRogueData
{
	public uint rogueId;

	public uint graphId;

	public uint beginRoomGuid;

	public uint curRoomGuid;

	public uint endRoomGuid;

	public uint level;

	public Dictionary<uint, RogueRoom> roomMapData { get; private set; } = new Dictionary<uint, RogueRoom>();

	public RogueCarpHolderData carpHolder { get; private set; } = new RogueCarpHolderData();

	public RogueDragonHolderData dragonHolder { get; private set; } = new RogueDragonHolderData();

	public RogueDialogueData dialogueEvent { get; private set; } = new RogueDialogueData();

	public RogueCurrencyData currencyData { get; private set; } = new RogueCurrencyData();

	public Dictionary<int, int> realTimeCarpWeight { get; private set; } = new Dictionary<int, int>();

	public override void OnReset()
	{
		rogueId = 0u;
		graphId = 0u;
		beginRoomGuid = 0u;
		curRoomGuid = 0u;
		endRoomGuid = 0u;
		level = 0u;
		foreach (RogueRoom value in roomMapData.Values)
		{
			value.OnReset();
			PoolManager.Instance.FastRecycle(value);
		}
		roomMapData?.Clear();
		carpHolder.OnReset();
		dragonHolder.OnReset();
		dialogueEvent.OnReset();
	}

	public void PopulateGraphServerData(GraphData serverData)
	{
		if (serverData.ShouldSerializeBeginUid())
		{
			beginRoomGuid = serverData.beginUid;
		}
		if (serverData.ShouldSerializeEndUid())
		{
			endRoomGuid = serverData.endUid;
		}
		if (serverData.ShouldSerializeGraphId())
		{
			graphId = serverData.graphId;
		}
		if (serverData.ShouldSerializeCurrUid())
		{
			curRoomGuid = serverData.currUid;
		}
		if (serverData.ShouldSerializeRogueId())
		{
			rogueId = serverData.rogueId;
		}
		if (serverData.ShouldSerializeLevel())
		{
			level = serverData.level;
		}
		if (serverData.nodeDatas == null)
		{
			return;
		}
		foreach (NodeData nodeData in serverData.nodeDatas)
		{
			if (!roomMapData.TryGetValue(nodeData.nodeUid, out var value))
			{
				value = PoolManager.Instance.FastGet<RogueRoom>();
				roomMapData.set_Item(nodeData.nodeUid, value);
			}
			value.PopulateRoomServerData(nodeData, curRoomGuid);
		}
	}

	public void UpdateGraphServerData(GraphData serverData)
	{
		if (serverData.ShouldSerializeBeginUid())
		{
			beginRoomGuid = serverData.beginUid;
		}
		if (serverData.ShouldSerializeEndUid())
		{
			endRoomGuid = serverData.endUid;
		}
		if (serverData.ShouldSerializeGraphId())
		{
			graphId = serverData.graphId;
		}
		if (serverData.ShouldSerializeCurrUid())
		{
			curRoomGuid = serverData.currUid;
		}
		if (serverData.ShouldSerializeRogueId())
		{
			rogueId = serverData.rogueId;
		}
		if (serverData.ShouldSerializeLevel())
		{
			level = serverData.level;
		}
		if (serverData.nodeDatas == null)
		{
			return;
		}
		foreach (NodeData nodeData in serverData.nodeDatas)
		{
			if (nodeData.ShouldSerializeNodeUid())
			{
				roomMapData.TryGetValue(nodeData.nodeUid, out var value);
				value.PopulateRoomServerData(nodeData, curRoomGuid);
			}
		}
	}

	public void InstallCarpDragonData(RogueLikeCarpDragonData serverData)
	{
		if (serverData.carpIds != null)
		{
			carpHolder.Populate(serverData.carpIds);
		}
		else
		{
			carpHolder.Populate(new uint[0]);
		}
		if (serverData.dragons != null)
		{
			List<RogueLikeDragonInfo> dragons = serverData.dragons;
			List<int> list = new List<int>(serverData.dragons.Count);
			Dictionary<int, int> dictionary = new Dictionary<int, int>(serverData.dragons.Count);
			foreach (RogueLikeDragonInfo item in dragons)
			{
				list.Add((int)item.dragonId);
				dictionary.Add((int)item.dragonId, (int)item.activeLevel);
			}
			dragonHolder.Populate(list, dictionary);
		}
		if (serverData.currencys != null)
		{
			if (serverData.currencys.Count > 0)
			{
				currencyData.Populate((int)serverData.currencys.get_Item(0).currencyId, (int)serverData.currencys.get_Item(0).currencyNum);
				return;
			}
			int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("ROGUE_INSIDE_SHOP_COIN_ID", 402);
			currencyData.Populate(dataByDefaultInt, 0);
		}
	}

	public void PopulateDialogueEventData(RogueLikeEvent serverData)
	{
		dialogueEvent.Populate(serverData);
	}

	public RogueRoom GetCurRogueRoom()
	{
		return roomMapData.get_Item(curRoomGuid);
	}
}
