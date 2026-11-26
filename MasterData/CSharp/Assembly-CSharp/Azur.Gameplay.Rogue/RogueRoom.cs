using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueRoom : BaseRogueData
{
	public uint roomGuid;

	public uint confirmContentId;

	public ERogueRoomStatus state;

	public uint roomId;

	public ERogueNodeType roomType;

	public int roomSubTypeValue;

	public List<uint> preNodeList;

	public List<uint> nextNodeList;

	public int nodeSort;

	public List<RefreshData> curRefreshData;

	public uint levelId => roomGuid >> 16;

	public override void OnReset()
	{
		roomGuid = 0u;
		confirmContentId = 0u;
		confirmContentId = 0u;
		state = ERogueRoomStatus.None;
		preNodeList?.Clear();
		preNodeList = null;
		nextNodeList?.Clear();
		nextNodeList = null;
		nodeSort = 0;
		curRefreshData?.Clear();
		curRefreshData = null;
	}

	public void PopulateRoomServerData(NodeData serverData, uint curRoomGuid)
	{
		if (serverData.ShouldSerializeNodeUid())
		{
			roomGuid = serverData.nodeUid;
		}
		if (serverData.ShouldSerializeDungeonId())
		{
			confirmContentId = serverData.dungeonId;
		}
		if (serverData.ShouldSerializeNodeId())
		{
			roomId = serverData.nodeId;
		}
		if (serverData.ShouldSerializeState())
		{
			ERogueRoomStatus eRogueRoomStatus = (ERogueRoomStatus)serverData.state;
			if (curRoomGuid == roomGuid && state != eRogueRoomStatus && eRogueRoomStatus == ERogueRoomStatus.Completed)
			{
				AzurWorld.rogueMgr.Dispatch(ERogueEvent.CurRoomCompleted);
			}
			state = eRogueRoomStatus;
		}
		if (preNodeList == null)
		{
			preNodeList = new List<uint>();
		}
		if (serverData.preNodes != null)
		{
			preNodeList.Clear();
			preNodeList.AddRange(serverData.preNodes);
		}
		if (nextNodeList == null)
		{
			nextNodeList = new List<uint>();
		}
		if (serverData.nextNodes != null)
		{
			nextNodeList.Clear();
			nextNodeList.AddRange(serverData.nextNodes);
		}
		TDRogueGraphNode data = TDBaseTable<TDRogueGraphNodeTable, TDRogueGraphNode, int>.GetData((int)serverData.nodeId);
		roomType = (ERogueNodeType)data.nodeType;
		roomSubTypeValue = data.nodeSubType;
		if (serverData.ShouldSerializeNodeKey())
		{
			nodeSort = TDBaseTable<TDRogueGraphTable, TDRogueGraph, int>.GetData((int)serverData.nodeKey).nodeSort;
		}
		if (serverData.refreshDatas != null)
		{
			curRefreshData = serverData.refreshDatas;
			AzurWorld.rogueMgr.Dispatch(ERogueEvent.RogueInsideRefreshCount);
		}
	}
}
