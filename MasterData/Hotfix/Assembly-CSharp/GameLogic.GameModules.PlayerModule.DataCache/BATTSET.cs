using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class BATTSET : TableDesc
{
	[DBTypeDesc("INT")]
	public int aided_battle;

	[DBTypeDesc("INT")]
	public int prompt_aided_battle;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({aided_battle}, {prompt_aided_battle});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		aided_battle = reader.GetInt32(0);
		prompt_aided_battle = reader.GetInt32(1);
	}
}
