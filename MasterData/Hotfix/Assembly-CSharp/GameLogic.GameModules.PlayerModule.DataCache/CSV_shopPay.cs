using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_shopPay : TableDesc
{
	[DBTypeDesc("INT")]
	public int id;

	[DBTypeDesc("INT")]
	public int shop_id;

	[DBTypeDesc("INT")]
	public int type;

	[DBTypeDesc("TEXT")]
	public string product_key;

	[DBTypeDesc("TEXT")]
	public string product_name;

	[DBTypeDesc("TEXT")]
	public string icon;

	[DBTypeDesc("INT")]
	public int amount_cny;

	[DBTypeDesc("INT")]
	public int amount_usd;

	[DBTypeDesc("INT")]
	public int amount_mop;

	[DBTypeDesc("INT")]
	public int amount_hkd;

	[DBTypeDesc("INT")]
	public int amount_twd;

	[DBTypeDesc("INT")]
	public int item_id;

	[DBTypeDesc("INT")]
	public int item_num;

	[DBTypeDesc("INT")]
	public int double_num;

	[DBTypeDesc("INT")]
	public int more_num;

	public string ProductName => Localization.Get(product_name);

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({id}, {shop_id}, {type}, '{product_key}', '{product_name}', '{icon}', {amount_cny}, {item_id}, {item_num}, {double_num}, {more_num}, {amount_usd}, {amount_mop}, {amount_hkd}, {amount_twd} );";
	}

	public void FromReader(SqliteDataReader reader)
	{
		id = reader.GetInt32(0);
		shop_id = reader.GetInt32(1);
		type = reader.GetInt32(2);
		product_key = reader.GetString(3);
		product_name = reader.GetString(4);
		icon = reader.GetString(5);
		amount_cny = reader.GetInt32(6);
		item_id = reader.GetInt32(7);
		item_num = reader.GetInt32(8);
		double_num = reader.GetInt32(9);
		more_num = reader.GetInt32(10);
		amount_usd = reader.GetInt32(11);
		amount_mop = reader.GetInt32(12);
		amount_hkd = reader.GetInt32(13);
		amount_twd = reader.GetInt32(14);
	}
}
