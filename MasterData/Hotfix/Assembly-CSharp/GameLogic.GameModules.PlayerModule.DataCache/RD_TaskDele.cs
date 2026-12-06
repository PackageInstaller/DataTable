using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_TaskDele : TableDesc
{
	[DBTypeDesc("INT")]
	public int openDele;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({openDele});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		openDele = reader.GetInt32(0);
	}
}
