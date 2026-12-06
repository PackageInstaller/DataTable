using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class LUSI : TableDesc
{
	[DBTypeDesc("INT")]
	public int server_id;

	[DBTypeDesc("INT8")]
	public long update_at;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({server_id}, {update_at});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		server_id = reader.GetInt32(0);
		update_at = reader.GetInt64(1);
	}
}
