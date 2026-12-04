using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameStoreRefreshEvent : GameEvent
{
	public uint playerId;

	public bool isFree;

	public int refreshCost;

	public int refreshTimes;

	public int beforeCurrencyNum;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.StoreRefresh;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		Entity entity = world.GetEntity(playerId);
		if (entity != null && gameStaticsDetailComp.TryGetPlayerPermanentStaticsDetail(playerId) != null)
		{
			if (GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
			{
				TrackingUtils.AddTrackingEvent_PVE1201ShopRefresh(world, gameStaticsDetailComp, entity, isFree, refreshCost, refreshTimes, beforeCurrencyNum);
			}
			else
			{
				TrackingUtils.AddTrakingEvent_ShopRefresh(world, gameStaticsDetailComp, entity, isFree, refreshCost, refreshTimes, beforeCurrencyNum);
			}
		}
	}

	public override void Reset()
	{
		playerId = 0u;
		isFree = false;
		refreshCost = 0;
		refreshTimes = 0;
	}
}
