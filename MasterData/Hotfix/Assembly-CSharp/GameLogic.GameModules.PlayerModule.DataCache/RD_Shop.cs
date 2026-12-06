using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Shop : TableDesc
{
	[DBTypeDesc("INT")]
	public int shopId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({shopId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		shopId = reader.GetInt32(0);
	}
}
