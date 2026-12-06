using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class LUGN : TableDesc
{
	[DBTypeDesc("INT8")]
	public long notice_updated_at;

	[DBTypeDesc("INT8")]
	public long agreement_updated_at;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({notice_updated_at}, {agreement_updated_at});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		notice_updated_at = reader.GetInt64(0);
		agreement_updated_at = reader.GetInt64(1);
	}
}
