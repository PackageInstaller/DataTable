using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class LCL : TableDesc
{
	[DBTypeDesc("INT")]
	public int lineId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({lineId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		lineId = reader.GetInt32(0);
	}
}
