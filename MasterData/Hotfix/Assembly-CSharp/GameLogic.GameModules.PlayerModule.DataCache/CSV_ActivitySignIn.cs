using System.Collections.Generic;
using System.Text;
using GameLogic.Helper;
using HttpProto;
using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_ActivitySignIn : TableDesc
{
	[DBTypeDesc("INT")]
	public int ID;

	[DBTypeDesc("INT")]
	public int activity_id;

	[DBTypeDesc("INT")]
	public int count;

	[DBTypeDesc("TEXT")]
	public string itemStr;

	private ProtoData_UseItem[] _arrItems;

	public ProtoData_UseItem[] ArrItems
	{
		get
		{
			if (_arrItems == null)
			{
				List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
				List<List<int>> list2 = GLMisc.ParseMultiIntFromStr_noCache(itemStr);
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
		itemStr = stringBuilder.ToString();
	}

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({ID}, {activity_id}, {count},'{itemStr}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		ID = reader.GetInt32(0);
		activity_id = reader.GetInt32(1);
		count = reader.GetInt32(2);
		itemStr = reader.GetString(3);
	}
}
