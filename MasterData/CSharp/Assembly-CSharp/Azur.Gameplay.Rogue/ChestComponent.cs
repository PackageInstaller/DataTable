using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Rogue;

public class ChestComponent : BaseComponent
{
	private readonly List<RogueChestData> m_ChestData = new List<RogueChestData>();

	private readonly List<int> m_ChestCreatedId = new List<int>();

	private WorldMapComponent m_WorldMapComponent => m_Entity.GetComponent<WorldMapComponent>();

	protected override void OnCreate()
	{
		m_RogueMgr.RegisterEvent(ERogueEvent.ReqGetChestReward, OnReqGetChestReward);
		m_RogueMgr.ListenNetMsg(CSProtoIDType.CSProtoRogueBoxSync, OnSocket_CSProtoRogueBoxSync);
	}

	protected override void OnDispose()
	{
		m_RogueMgr.UnregisterEvent(ERogueEvent.ReqGetChestReward, OnReqGetChestReward);
		m_RogueMgr.CancelNetMsg(CSProtoIDType.CSProtoRogueBoxSync, OnSocket_CSProtoRogueBoxSync);
		m_ChestCreatedId?.Clear();
		foreach (RogueChestData chestDatum in m_ChestData)
		{
			chestDatum.OnReset();
			PoolManager.Instance.FastRecycle(chestDatum);
		}
		m_ChestData.Clear();
	}

	protected override void OnReadyForPlayLogic()
	{
		if (m_ChestData.Count != 0)
		{
			CreateChestObject();
		}
	}

	private void CreateChestObject()
	{
		if (!m_Data.alreadyLoadPlay || m_ChestData.Count == 0)
		{
			return;
		}
		List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(m_Data.sceneId, 200);
		if (allDataByTagId == null || allDataByTagId.Count < 1)
		{
			return;
		}
		allDataByTagId.Sort((TDWorldmap a, TDWorldmap b) => a.spawnerId.CompareTo(b.spawnerId));
		int boxLevel = (int)m_ChestData.get_Item(0).boxLevel;
		if (boxLevel <= allDataByTagId.Count)
		{
			TDWorldmap worldMap = allDataByTagId.get_Item(boxLevel - 1);
			if (!m_ChestCreatedId.Contains(worldMap.id) && m_WorldMapComponent.CreateWorldObject(worldMap))
			{
				m_Data.isNotReceiveChest = true;
				m_ChestCreatedId.Add(worldMap.id);
			}
		}
	}

	private void OnReqGetChestReward(ERogueEvent type, VarList args)
	{
		uint boxId = m_ChestData.get_Item(0).boxId;
		m_RogueMgr.netReq.ReqRogueBoxGet(boxId, (int errorCode, object data) =>
		{
			if (errorCode == 0 && m_Data != null)
			{
				m_Data.isNotReceiveChest = false;
			}
		});
		m_ChestCreatedId.Clear();
		m_ChestData.Clear();
	}

	private void OnSocket_CSProtoRogueBoxSync(int protoId, object netInfo)
	{
		if (!(netInfo is SCRogueLikeBoxSync { boxes: var boxes }))
		{
			return;
		}
		m_ChestData.Clear();
		foreach (RogueLikeBox item in boxes)
		{
			RogueChestData rogueChestData = PoolManager.Instance.FastGet<RogueChestData>();
			rogueChestData.Populate(item);
			m_ChestData.Add(rogueChestData);
		}
		CreateChestObject();
	}
}
