using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class BattleEndPOD : IPOD
{
	public static readonly Func<BattleEndPOD> FACTORY = () => new BattleEndPOD();

	public static Func<BattleEndPOD> DynamicFactory = FACTORY;

	public long battleId;

	public BattleType battleType;

	public long hostPlayerId;

	public BattleTeamId successTeam;

	public bool stopNow;

	public BattleEndPOD()
	{
	}

	public BattleEndPOD(long battleId, BattleType battleType, long hostPlayerId, BattleTeamId successTeam, bool stopNow)
	{
		this.battleId = battleId;
		this.battleType = battleType;
		this.hostPlayerId = hostPlayerId;
		this.successTeam = successTeam;
		this.stopNow = stopNow;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_byte((sbyte)battleType);
		_out.Write_long(hostPlayerId);
		_out.Write_byte((sbyte)successTeam);
		_out.Write_boolean(stopNow);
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
		battleType = (BattleType)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		hostPlayerId = _in.Read_long();
		if (_in.HasRemaining())
		{
			successTeam = (BattleTeamId)_in.Read_byte();
			if (_in.HasRemaining())
			{
				stopNow = _in.Read_boolean();
			}
		}
	}

	public BattleEndPOD Clone()
	{
		BattleEndPOD battleEndPOD = DynamicFactory();
		battleEndPOD.battleId = battleId;
		battleEndPOD.battleType = battleType;
		battleEndPOD.hostPlayerId = hostPlayerId;
		battleEndPOD.successTeam = successTeam;
		battleEndPOD.stopNow = stopNow;
		return battleEndPOD;
	}

	public void Clear()
	{
		battleId = 0L;
		battleType = BattleType.Fake;
		hostPlayerId = 0L;
		successTeam = BattleTeamId.Red;
		stopNow = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleEndPOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", battleType=");
		stringBuilder.Append(battleType);
		stringBuilder.Append(", hostPlayerId=");
		stringBuilder.Append(hostPlayerId);
		stringBuilder.Append(", successTeam=");
		stringBuilder.Append(successTeam);
		stringBuilder.Append(", stopNow=");
		stringBuilder.Append(stopNow);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
