using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Activity : TableDesc
{
	[DBTypeDesc("INT")]
	public int activityId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({activityId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		activityId = reader.GetInt32(0);
	}
}
