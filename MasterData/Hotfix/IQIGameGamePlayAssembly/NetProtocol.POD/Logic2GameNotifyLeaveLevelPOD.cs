using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyLeaveLevelPOD : IPOD
{
	public static readonly Func<Logic2GameNotifyLeaveLevelPOD> FACTORY = () => new Logic2GameNotifyLeaveLevelPOD();

	public static Func<Logic2GameNotifyLeaveLevelPOD> DynamicFactory = FACTORY;

	public long levelId;

	public long pid;

	public string logicServerId;

	public Logic2GameNotifyLeaveLevelPOD()
	{
	}

	public Logic2GameNotifyLeaveLevelPOD(long levelId, long pid, string logicServerId)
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

	public Logic2GameNotifyLeaveLevelPOD Clone()
	{
		Logic2GameNotifyLeaveLevelPOD logic2GameNotifyLeaveLevelPOD = DynamicFactory();
		logic2GameNotifyLeaveLevelPOD.levelId = levelId;
		logic2GameNotifyLeaveLevelPOD.pid = pid;
		logic2GameNotifyLeaveLevelPOD.logicServerId = logicServerId;
		return logic2GameNotifyLeaveLevelPOD;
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
		stringBuilder.Append("Logic2GameNotifyLeaveLevelPOD [");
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
