using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class PLCL : TableDesc
{
	[DBTypeDesc("INT")]
	public int levelId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({levelId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		levelId = reader.GetInt32(0);
	}
}
