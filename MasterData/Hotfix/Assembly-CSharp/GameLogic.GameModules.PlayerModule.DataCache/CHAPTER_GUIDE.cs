using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CHAPTER_GUIDE : TableDesc
{
	[DBTypeDesc("INT")]
	public int player_id;

	[DBTypeDesc("TEXT")]
	public string chapter_list;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({player_id}, '{chapter_list}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		player_id = reader.GetInt32(0);
		chapter_list = reader.GetString(1);
	}
}
