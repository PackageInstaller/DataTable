using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class LastLoginDays : TableDesc
{
	[DBTypeDesc("INT")]
	public int days;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({days});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		days = reader.GetInt32(0);
	}
}
