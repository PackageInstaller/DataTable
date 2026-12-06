using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic.Model;

public class ShopModel : IDataModel
{
	private Dictionary<int, ProtoData_history> _shopHistory = new Dictionary<int, ProtoData_history>();

	private ProtoData_Pay__produceListData[] _payShopDatas;

	private ProtoData_payInfo _payInfo;

	private List<int> _shopTypeIds = new List<int>();

	private List<int> _mallTypeIds = new List<int>();

	private List<CSV_shopType> _csvShopTypes = new List<CSV_shopType>();

	private List<int> _listFirstRechargeRewardGot = new List<int>();

	public ProtoData_Pay__produceListData[] PayShopDatas => _payShopDatas;

	public ProtoData_payInfo PayInfo => _payInfo;

	public List<int> ShopTypeIds => _shopTypeIds;

	public List<int> MallTypeIds => _mallTypeIds;

	public List<CSV_shopType> CsvShopTypes => _csvShopTypes;

	public List<int> FirstRechargeRewardGotList => _listFirstRechargeRewardGot;

	public int FirstRechargeRewardMaxDay { get; set; }

	public void InitShopHistoryData(ProtoData_history[] history)
	{
		foreach (ProtoData_history protoData_history in history)
		{
			if (_shopHistory.ContainsKey(protoData_history.id))
			{
				_shopHistory.set_Item(protoData_history.id, protoData_history);
			}
			else
			{
				_shopHistory.Add(protoData_history.id, protoData_history);
			}
		}
	}

	public ProtoData_history GetShopHistory(int shopId)
	{
		ProtoData_history value = null;
		_shopHistory.TryGetValue(shopId, out value);
		return value;
	}

	public void RefreshHistoryLimitBuyNum(int shopId, int nowCount)
	{
		ProtoData_history value = null;
		if (_shopHistory.TryGetValue(shopId, out value))
		{
			value.num = nowCount;
			return;
		}
		_shopHistory.Add(shopId, new ProtoData_history
		{
			id = shopId,
			num = nowCount
		});
	}

	public void GetPayShopItem(Action action = null)
	{
		string url = Proto_Pay__produce.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Pay__produce proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					_payShopDatas = proto.DATA.productList;
				}
				action?.Invoke();
			}
		});
	}

	public void proto_Shop_DailyGift(int id, Action action)
	{
		string url = Proto_Shop_DailyGift.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_DailyGift proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				action?.Invoke();
			}
		}, id);
	}

	public void UpdatePayInfo(ProtoData_payInfo payInfo)
	{
		_payInfo = payInfo;
	}

	public void UpdateFirstPayInfo(int id)
	{
		if (_payInfo != null)
		{
			List<int> list = new List<int>(_payInfo.firstPayInfo);
			if (!list.Contains(id))
			{
				list.Add(id);
			}
			_payInfo.firstPayInfo = list.ToArray();
		}
	}

	public void UpdateTotalRecharge(int total)
	{
		if (_payInfo != null)
		{
			_payInfo.payTotal = total;
		}
	}

	public void UpdateTotalRechargeCNY(int total)
	{
		if (_payInfo != null)
		{
			_payInfo.amount_cny = total;
		}
	}

	public void UpdateTotalRechargeHistory(int id)
	{
		if (_payInfo != null)
		{
			List<int> list = new List<int>(_payInfo.payRewards);
			if (!list.Contains(id))
			{
				list.Add(id);
			}
			_payInfo.payRewards = list.ToArray();
		}
	}

	public void InitShopTypeList()
	{
		_csvShopTypes = ClientCsvCacheSystem.GetAll_shopType();
		_shopTypeIds.Clear();
		_mallTypeIds.Clear();
		for (int i = 0; i < _csvShopTypes.Count; i++)
		{
			switch (_csvShopTypes.get_Item(i).shop_type)
			{
			case 1:
			case 2:
				_shopTypeIds.Add(_csvShopTypes.get_Item(i).id);
				break;
			case 3:
			case 4:
				_mallTypeIds.Add(_csvShopTypes.get_Item(i).id);
				break;
			}
		}
	}

	public void Dispose()
	{
		_listFirstRechargeRewardGot.Clear();
		_listFirstRechargeRewardGot = null;
	}

	public void Reset()
	{
		_listFirstRechargeRewardGot.Clear();
	}
}
