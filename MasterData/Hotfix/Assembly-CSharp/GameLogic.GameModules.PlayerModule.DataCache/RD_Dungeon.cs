using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Dungeon : TableDesc
{
	[DBTypeDesc("INT")]
	public int dungeonId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({dungeonId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		dungeonId = reader.GetInt32(0);
	}
}
