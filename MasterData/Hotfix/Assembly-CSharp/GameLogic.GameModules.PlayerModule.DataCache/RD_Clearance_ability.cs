using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_Clearance_ability : TableDesc
{
	[DBTypeDesc("INT")]
	public int clearanceId;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({clearanceId});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		clearanceId = reader.GetInt32(0);
	}
}
