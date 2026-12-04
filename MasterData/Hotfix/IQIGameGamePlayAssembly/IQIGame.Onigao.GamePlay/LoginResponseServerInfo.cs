using System;

namespace IQIGame.Onigao.GamePlay;

[Serializable]
public class LoginResponseServerInfo
{
	public string areaId;

	public string areaName;

	public string serverId;

	public string serverName;

	public string serverIp;

	public int port;

	public int isRmd;

	public int state;

	public int roleCount;

	public string downTimeInfo;
}
