using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class PLCP : TableDesc
{
	[DBTypeDesc("INT")]
	public int world_id;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({world_id});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		world_id = reader.GetInt32(0);
	}
}
