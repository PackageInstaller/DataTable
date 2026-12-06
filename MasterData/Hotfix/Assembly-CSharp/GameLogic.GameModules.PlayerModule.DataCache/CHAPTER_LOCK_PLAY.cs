using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CHAPTER_LOCK_PLAY : TableDesc
{
	[DBTypeDesc("INT")]
	public int player_id;

	[DBTypeDesc("TEXT")]
	public string play_list;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({player_id}, '{play_list}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		player_id = reader.GetInt32(0);
		play_list = reader.GetString(1);
	}
}
