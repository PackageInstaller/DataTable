using UnityEngine;

namespace IQIGame.USDK;

public class UserInfo
{
	public string channelUid;

	public string channelId;

	public string token;

	public string username;

	public bool firstLogin;

	public override string ToString()
	{
		return JsonUtility.ToJson(this);
	}
}
