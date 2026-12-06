using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class GR_LevelHelp : TableDesc
{
	[DBTypeDesc("INT")]
	public int openSwitch;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({openSwitch});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		openSwitch = reader.GetInt32(0);
	}
}
