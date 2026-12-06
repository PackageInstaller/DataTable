using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_Activity : TableDesc
{
	[DBTypeDesc("INT")]
	public int ID;

	[DBTypeDesc("INT")]
	public int type;

	[DBTypeDesc("INT")]
	public int expiration;

	[DBTypeDesc("TEXT")]
	public string start_date;

	[DBTypeDesc("TEXT")]
	public string end_date;

	[DBTypeDesc("INT")]
	public int systemopen;

	[DBTypeDesc("TEXT")]
	public string open_condition;

	[DBTypeDesc("TEXT")]
	public string close_condition;

	[DBTypeDesc("INT")]
	public int sort;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({ID}, {type}, {expiration},'{start_date}', '{end_date}', {systemopen}, '{open_condition}', '{close_condition}', {sort});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		ID = reader.GetInt32(0);
		type = reader.GetInt32(1);
		expiration = reader.GetInt32(2);
		start_date = reader.GetString(3);
		end_date = reader.GetString(4);
		systemopen = reader.GetInt32(5);
		open_condition = reader.GetString(6);
		close_condition = reader.GetString(7);
		sort = reader.GetInt32(8);
	}
}
