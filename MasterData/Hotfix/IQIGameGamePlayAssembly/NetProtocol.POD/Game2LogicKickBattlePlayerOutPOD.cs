using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicKickBattlePlayerOutPOD : IPOD
{
	public static readonly Func<Game2LogicKickBattlePlayerOutPOD> FACTORY = () => new Game2LogicKickBattlePlayerOutPOD();

	public static Func<Game2LogicKickBattlePlayerOutPOD> DynamicFactory = FACTORY;

	public long battleId;

	public long pid;

	public string gameServerId;

	public Game2LogicKickBattlePlayerOutPOD()
	{
	}

	public Game2LogicKickBattlePlayerOutPOD(long battleId, long pid, string gameServerId)
	{
		this.battleId = battleId;
		this.pid = pid;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_long(pid);
		_out.Write_string(gameServerId);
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
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicKickBattlePlayerOutPOD Clone()
	{
		Game2LogicKickBattlePlayerOutPOD game2LogicKickBattlePlayerOutPOD = DynamicFactory();
		game2LogicKickBattlePlayerOutPOD.battleId = battleId;
		game2LogicKickBattlePlayerOutPOD.pid = pid;
		game2LogicKickBattlePlayerOutPOD.gameServerId = gameServerId;
		return game2LogicKickBattlePlayerOutPOD;
	}

	public void Clear()
	{
		battleId = 0L;
		pid = 0L;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicKickBattlePlayerOutPOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
