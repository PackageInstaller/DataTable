using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeItemModelTable : TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>
{
	private Dictionary<int, Dictionary<int, TDHomeItemModel>> _configMap = new Dictionary<int, Dictionary<int, TDHomeItemModel>>();

	protected override string tableName => "home_item_model";

	protected override string fingerprint => "d1890b43a848fa7ecc7b1e8817d06ac1";

	public static TDHomeItemModel GetConfigByItem(int itemId, int itemType)
	{
		TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance()._configMap.ContainsKey(itemType) && TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance()._configMap.get_Item(itemType).ContainsKey(itemId))
		{
			return TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance()._configMap.get_Item(itemType).get_Item(itemId);
		}
		return default;
	}

	protected override void ClearExtend()
	{
		_configMap.Clear();
	}

	protected override void CompleteRowAdd(TDHomeItemModel tdData)
	{
		if (!_configMap.ContainsKey(tdData.itemType))
		{
			_configMap.Add(tdData.itemType, new Dictionary<int, TDHomeItemModel>());
		}
		if (!_configMap.get_Item(tdData.itemType).ContainsKey(tdData.itemId))
		{
			_configMap.get_Item(tdData.itemType).Add(tdData.itemId, tdData);
		}
	}

	protected override TDHomeItemModel OnGenData(TDHomeItemModel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "itemType", 1 },
			{ "itemId", 2 },
			{ "dropPath", 3 }
		};
	}
}
