using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Trade : TableDesc
{
	[DBTypeDesc("INT")]
	public int openTrade;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({openTrade});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		openTrade = reader.GetInt32(0);
	}
}
