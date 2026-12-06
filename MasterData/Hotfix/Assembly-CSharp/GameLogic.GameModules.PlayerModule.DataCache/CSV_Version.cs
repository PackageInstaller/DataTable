using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_Version : TableDesc
{
	[DBTypeDesc("INT")]
	public int portraitVersion;

	[DBTypeDesc("INT")]
	public int businessVersion;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({portraitVersion}, {businessVersion});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		portraitVersion = reader.GetInt32(0);
		businessVersion = reader.GetInt32(1);
	}
}
