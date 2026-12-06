using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class Pay_FirstReward : TableDesc
{
	[DBTypeDesc("INT")]
	public int isreward;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({isreward});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		isreward = reader.GetInt32(0);
	}
}
