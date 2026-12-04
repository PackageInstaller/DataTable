using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyBattleLeavePOD : IPOD
{
	public static readonly Func<Logic2GameNotifyBattleLeavePOD> FACTORY = () => new Logic2GameNotifyBattleLeavePOD();

	public static Func<Logic2GameNotifyBattleLeavePOD> DynamicFactory = FACTORY;

	public long battleId;

	public long pid;

	public string logicServerId;

	public Logic2GameNotifyBattleLeavePOD()
	{
	}

	public Logic2GameNotifyBattleLeavePOD(long battleId, long pid, string logicServerId)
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

	public Logic2GameNotifyBattleLeavePOD Clone()
	{
		Logic2GameNotifyBattleLeavePOD logic2GameNotifyBattleLeavePOD = DynamicFactory();
		logic2GameNotifyBattleLeavePOD.battleId = battleId;
		logic2GameNotifyBattleLeavePOD.pid = pid;
		logic2GameNotifyBattleLeavePOD.logicServerId = logicServerId;
		return logic2GameNotifyBattleLeavePOD;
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
		stringBuilder.Append("Logic2GameNotifyBattleLeavePOD [");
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
