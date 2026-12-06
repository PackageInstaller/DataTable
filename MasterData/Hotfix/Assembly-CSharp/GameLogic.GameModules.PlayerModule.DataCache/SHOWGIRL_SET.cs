using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class SHOWGIRL_SET : TableDesc
{
	[DBTypeDesc("INT")]
	public int player_id;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({player_id});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		player_id = reader.GetInt32(0);
	}
}
