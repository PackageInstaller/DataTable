using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Cysharp.Text;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class RogueDebugPanel : MonoBehaviour, IPanelProvider
{
	private delegate void AssetInfoAction(ref Utf16ValueStringBuilder sb);

	public LTextMeshProUGUI richText;

	private Utf16ValueStringBuilder content;

	private Dictionary<string, AssetInfoAction> infoDic = new Dictionary<string, AssetInfoAction>();

	private Dictionary<int, List<RogueRoom>> level2RoomListDic = new Dictionary<int, List<RogueRoom>>();

	private Dictionary<uint, int> guid2LevelDic = new Dictionary<uint, int>();

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}

	private void Awake()
	{
		content = ZString.CreateStringBuilder();
		InitAssetDict();
	}

	private void OnEnable()
	{
		if (AzurWorld.rogueMgr != null && AzurWorld.rogueMgr.isInRogue)
		{
			AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshGraphInfo, RefreshInfo);
			AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RefreshGraphInfo, RefreshInfo);
			CalculateNodeLevel();
			UpdateRogueInfo();
		}
	}

	private void OnDisable()
	{
		if (AzurWorld.rogueMgr != null && AzurWorld.rogueMgr.isInRogue)
		{
			AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RefreshGraphInfo, RefreshInfo);
		}
	}

	private void RefreshInfo(ERogueEvent id, VarList arg)
	{
		if (AzurWorld.rogueMgr.isInRogue)
		{
			CalculateNodeLevel();
			UpdateRogueInfo();
		}
	}

	private void InitAssetDict()
	{
		infoDic.Add("肉鸽id", RogueId);
		infoDic.Add("图id", GraphId);
		infoDic.Add("场景id", SceneId);
		infoDic.Add("副本id", DungeonId);
		infoDic.Add("层数", Level);
		infoDic.Add("房间唯一id", RoomGuid);
		infoDic.Add("房间类型", RoomType);
		infoDic.Add("后置房间", NextRoom);
		infoDic.Add("boss房间", BossRoom);
		infoDic.Add("兄弟房间", BrotherRoom);
	}

	private void UpdateRogueInfo()
	{
		foreach (KeyValuePair<string, AssetInfoAction> item in infoDic)
		{
			content.Append(item.Key);
			content.Append(":");
			item.Value(ref content);
			content.Append("\n");
		}
		richText.text = content.ToString();
		content.Clear();
	}

	private void RogueId(ref Utf16ValueStringBuilder sb)
	{
		uint rogueId = AzurWorld.rogueMgr.rogueRuntimeData.rogueId;
		sb.Append(rogueId);
	}

	private void GraphId(ref Utf16ValueStringBuilder sb)
	{
		uint graphId = AzurWorld.rogueMgr.rogueRuntimeData.graphId;
		sb.Append(graphId);
	}

	private void SceneId(ref Utf16ValueStringBuilder sb)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		sb.Append(curWorldId);
	}

	private void DungeonId(ref Utf16ValueStringBuilder sb)
	{
		uint confirmContentId = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().confirmContentId;
		sb.Append(confirmContentId);
	}

	private void Level(ref Utf16ValueStringBuilder sb)
	{
		uint level = AzurWorld.rogueMgr.rogueRuntimeData.level;
		sb.Append(level);
	}

	private void RoomGuid(ref Utf16ValueStringBuilder sb)
	{
		uint curRoomGuid = AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid;
		sb.Append(curRoomGuid);
	}

	private void RoomType(ref Utf16ValueStringBuilder sb)
	{
		ERogueNodeType roomType = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().roomType;
		sb.Append(roomType);
	}

	private void NextRoom(ref Utf16ValueStringBuilder sb)
	{
		int num = guid2LevelDic.get_Item(AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid);
		List<uint> nextNodeList = AzurWorld.rogueMgr.rogueRuntimeData.GetCurRogueRoom().nextNodeList;
		if (!level2RoomListDic.TryGetValue(num + 1, out var value))
		{
			return;
		}
		sb.Append("与本房间相连：");
		foreach (RogueRoom item in value)
		{
			if (nextNodeList.Contains(item.roomGuid))
			{
				sb.AppendFormat("[{0},{1},{2}]", item.roomGuid, item.confirmContentId, item.roomType);
			}
		}
		sb.Append("与本房间不相连：");
		foreach (RogueRoom item2 in value)
		{
			if (!nextNodeList.Contains(item2.roomGuid))
			{
				sb.AppendFormat("[{0},{1},{2}]", item2.roomGuid, item2.confirmContentId, item2.roomType);
			}
		}
	}

	private void BossRoom(ref Utf16ValueStringBuilder sb)
	{
		foreach (RogueRoom value in AzurWorld.rogueMgr.rogueRuntimeData.roomMapData.Values)
		{
			if (value.roomType == ERogueNodeType.Battle && value.roomSubTypeValue == 3)
			{
				sb.AppendFormat("[{0},{1},{2},{3}]", value.levelId, value.roomGuid, value.confirmContentId, value.roomType);
			}
		}
	}

	private void BrotherRoom(ref Utf16ValueStringBuilder sb)
	{
		int key = guid2LevelDic.get_Item(AzurWorld.rogueMgr.rogueRuntimeData.curRoomGuid);
		if (!level2RoomListDic.TryGetValue(key, out var value))
		{
			return;
		}
		foreach (RogueRoom item in value)
		{
			sb.AppendFormat("[{0},{1},{2}]", item.roomGuid, item.confirmContentId, item.roomType);
		}
	}

	private void CalculateNodeLevel()
	{
		Dictionary<uint, RogueRoom> roomMapData = AzurWorld.rogueMgr.rogueRuntimeData.roomMapData;
		HashSet<uint> hashSet = new HashSet<uint>();
		Queue<(uint, int)> val = new Queue<(uint, int)>();
		level2RoomListDic.Clear();
		guid2LevelDic.Clear();
		List<RogueRoom> list = new List<RogueRoom>();
		foreach (RogueRoom value in roomMapData.Values)
		{
			if (value.preNodeList == null || value.preNodeList.Count == 0)
			{
				list.Add(value);
			}
		}
		if (list.Count == 0 && roomMapData.Count > 0)
		{
			RogueRoom item = roomMapData.Values.First();
			list.Add(item);
		}
		foreach (RogueRoom item2 in list)
		{
			val.Enqueue((item2.roomGuid, 0));
		}
		while (val.Count > 0)
		{
			var (num, num2) = val.Dequeue();
			if (hashSet.Contains(num) || !roomMapData.ContainsKey(num))
			{
				continue;
			}
			hashSet.Add(num);
			RogueRoom rogueRoom = roomMapData.get_Item(num);
			if (!level2RoomListDic.ContainsKey(num2))
			{
				level2RoomListDic.set_Item(num2, new List<RogueRoom>());
			}
			level2RoomListDic.get_Item(num2).Add(rogueRoom);
			if (rogueRoom.nextNodeList == null)
			{
				continue;
			}
			foreach (uint nextNode in rogueRoom.nextNodeList)
			{
				if (!hashSet.Contains(nextNode))
				{
					val.Enqueue((nextNode, num2 + 1));
				}
			}
		}
		foreach (RogueRoom value2 in roomMapData.Values)
		{
			if (!hashSet.Contains(value2.roomGuid))
			{
				int key = ((level2RoomListDic.Count > 0) ? (level2RoomListDic.Keys.Max() + 1) : 0);
				if (!level2RoomListDic.ContainsKey(key))
				{
					level2RoomListDic.set_Item(key, new List<RogueRoom>());
				}
				level2RoomListDic.get_Item(key).Add(value2);
			}
		}
		foreach (KeyValuePair<int, List<RogueRoom>> item3 in level2RoomListDic)
		{
			foreach (RogueRoom item4 in item3.Value)
			{
				guid2LevelDic.set_Item(item4.roomGuid, item3.Key);
			}
		}
	}
}
