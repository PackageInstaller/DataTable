using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_ChangeAvatar : TableDesc
{
	[DBTypeDesc("INT")]
	public int openShow;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({openShow});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		openShow = reader.GetInt32(0);
	}
}
