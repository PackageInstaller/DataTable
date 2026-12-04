using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameStoreTransactionEvent : GameEvent
{
	public uint playerId;

	public bool isSell;

	public ePurchaseType purchaseType;

	public InGameGoodsType goodsType;

	public int goodsId;

	public int actuaId;

	public int num;

	public int frontCurrencyNum;

	public int afterCurrencyNum = -1;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.StoreTransaction;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		Entity entity = world.GetEntity(playerId);
		if (entity == null)
		{
			return;
		}
		int num = goodsId;
		if (goodsType == InGameGoodsType.NmlBD || goodsType == InGameGoodsType.SpBD)
		{
			num = actuaId;
		}
		if (!isSell)
		{
			if (GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
			{
				TrackingUtils.AddTrackingEvent_PVE1201ShopBuy(world, gameStaticsDetailComp, entity, num, goodsType, this.num, purchaseType, frontCurrencyNum, afterCurrencyNum);
			}
			else
			{
				TrackingUtils.AddTrakingEvent_ShopBuy(world, gameStaticsDetailComp, entity, num, goodsType, this.num, purchaseType, frontCurrencyNum, afterCurrencyNum);
			}
		}
		else if (GameModeUtils.IsMatchGameMode(world, EGameMode.GM_PVE_LITE))
		{
			TrackingUtils.AddTrackingEvent_PVE1201ShopSell(world, gameStaticsDetailComp, entity, num, (int)goodsType, this.num, frontCurrencyNum, afterCurrencyNum);
		}
		else
		{
			TrackingUtils.AddTrakingEvent_ShopSell(world, gameStaticsDetailComp, entity, num, (int)goodsType, this.num, frontCurrencyNum, afterCurrencyNum);
		}
	}

	public override void Reset()
	{
		playerId = 0u;
		isSell = false;
		purchaseType = ePurchaseType.Normal;
		goodsType = InGameGoodsType.None;
		goodsId = 0;
		actuaId = 0;
		num = 0;
		frontCurrencyNum = 0;
		afterCurrencyNum = -1;
	}
}
