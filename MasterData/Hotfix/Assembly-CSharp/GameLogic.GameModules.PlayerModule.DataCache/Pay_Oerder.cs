using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class Pay_Oerder : TableDesc
{
	[DBTypeDesc("TEXT")]
	public string oderid;

	[DBTypeDesc("INT")]
	public int itemid;

	[DBTypeDesc("INT")]
	public int itemtype;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ('{oderid}',{itemid},{itemtype});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		oderid = reader.GetString(0);
		itemid = reader.GetInt32(1);
		itemtype = reader.GetInt32(2);
	}
}
