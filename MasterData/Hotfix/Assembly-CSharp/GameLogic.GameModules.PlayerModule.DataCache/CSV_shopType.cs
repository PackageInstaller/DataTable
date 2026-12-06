using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_shopType : TableDesc
{
	[DBTypeDesc("INT")]
	public int id;

	[DBTypeDesc("TEXT")]
	public string name;

	[DBTypeDesc("TEXT")]
	public string icon;

	[DBTypeDesc("INT")]
	public int shop_prior;

	[DBTypeDesc("INT")]
	public int shop_type;

	[DBTypeDesc("TEXT")]
	public string title_bg;

	[DBTypeDesc("TEXT")]
	public string title;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({id}, '{name}', '{icon}', {shop_prior}, {shop_type}, '{title_bg}', '{title}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		id = reader.GetInt32(0);
		name = reader.GetString(1);
		icon = reader.GetString(2);
		shop_prior = reader.GetInt32(3);
		shop_type = reader.GetInt32(4);
		title_bg = reader.GetString(5);
		title = reader.GetString(6);
	}
}
