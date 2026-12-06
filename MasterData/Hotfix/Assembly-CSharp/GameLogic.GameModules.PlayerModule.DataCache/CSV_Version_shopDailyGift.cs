using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_Version_shopDailyGift : TableDesc
{
	[DBTypeDesc("INT")]
	public int version;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({version});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		version = reader.GetInt32(0);
	}
}
