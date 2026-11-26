using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_Order : HomeStoreModuleBase
{
	private HomeExchangeOrderBoardData _orderBoardData;

	public HomeExchangeOrderBoardData OrderBoardData => _orderBoardData;

	public override void OnInit()
	{
		_orderBoardData = new HomeExchangeOrderBoardData();
	}

	public override void OnClear()
	{
		_orderBoardData = null;
	}

	public bool ShouldSkipReqExchangeOrderBoard()
	{
		if (_orderBoardData != null)
		{
			return _orderBoardData.ShouldSkipReqOrderBoard();
		}
		return false;
	}

	public void OnSCExchangeOrderBoard(int errorCode, SCExchangeOrderBoard data)
	{
		if (errorCode == 0 && data?.@base != null)
		{
			if (_orderBoardData == null)
			{
				_orderBoardData = new HomeExchangeOrderBoardData();
			}
			_orderBoardData.Populate(data.@base);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeExchangeOrderBoardRefresh);
		}
	}

	public void OnSCHome_ExchangeInfo_6228(int errorCode, SCHomeExchangeInfo data)
	{
		if (data.orderBoard != null)
		{
			OnSCExchangeOrderBoard(errorCode, data.orderBoard);
		}
	}

	public void ReqExchangeOrderBoard(Action cb = null)
	{
		if (ShouldSkipReqExchangeOrderBoard())
		{
			cb?.Invoke();
			return;
		}
		CSExchangeOrderBoard data = ProtoFactory.Get<CSExchangeOrderBoard>();
		NetManager.SendMessage(CSProtoIDType.CSProtoCSExchangeOrderBoard, data, (int errorCode, object msgData) =>
		{
			if (errorCode == 0 && msgData is SCExchangeOrderBoard data2)
			{
				OnSCExchangeOrderBoard(errorCode, data2);
				cb?.Invoke();
			}
		});
	}

	public void ReqRefreshOneOrder(uint orderGuid, Action cb = null, Action errorCb = null)
	{
		CSRefrshOneOrder cSRefrshOneOrder = ProtoFactory.Get<CSRefrshOneOrder>();
		cSRefrshOneOrder.orderGuid = orderGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoCSRefrshOneOrder, cSRefrshOneOrder, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				errorCb?.Invoke();
			}
			else if (msgData is SCExchangeOrderBoard data)
			{
				OnSCExchangeOrderBoard(errorCode, data);
				cb?.Invoke();
			}
		});
	}

	public void ReqFinishOrder(uint orderGuid, Action cb = null, Action errorCb = null)
	{
		CSFinishOrder cSFinishOrder = ProtoFactory.Get<CSFinishOrder>();
		cSFinishOrder.orderGuid = orderGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoCSFinishOrder, cSFinishOrder, (int errorCode, object msgData) =>
		{
			if (errorCode != 0)
			{
				errorCb?.Invoke();
			}
			else
			{
				OrderBoardData.orderList.Find((HomeExchangeOrderData x) => x.guid == orderGuid);
				if (msgData is SCExchangeOrderBoard { rewards: var rewards } sCExchangeOrderBoard)
				{
					for (int num = 0; num < rewards.Count; num++)
					{
						foreach (Protocal.Cs.CommonItem reward in rewards.get_Item(num).rewards)
						{
							CellRewardParamOptions rewardParam = CellRewardParamOptions.GetRewardParam((int)reward.itemid, (int)reward.itemtype, (int)reward.itemnum);
							AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", rewardParam);
						}
					}
					OnSCExchangeOrderBoard(errorCode, sCExchangeOrderBoard);
					cb?.Invoke();
				}
			}
		});
	}
}
