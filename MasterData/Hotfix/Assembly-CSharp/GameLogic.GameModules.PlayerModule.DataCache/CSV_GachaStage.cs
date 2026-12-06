using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_GachaStage : TableDesc
{
	[DBTypeDesc("INT")]
	public int ID;

	[DBTypeDesc("TEXT")]
	public string name;

	[DBTypeDesc("TEXT")]
	public string desc;

	[DBTypeDesc("INT")]
	public int groupId;

	[DBTypeDesc("INT")]
	public int stageId;

	[DBTypeDesc("INT")]
	public int poolId;

	[DBTypeDesc("INT")]
	public int count;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({ID}, '{name}', '{desc}', {groupId}, {stageId}, {poolId}, {count});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		ID = reader.GetInt32(0);
		name = reader.GetString(1);
		desc = reader.GetString(2);
		groupId = reader.GetInt32(3);
		stageId = reader.GetInt32(4);
		poolId = reader.GetInt32(5);
		count = reader.GetInt32(6);
	}
}
