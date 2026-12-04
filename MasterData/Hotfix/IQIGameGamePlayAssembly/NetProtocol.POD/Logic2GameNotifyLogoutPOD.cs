using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyLogoutPOD : IPOD
{
	public static readonly Func<Logic2GameNotifyLogoutPOD> FACTORY = () => new Logic2GameNotifyLogoutPOD();

	public static Func<Logic2GameNotifyLogoutPOD> DynamicFactory = FACTORY;

	public string token;

	public long pid;

	public string logicServerId;

	public Logic2GameNotifyLogoutPOD()
	{
	}

	public Logic2GameNotifyLogoutPOD(string token, long pid, string logicServerId)
	{
		this.token = token;
		this.pid = pid;
		this.logicServerId = logicServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(token);
		_out.Write_long(pid);
		_out.Write_string(logicServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		token = _in.Read_string();
		if (_in.HasRemaining())
		{
			pid = _in.Read_long();
			if (_in.HasRemaining())
			{
				logicServerId = _in.Read_string();
			}
		}
	}

	public Logic2GameNotifyLogoutPOD Clone()
	{
		Logic2GameNotifyLogoutPOD logic2GameNotifyLogoutPOD = DynamicFactory();
		logic2GameNotifyLogoutPOD.token = token;
		logic2GameNotifyLogoutPOD.pid = pid;
		logic2GameNotifyLogoutPOD.logicServerId = logicServerId;
		return logic2GameNotifyLogoutPOD;
	}

	public void Clear()
	{
		token = null;
		pid = 0L;
		logicServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameNotifyLogoutPOD [");
		stringBuilder.Append("token=");
		stringBuilder.Append(token);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
