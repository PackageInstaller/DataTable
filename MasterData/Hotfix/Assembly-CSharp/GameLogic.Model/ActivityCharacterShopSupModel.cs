using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic.Model;

public class ActivityCharacterShopSupModel : IDataModel
{
	private List<CSV_shop> _listShopData = new List<CSV_shop>();

	private Dictionary<int, ProtoData_history> _dictShopHistory = new Dictionary<int, ProtoData_history>();

	public CSV_shopType CsvShopType { get; private set; }

	public CommonActivityData ActivityData { get; private set; }

	public List<CSV_shop> ShopDataList => _listShopData;

	public Dictionary<int, ProtoData_history> DictShopHistory => _dictShopHistory;

	public void InitShopHistoryData(ProtoData_history[] history)
	{
		foreach (ProtoData_history protoData_history in history)
		{
			if (_dictShopHistory.ContainsKey(protoData_history.id))
			{
				_dictShopHistory.set_Item(protoData_history.id, protoData_history);
			}
			else
			{
				_dictShopHistory.Add(protoData_history.id, protoData_history);
			}
		}
	}

	public void SetActivityId(int activityId)
	{
		_listShopData.Clear();
		List<CSV_shop> all_shop = ClientCsvCacheSystem.GetAll_shop();
		(CSV_shopType, CommonActivityData) activityShopType = Singleton<ActivityCharacterManager>.Get().GetActivityShopType(activityId);
		(CsvShopType, ActivityData) = activityShopType;
		if (all_shop != null && CsvShopType != null)
		{
			for (int i = 0; i < all_shop.Count; i++)
			{
				if (all_shop.get_Item(i).shop_id == CsvShopType.id)
				{
					_listShopData.Add(all_shop.get_Item(i));
				}
			}
		}
		_listShopData.Sort((CSV_shop x, CSV_shop y) => x.show_order - y.show_order);
	}

	public ProtoData_history GetShopHistory(int shopId)
	{
		_dictShopHistory.TryGetValue(shopId, out var value);
		return value;
	}

	public void RefreshHistoryLimitBuyNum(int shopId, int count)
	{
		if (_dictShopHistory.TryGetValue(shopId, out var value))
		{
			value.num = count;
			return;
		}
		_dictShopHistory.Add(shopId, new ProtoData_history
		{
			id = shopId,
			num = count
		});
	}

	public void Reset()
	{
		CsvShopType = null;
		ActivityData = null;
		_listShopData.Clear();
	}

	public void Dispose()
	{
		CsvShopType = null;
		ActivityData = null;
		_listShopData.Clear();
		_listShopData = null;
	}
}
