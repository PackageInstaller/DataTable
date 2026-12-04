using System;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginRequestBuiltinUserLoginData : LoginRequestBaseData
{
	public string uName;

	public string pwd;

	public override string methodName => "/client/user_login";
}
