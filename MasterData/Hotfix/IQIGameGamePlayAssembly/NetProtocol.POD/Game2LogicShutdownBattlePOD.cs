using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicShutdownBattlePOD : IPOD
{
	public static readonly Func<Game2LogicShutdownBattlePOD> FACTORY = () => new Game2LogicShutdownBattlePOD();

	public static Func<Game2LogicShutdownBattlePOD> DynamicFactory = FACTORY;

	public long battleId;

	public string gameServerId;

	public Game2LogicShutdownBattlePOD()
	{
	}

	public Game2LogicShutdownBattlePOD(long battleId, string gameServerId)
	{
		this.battleId = battleId;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_string(gameServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			battleId = _in.Read_long();
			if (_in.HasRemaining())
			{
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicShutdownBattlePOD Clone()
	{
		Game2LogicShutdownBattlePOD game2LogicShutdownBattlePOD = DynamicFactory();
		game2LogicShutdownBattlePOD.battleId = battleId;
		game2LogicShutdownBattlePOD.gameServerId = gameServerId;
		return game2LogicShutdownBattlePOD;
	}

	public void Clear()
	{
		battleId = 0L;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicShutdownBattlePOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
