using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_systemOpen : TableDesc
{
	[DBTypeDesc("INT")]
	public int id;

	[DBTypeDesc("INT")]
	public int system;

	[DBTypeDesc("TEXT")]
	public string desc;

	[DBTypeDesc("INT")]
	public int type;

	[DBTypeDesc("INT")]
	public int param;

	[DBTypeDesc("TEXT")]
	public string close_notify;

	[DBTypeDesc("TEXT")]
	public string close_brief;

	[DBTypeDesc("TEXT")]
	public string icon;

	[DBTypeDesc("TEXT")]
	public string title;

	[DBTypeDesc("TEXT")]
	public string desc2;

	[DBTypeDesc("TEXT")]
	public string goto_string;

	[DBTypeDesc("TEXT")]
	public string only_show_at_ui;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({id}, {system}, '{desc}', {type}, {param}, '{close_notify}', '{close_brief}', '{icon}', '{title}', '{desc2}', '{goto_string}', '{only_show_at_ui}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		id = reader.GetInt32(0);
		system = reader.GetInt32(1);
		desc = reader.GetString(2);
		type = reader.GetInt32(3);
		param = reader.GetInt32(4);
		close_notify = reader.GetString(5);
		close_brief = reader.GetString(6);
		icon = reader.GetString(7);
		title = reader.GetString(8);
		desc2 = reader.GetString(9);
		goto_string = reader.GetString(10);
		only_show_at_ui = reader.GetString(11);
	}
}
