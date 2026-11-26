using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using LitJson;

namespace Lens.Gameplay.Login;

public class LoginData
{
	public string account;

	public List<ServerPortData> backs;

	public LoginData(string account, string ip, int port, string backData)
	{
		this.account = account;
		if (!string.IsNullOrEmpty(backData))
		{
			try
			{
				backs = JsonMapper.ToObject<List<ServerPortData>>(backData);
			}
			catch (Exception ex)
			{
				MJLog.LogError("JSON解析失败: {0}", ex.Message);
			}
		}
		if (backs == null)
		{
			backs = new List<ServerPortData>();
		}
		backs.Insert(0, new ServerPortData
		{
			port = port,
			addr = ip
		});
	}
}
