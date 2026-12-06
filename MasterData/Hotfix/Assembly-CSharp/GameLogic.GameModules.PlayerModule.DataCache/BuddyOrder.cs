using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class BuddyOrder : TableDesc
{
	[DBTypeDesc("INT")]
	public int budOrder;

	[DBTypeDesc("INT")]
	public int asc;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({budOrder}, {asc});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		budOrder = reader.GetInt32(0);
		asc = reader.GetInt32(1);
	}
}
