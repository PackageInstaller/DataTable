using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyBattleStartPOD : IPOD
{
	public static readonly Func<Logic2GameNotifyBattleStartPOD> FACTORY = () => new Logic2GameNotifyBattleStartPOD();

	public static Func<Logic2GameNotifyBattleStartPOD> DynamicFactory = FACTORY;

	public long battleId;

	public long pid;

	public string logicServerId;

	public Logic2GameNotifyBattleStartPOD()
	{
	}

	public Logic2GameNotifyBattleStartPOD(long battleId, long pid, string logicServerId)
	{
		this.battleId = battleId;
		this.pid = pid;
		this.logicServerId = logicServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_long(pid);
		_out.Write_string(logicServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		battleId = _in.Read_long();
		if (_in.HasRemaining())
		{
			pid = _in.Read_long();
			if (_in.HasRemaining())
			{
				logicServerId = _in.Read_string();
			}
		}
	}

	public Logic2GameNotifyBattleStartPOD Clone()
	{
		Logic2GameNotifyBattleStartPOD logic2GameNotifyBattleStartPOD = DynamicFactory();
		logic2GameNotifyBattleStartPOD.battleId = battleId;
		logic2GameNotifyBattleStartPOD.pid = pid;
		logic2GameNotifyBattleStartPOD.logicServerId = logicServerId;
		return logic2GameNotifyBattleStartPOD;
	}

	public void Clear()
	{
		battleId = 0L;
		pid = 0L;
		logicServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameNotifyBattleStartPOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
