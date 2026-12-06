using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_GachaDetail : TableDesc
{
	[DBTypeDesc("INT")]
	public int ID;

	[DBTypeDesc("INT")]
	public int detailId;

	[DBTypeDesc("INT")]
	public int entryOrder;

	[DBTypeDesc("INT")]
	public int type;

	[DBTypeDesc("TEXT")]
	public string title;

	[DBTypeDesc("TEXT")]
	public string content;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({ID}, {detailId}, {entryOrder}, {type}, '{title}', '{content}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		ID = reader.GetInt32(0);
		detailId = reader.GetInt32(1);
		entryOrder = reader.GetInt32(2);
		type = reader.GetInt32(3);
		title = reader.GetString(4);
		content = reader.GetString(5);
	}
}
