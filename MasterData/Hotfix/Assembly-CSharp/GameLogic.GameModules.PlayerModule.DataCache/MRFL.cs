using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class MRFL : TableDesc
{
	[DBTypeDesc("INT")]
	public int order_id;

	[DBTypeDesc("INT")]
	public int user_id;

	[DBTypeDesc("TEXT")]
	public string name;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({order_id}, {user_id}, '{name}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		order_id = reader.GetInt32(0);
		user_id = reader.GetInt32(1);
		name = reader.GetString(2);
	}
}
