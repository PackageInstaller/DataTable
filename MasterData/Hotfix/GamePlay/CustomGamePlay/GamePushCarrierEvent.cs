using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GamePushCarrierEvent : GameEvent
{
	public List<uint> InBoundaryList = new List<uint>();

	public uint TeamGroupId;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.PushCarrier;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
		GamePlayStaticUtils.ServerGetAllPlayerEntity(world, ref allPlayerEntity);
		int timeStamp = (int)(world.CommandFrameTime * 1000f);
		switch (TeamGroupId)
		{
		case 0u:
			foreach (uint key in gameStaticsDetailComp.PlayerPermanentStaticsDetail.Keys)
			{
				Entity entity3 = world.GetEntity(key);
				if (entity3 != null)
				{
					PlayerGameStatisticDataComponent component3 = entity3.GetComponent<PlayerGameStatisticDataComponent, Game>();
					EndTime(component3, timeStamp);
				}
			}
			break;
		case 999u:
			foreach (uint key2 in gameStaticsDetailComp.PlayerPermanentStaticsDetail.Keys)
			{
				Entity entity2 = world.GetEntity(key2);
				if (entity2 != null)
				{
					PlayerGameStatisticDataComponent component2 = entity2.GetComponent<PlayerGameStatisticDataComponent, Game>();
					if (InBoundaryList.Contains(entity2.ID))
					{
						StartTime(component2, timeStamp);
					}
					else
					{
						EndTime(component2, timeStamp);
					}
				}
			}
			break;
		case 1u:
		case 2u:
			foreach (uint key3 in gameStaticsDetailComp.PlayerPermanentStaticsDetail.Keys)
			{
				Entity entity = world.GetEntity(key3);
				if (entity != null)
				{
					PlayerGameStatisticDataComponent component = entity.GetComponent<PlayerGameStatisticDataComponent, Game>();
					if (InBoundaryList.Contains(entity.ID) && TeamUtils.GetTeamGroupId(world, entity) == TeamGroupId)
					{
						StartTime(component, timeStamp);
					}
					else
					{
						EndTime(component, timeStamp);
					}
				}
			}
			break;
		}
		CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
	}

	private void StartTime(PlayerGameStatisticDataComponent statisticComp, int timeStamp)
	{
		if (statisticComp.StatisList.get_Item(3) <= 0)
		{
			statisticComp.StatisList.set_Item(3, timeStamp);
		}
	}

	private void EndTime(PlayerGameStatisticDataComponent statisticComp, int timeStamp)
	{
		if (statisticComp.StatisList.get_Item(3) > 0)
		{
			int num = timeStamp - statisticComp.StatisList.get_Item(3);
			statisticComp.StatisList.get_Item(2) += num;
			statisticComp.StatisList.set_Item(3, 0);
		}
	}

	public override void Reset()
	{
		InBoundaryList.Clear();
		TeamGroupId = 0u;
	}
}
