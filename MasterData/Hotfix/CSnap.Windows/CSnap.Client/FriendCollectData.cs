namespace CSnap.Client;

public class FriendCollectData
{
	public uint uid;

	public int collectId;

	public int cardId;

	public int dataType;

	public long time;

	public FriendCollectData(uint UID, int actId, int type, long recordTime = 0L, int cardID = 0)
	{
		uid = UID;
		collectId = actId;
		dataType = type;
		time = recordTime;
		cardId = cardID;
	}
}
