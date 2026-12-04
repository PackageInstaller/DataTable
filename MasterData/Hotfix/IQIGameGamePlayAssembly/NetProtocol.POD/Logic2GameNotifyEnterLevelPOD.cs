using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyEnterLevelPOD : IPOD
{
	public static readonly Func<Logic2GameNotifyEnterLevelPOD> FACTORY = () => new Logic2GameNotifyEnterLevelPOD();

	public static Func<Logic2GameNotifyEnterLevelPOD> DynamicFactory = FACTORY;

	public long levelId;

	public long pid;

	public string logicServerId;

	public Logic2GameNotifyEnterLevelPOD()
	{
	}

	public Logic2GameNotifyEnterLevelPOD(long levelId, long pid, string logicServerId)
	{
		this.levelId = levelId;
		this.pid = pid;
		this.logicServerId = logicServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(levelId);
		_out.Write_long(pid);
		_out.Write_string(logicServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		levelId = _in.Read_long();
		if (_in.HasRemaining())
		{
			pid = _in.Read_long();
			if (_in.HasRemaining())
			{
				logicServerId = _in.Read_string();
			}
		}
	}

	public Logic2GameNotifyEnterLevelPOD Clone()
	{
		Logic2GameNotifyEnterLevelPOD logic2GameNotifyEnterLevelPOD = DynamicFactory();
		logic2GameNotifyEnterLevelPOD.levelId = levelId;
		logic2GameNotifyEnterLevelPOD.pid = pid;
		logic2GameNotifyEnterLevelPOD.logicServerId = logicServerId;
		return logic2GameNotifyEnterLevelPOD;
	}

	public void Clear()
	{
		levelId = 0L;
		pid = 0L;
		logicServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameNotifyEnterLevelPOD [");
		stringBuilder.Append("levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
