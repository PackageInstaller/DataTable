using System;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginRequestSDKUserLoginData : LoginRequestBaseData
{
	public string channelUid;

	public string channelId;

	public string token;

	public override string methodName => "/client/user_login";
}
