using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Logic2GameNotifyBattleEndPOD : IPOD
{
	public static readonly Func<Logic2GameNotifyBattleEndPOD> FACTORY = () => new Logic2GameNotifyBattleEndPOD();

	public static Func<Logic2GameNotifyBattleEndPOD> DynamicFactory = FACTORY;

	public long battleId;

	public long pid;

	public BattleEndPOD resultData;

	public BattleStatisticsPOD statisticsPOD;

	public string logicServerId;

	public Logic2GameNotifyBattleEndPOD()
	{
	}

	public Logic2GameNotifyBattleEndPOD(long battleId, long pid, BattleEndPOD resultData, BattleStatisticsPOD statisticsPOD, string logicServerId)
	{
		this.battleId = battleId;
		this.pid = pid;
		this.resultData = resultData;
		this.statisticsPOD = statisticsPOD;
		this.logicServerId = logicServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_long(pid);
		_out.Write_pod(resultData);
		_out.Write_pod(statisticsPOD);
		_out.Write_string(logicServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		battleId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		pid = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		resultData = _in.Read_pod(BattleEndPOD.DynamicFactory);
		if (_in.HasRemaining())
		{
			statisticsPOD = _in.Read_pod(BattleStatisticsPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				logicServerId = _in.Read_string();
			}
		}
	}

	public Logic2GameNotifyBattleEndPOD Clone()
	{
		Logic2GameNotifyBattleEndPOD logic2GameNotifyBattleEndPOD = DynamicFactory();
		logic2GameNotifyBattleEndPOD.battleId = battleId;
		logic2GameNotifyBattleEndPOD.pid = pid;
		if (resultData != null)
		{
			logic2GameNotifyBattleEndPOD.resultData = resultData.Clone();
		}
		if (statisticsPOD != null)
		{
			logic2GameNotifyBattleEndPOD.statisticsPOD = statisticsPOD.Clone();
		}
		logic2GameNotifyBattleEndPOD.logicServerId = logicServerId;
		return logic2GameNotifyBattleEndPOD;
	}

	public void Clear()
	{
		battleId = 0L;
		pid = 0L;
		resultData = null;
		statisticsPOD = null;
		logicServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Logic2GameNotifyBattleEndPOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", resultData=");
		stringBuilder.Append(resultData);
		stringBuilder.Append(", statisticsPOD=");
		stringBuilder.Append(statisticsPOD);
		stringBuilder.Append(", logicServerId=");
		stringBuilder.Append(logicServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
