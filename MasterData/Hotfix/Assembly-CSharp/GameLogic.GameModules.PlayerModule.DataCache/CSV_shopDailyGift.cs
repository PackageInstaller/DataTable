using System.Collections.Generic;
using System.Text;
using GameLogic.Helper;
using HttpProto;
using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_shopDailyGift : TableDesc
{
	[DBTypeDesc("INT")]
	public int id;

	[DBTypeDesc("INT")]
	public int days;

	[DBTypeDesc("TEXT")]
	public string itemsStr;

	[DBTypeDesc("INT")]
	public int mail_single_id;

	[DBTypeDesc("INT")]
	public int mail_multiple_id;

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
		return $"INSERT INTO {tableName} VALUES ({id}, {days}, '{itemsStr}', {mail_single_id}, {mail_multiple_id});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		id = reader.GetInt32(0);
		days = reader.GetInt32(1);
		itemsStr = reader.GetString(2);
		mail_single_id = reader.GetInt32(3);
		mail_multiple_id = reader.GetInt32(4);
	}
}
