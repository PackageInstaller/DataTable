using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class MRCML : TableDesc
{
	[DBTypeDesc("INT")]
	public int srcUserId;

	[DBTypeDesc("TEXT")]
	public string srcUserName;

	[DBTypeDesc("INT")]
	public int destUserId;

	[DBTypeDesc("TEXT")]
	public string content;

	[DBTypeDesc("INT8")]
	public long time;

	[DBTypeDesc("INT")]
	public int headIcon;

	[DBTypeDesc("INT")]
	public int headFrame;

	[DBTypeDesc("INT")]
	public int srvType;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({srcUserId}, '{srcUserName}', {destUserId}, '{content}', {time}, {headIcon}, {headFrame}, {srvType});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		srcUserId = reader.GetInt32(0);
		srcUserName = reader.GetString(1);
		destUserId = reader.GetInt32(2);
		content = reader.GetString(3);
		time = reader.GetInt64(4);
		headIcon = reader.GetInt32(5);
		headFrame = reader.GetInt32(6);
		srvType = reader.GetInt32(7);
	}
}
