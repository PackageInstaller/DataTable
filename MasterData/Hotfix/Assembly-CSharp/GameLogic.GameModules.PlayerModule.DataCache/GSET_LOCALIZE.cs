using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class GSET_LOCALIZE : TableDesc
{
	[DBTypeDesc("INT")]
	public string voice_tag;

	[DBTypeDesc("INT")]
	public string language_tag;

	public string ToSql(string tableName)
	{
		return "INSERT INTO " + tableName + " VALUES ('" + voice_tag + "', '" + language_tag + "');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		voice_tag = reader.GetString(0);
		language_tag = reader.GetString(1);
	}
}
