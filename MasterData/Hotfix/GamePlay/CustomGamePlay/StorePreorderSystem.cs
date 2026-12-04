using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.client;

namespace CustomGamePlay;

public class StorePreorderSystem : SystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	private IAllOfMatcher _matcher;

	private GameStoreMode _storeConfig;

	private GlobalStoreComponent _globalStoreComponent;

	public void EnterState()
	{
		_globalStoreComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		GetWorld().GetService<IMessageSystem>("MessageService").AddListenerCB<FEnterBackPackInfo>(9006u, OnBackpackInfoChange);
	}

	public void LeaveState()
	{
		GetWorld().GetService<IMessageSystem>("MessageService").RemoveListenerCB<FEnterBackPackInfo>(9006u, OnBackpackInfoChange);
	}

	private void OnBackpackInfoChange(FEnterBackPackInfo backPackInfo)
	{
		if (_globalStoreComponent == null || !_globalStoreComponent.PreorderPlayerMap.TryGetValue(backPackInfo.targetEntityId, out var value) || value == 0 || backPackInfo.itemID != _globalStoreComponent.CurrencyID || backPackInfo.newNum <= value)
		{
			return;
		}
		Entity entity = GetWorld().GetEntity(backPackInfo.targetEntityId);
		if (entity == null)
		{
			return;
		}
		GlobalStoreComponent singletonComponent = GetWorld().GetSingletonComponent<GlobalStoreComponent>();
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
		if (component == null)
		{
			return;
		}
		InGameGoodsType goodsType = component.preorderInfo.goodsType;
		int goodsIdx = component.preorderInfo.goodsIdx;
		int num = 0;
		int actuaId = 0;
		switch (goodsType)
		{
		case InGameGoodsType.SpBD:
		{
			GoodsInfo goodsInfo2 = component.roleBDGoodsList.get_Item(goodsIdx);
			num = goodsInfo2.goodsId;
			actuaId = goodsInfo2.actuaId;
			break;
		}
		case InGameGoodsType.NmlBD:
		{
			GoodsInfo goodsInfo = component.normalBDGoodsList.get_Item(goodsIdx);
			num = goodsInfo.goodsId;
			actuaId = goodsInfo.actuaId;
			break;
		}
		}
		if (StoreUtils.PurchaseGoods(GetWorld(), backPackInfo.targetEntityId, component.preorderInfo.goodsIdx, num, actuaId, component.preorderInfo.tarSlotIdx, component.preorderInfo.buyType))
		{
			switch (singletonComponent.AutoRefreshType)
			{
			case eStoreScope.Def:
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component, goodsType, goodsIdx);
				break;
			default:
				StoreUtils.NotifyStoreChangeClient(GetWorld(), entity, component);
				break;
			}
			GameStore gameStore = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(num);
			StoreUtils.ChangeStoreExpToEntity(GetWorld(), entity, component, gameStore.Exp);
		}
	}
}
