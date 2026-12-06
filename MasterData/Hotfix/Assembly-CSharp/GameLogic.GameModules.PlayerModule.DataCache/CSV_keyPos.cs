using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_keyPos : TableDesc
{
	[DBTypeDesc("INT")]
	public int model;

	[DBTypeDesc("TEXT")]
	public string config;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({model}, '{config}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		model = reader.GetInt32(0);
		config = reader.GetString(1);
	}
}
