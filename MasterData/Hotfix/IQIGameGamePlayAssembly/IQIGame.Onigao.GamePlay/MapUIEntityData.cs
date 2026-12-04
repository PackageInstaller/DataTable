using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MapUIEntityData : IReusableClass
{
	public uint MaxStore => 50u;

	public int entityId { get; internal set; }

	public int entityMcid { get; internal set; }

	public int mapUIEntityCid { get; internal set; }

	public Vector3 position { get; internal set; }

	public Quaternion rotation { get; internal set; }

	public bool isOfferingQuest
	{
		get
		{
			if (quests != null)
			{
				return quests.Count > 0;
			}
			return false;
		}
	}

	public bool isObstacleActive { get; internal set; }

	public bool isCheckPoint { get; internal set; }

	public bool isCheckPointActive { get; internal set; }

	public int trackQuestAreaSize { get; internal set; }

	public List<int> quests { get; internal set; } = new List<int>();

	public int mapRoomId { get; internal set; }

	public bool isMainQuestTarget { get; internal set; }

	public void OnReset()
	{
		entityId = 0;
		entityMcid = 0;
		mapUIEntityCid = 0;
		position = default;
		rotation = default;
		isObstacleActive = false;
		isCheckPoint = false;
		isCheckPointActive = false;
		quests.Clear();
		mapRoomId = 0;
		isMainQuestTarget = false;
		trackQuestAreaSize = 0;
	}

	public void Convert(TViewEntity entity, bool checkOfferingQuest)
	{
		entityId = entity.id;
		entityMcid = entity.mcid;
		mapUIEntityCid = entity.mapUIEntityCid;
		position = entity.unityPosOfData;
		rotation = entity.unityRotationOfData;
		isObstacleActive = entity.isObstacleActive;
		isCheckPoint = entity.isCheckPoint;
		isCheckPointActive = entity.isCheckPointActive;
		if ((entity.offeredQuests != null) & checkOfferingQuest)
		{
			foreach (int offeredQuest in entity.offeredQuests)
			{
				if (Singleton<QuestModule>.Instance.IsAcceptable(offeredQuest, entity))
				{
					quests.Add(offeredQuest);
				}
			}
			if (quests.Count > 0)
			{
				mapUIEntityCid = TableCenter.mapUiEntity.offerQuestCid;
			}
		}
		mapRoomId = entity.roomId;
	}

	public bool CompareIconDisplayData(MapUIEntityData other)
	{
		if (mapUIEntityCid == other.mapUIEntityCid && isCheckPointActive == other.isCheckPointActive && position == other.position)
		{
			return rotation == other.rotation;
		}
		return false;
	}
}
