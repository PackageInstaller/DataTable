using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class FIRSTOPEN : TableDesc
{
	[DBTypeDesc("INT")]
	public int aided_open;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({aided_open});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		aided_open = reader.GetInt32(0);
	}
}
