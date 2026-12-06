using System.Collections.Generic;
using System.Text;
using GameLogic.Helper;
using HttpProto;
using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_shop : TableDesc
{
	[DBTypeDesc("INT")]
	public int id;

	[DBTypeDesc("INT")]
	public int shop_id;

	[DBTypeDesc("TEXT")]
	public string itemsStr;

	[DBTypeDesc("TEXT")]
	public string name;

	[DBTypeDesc("INT")]
	public int pay_item_id;

	[DBTypeDesc("INT")]
	public int pay_value;

	[DBTypeDesc("INT")]
	public int sale_value;

	[DBTypeDesc("TEXT")]
	public string discount_info;

	[DBTypeDesc("INT")]
	public int show_order;

	[DBTypeDesc("INT")]
	public int terms_type;

	[DBTypeDesc("INT")]
	public int terms_value;

	[DBTypeDesc("INT")]
	public int terms_count;

	[DBTypeDesc("INT")]
	public int limitInt;

	[DBTypeDesc("INT8")]
	public long sell_start_at;

	[DBTypeDesc("INT8")]
	public long sell_end_at;

	[DBTypeDesc("INT8")]
	public long sale_start_at;

	[DBTypeDesc("INT8")]
	public long sale_end_at;

	[DBTypeDesc("INT")]
	public int gift_type;

	[DBTypeDesc("INT")]
	public int benefit;

	[DBTypeDesc("INT")]
	public int characterId;

	[DBTypeDesc("INT")]
	public int is_pay;

	[DBTypeDesc("INT")]
	public int link_id;

	[DBTypeDesc("INT")]
	public int type;

	private ProtoData_UseItem[] _arrItems;

	public ProtoData_UseItem[] ArrItems
	{
		get
		{
			if (_arrItems == null)
			{
				List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
				List<List<int>> list2 = GLMisc.ParseMultiIntFromStr_noCache(itemsStr);
				for (int i = 0; i < list2.Count; i++)
				{
					List<int> list3 = list2.get_Item(i);
					if (list3.Count >= 2)
					{
						ProtoData_UseItem protoData_UseItem = new ProtoData_UseItem();
						protoData_UseItem.cItemId = list3.get_Item(0);
						protoData_UseItem.itemNum = list3.get_Item(1);
						list.Add(protoData_UseItem);
					}
				}
				_arrItems = list.ToArray();
			}
			return _arrItems;
		}
	}

	public void SaveItemsToString(ProtoData_UseItem[] items)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (items != null)
		{
			for (int i = 0; i < items.Length; i++)
			{
				ProtoData_UseItem protoData_UseItem = items[i];
				if (protoData_UseItem != null)
				{
					if (i > 0)
					{
						stringBuilder.Append('|');
					}
					stringBuilder.Append(protoData_UseItem.cItemId);
					stringBuilder.Append(';');
					stringBuilder.Append(protoData_UseItem.itemNum);
				}
			}
		}
		itemsStr = stringBuilder.ToString();
	}

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({id}, {shop_id}, '{itemsStr}', '{name}', {pay_item_id}, {pay_value}, {sale_value}, '{discount_info}', {show_order}, {terms_type}, {terms_value}, {terms_count}, {limitInt}, {sell_start_at}, {sell_end_at}, {sale_start_at}, {sale_end_at}, {gift_type}, {benefit}, {characterId}, {is_pay}, {link_id}, {type});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		id = reader.GetInt32(0);
		shop_id = reader.GetInt32(1);
		itemsStr = reader.GetString(2);
		name = reader.GetString(3);
		pay_item_id = reader.GetInt32(4);
		pay_value = reader.GetInt32(5);
		sale_value = reader.GetInt32(6);
		discount_info = reader.GetString(7);
		show_order = reader.GetInt32(8);
		terms_type = reader.GetInt32(9);
		terms_value = reader.GetInt32(10);
		terms_count = reader.GetInt32(11);
		limitInt = reader.GetInt32(12);
		sell_start_at = reader.GetInt64(13);
		sell_end_at = reader.GetInt64(14);
		sale_start_at = reader.GetInt64(15);
		sale_end_at = reader.GetInt64(16);
		gift_type = reader.GetInt32(17);
		benefit = reader.GetInt32(18);
		characterId = reader.GetInt32(19);
		is_pay = reader.GetInt32(20);
		link_id = reader.GetInt32(21);
		type = reader.GetInt32(22);
	}
}
