using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Business : TableDesc
{
	[DBTypeDesc("INT")]
	public int businessId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({businessId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		businessId = reader.GetInt32(0);
	}
}
