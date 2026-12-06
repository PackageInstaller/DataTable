using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class RD_GuildTask : TableDesc
{
	[DBTypeDesc("TEXT")]
	public string lastTaskIds;

	public string ToSql(string tableName)
	{
		return "INSERT INTO " + tableName + " VALUES ('" + lastTaskIds + "');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		lastTaskIds = reader.GetString(0);
	}
}
