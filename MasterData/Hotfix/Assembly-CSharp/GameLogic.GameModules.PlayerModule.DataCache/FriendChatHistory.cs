using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

public class FriendChatHistory : TableDesc
{
	[DBTypeDesc("TEXT")]
	public string userCode;

	[DBTypeDesc("TEXT")]
	public string sendTime;

	[DBTypeDesc("TEXT")]
	public string msgContent;

	[DBTypeDesc("TEXT")]
	public string myUserCode;

	public string ToSql(string tableName)
	{
		return "INSERT INTO " + tableName + " VALUES ('" + userCode + "','" + sendTime + "','" + msgContent + "','" + myUserCode + "');";
	}

	public void FromReader(SqliteDataReader reader)
	{
		userCode = reader.GetString(0);
		sendTime = reader.GetString(1);
		msgContent = reader.GetString(2);
		myUserCode = reader.GetString(3);
	}
}
