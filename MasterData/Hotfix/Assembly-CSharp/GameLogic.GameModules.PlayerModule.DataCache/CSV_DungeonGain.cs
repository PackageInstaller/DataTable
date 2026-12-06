using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class CSV_DungeonGain : TableDesc
{
	[DBTypeDesc("INT")]
	public int ID;

	[DBTypeDesc("INT")]
	public int levelId;

	[DBTypeDesc("INT")]
	public int strikeType;

	[DBTypeDesc("TEXT")]
	public string strikeId;

	[DBTypeDesc("INT")]
	public int gainType;

	[DBTypeDesc("INT")]
	public int priorty;

	[DBTypeDesc("INT")]
	public int rewardId;

	[DBTypeDesc("INT")]
	public int costDecrease;

	[DBTypeDesc("TEXT")]
	public string rewardShow;

	[DBTypeDesc("TEXT")]
	public string attrIncrease;

	[DBTypeDesc("TEXT")]
	public string startDate;

	[DBTypeDesc("TEXT")]
	public string endDate;

	[DBTypeDesc("TEXT")]
	public string startTime;

	[DBTypeDesc("TEXT")]
	public string endTime;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({ID}, {levelId}, {strikeType}, '{strikeId}', {gainType}, {priorty}, {rewardId}, {costDecrease}, '{rewardShow}', '{attrIncrease}', '{startDate}', '{endDate}', '{startTime}', '{endTime}');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		ID = reader.GetInt32(0);
		levelId = reader.GetInt32(1);
		strikeType = reader.GetInt32(2);
		strikeId = reader.GetString(3);
		gainType = reader.GetInt32(4);
		priorty = reader.GetInt32(5);
		rewardId = reader.GetInt32(6);
		costDecrease = reader.GetInt32(7);
		rewardShow = reader.GetString(8);
		attrIncrease = reader.GetString(9);
		startDate = reader.GetString(10);
		endDate = reader.GetString(11);
		startTime = reader.GetString(12);
		endTime = reader.GetString(13);
	}
}
