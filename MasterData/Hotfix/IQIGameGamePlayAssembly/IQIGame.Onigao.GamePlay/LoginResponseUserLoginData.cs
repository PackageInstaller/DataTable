using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginResponseUserLoginData
{
	public string token;

	public string uid;

	public bool checkOtherAccountResult;

	public string lastLoginServerId;

	public bool activation;

	public string accountServerId;

	public List<LoginResponseServerInfo> districts;
}
