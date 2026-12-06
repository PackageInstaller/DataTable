using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class NOTICE_CACHE : TableDesc
{
	[DBTypeDesc("INT")]
	public int player_id;

	[DBTypeDesc("TEXT")]
	public string ip;

	[DBTypeDesc("INT")]
	public int server_id;

	[DBTypeDesc("INT8")]
	public long show_at;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({player_id}, '{ip}', {server_id}, {show_at});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		player_id = reader.GetInt32(0);
		ip = reader.GetString(1);
		server_id = reader.GetInt32(2);
		show_at = reader.GetInt64(3);
	}
}
