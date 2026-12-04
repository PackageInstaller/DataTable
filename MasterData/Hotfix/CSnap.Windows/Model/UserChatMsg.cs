using ProtoObject;

namespace Model;

public struct UserChatMsg
{
	public short msgType;

	public int cfgId;

	public string content;

	public int itemId;

	public int navigateId;

	public long timeStamp;

	public UserBaseSimpleShow userData;
}
