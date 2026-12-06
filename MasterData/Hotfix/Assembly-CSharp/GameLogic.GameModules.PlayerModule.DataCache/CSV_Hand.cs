using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_Hand : TableDesc
{
	[DBTypeDesc("INT")]
	public int hand;

	public void FromReader(SqliteDataReader reader)
	{
		hand = reader.GetInt32(0);
	}

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({hand});";
	}
}
