#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameRespawnEvent : GameEvent
{
	public int CurrencyId;

	public bool AutoRespawn = true;

	public int BeforeRespawnCurrency;

	public int AfterRespawnCurrency;

	public uint EntityId { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Respawn;
	}

	public override void Reset()
	{
		EntityId = 0u;
		AutoRespawn = true;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		gameStaticsDetailComp.TryGetAliveHurtCountInfo(EntityId).lifeCount++;
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(EntityId);
		gameStaticsDetailComp.PlayerStatisDetails[roleStatisDetail.PlayerEntityId].OnReset();
		AnalyticCasualtyAvatarStatistics(world, gameStaticsDetailComp, roleStatisDetail);
		Entity entity = world.GetEntity(roleStatisDetail.PlayerEntityId);
		if (GameModeUtils.IsPVEMode(world))
		{
			if (GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
			{
				TrackingUtils.AddTrackingEvent_PVE1201Resurrect(world, gameStaticsDetailComp, entity, AutoRespawn, BeforeRespawnCurrency);
				if (!AutoRespawn)
				{
					TrackingUtils.AddTrackingEvent_PVE1201ShopBuy(world, gameStaticsDetailComp, entity, 0, InGameGoodsType.Respawn, 0, ePurchaseType.Normal, BeforeRespawnCurrency);
				}
			}
			else
			{
				TrackingUtils.TryMarkBHPvEPlayerResu(world, entity, CurrencyId, BeforeRespawnCurrency, AfterRespawnCurrency);
			}
		}
		else
		{
			TrackingUtils.AddTrakingEvent_Resurrect(world, gameStaticsDetailComp, entity, AutoRespawn, BeforeRespawnCurrency);
			if (!AutoRespawn)
			{
				TrackingUtils.AddTrakingEvent_ShopBuy(world, gameStaticsDetailComp, entity, 0, InGameGoodsType.Respawn, 0, ePurchaseType.Normal, BeforeRespawnCurrency);
			}
		}
		PawnUtil.FreshKillStreakInfo(world, roleStatisDetail.PlayerEntityId, 0u, world.CommandFrame);
	}

	private void AnalyticCasualtyAvatarStatistics(World world, GameStaticsDetailComponent gameStaticsDetailComp, RoleStatisDetail casualtyStatis)
	{
		AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(EntityId);
		aliveHurtCountInfo.SaveToRoleStatisDetail(world, casualtyStatis, isGameEnd: false);
		aliveHurtCountInfo.OnReset();
		Log.Publish($"[GameStatis]  AnalyticCasualtyAvatarStatistics EntityID:{EntityId} Assist：{casualtyStatis.StatisList[3]}");
	}
}
