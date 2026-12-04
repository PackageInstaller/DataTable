using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicShutdownLevelPOD : IPOD
{
	public static readonly Func<Game2LogicShutdownLevelPOD> FACTORY = () => new Game2LogicShutdownLevelPOD();

	public static Func<Game2LogicShutdownLevelPOD> DynamicFactory = FACTORY;

	public long levelId;

	public string gameServerId;

	public Game2LogicShutdownLevelPOD()
	{
	}

	public Game2LogicShutdownLevelPOD(long levelId, string gameServerId)
	{
		this.levelId = levelId;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(levelId);
		_out.Write_string(gameServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			levelId = _in.Read_long();
			if (_in.HasRemaining())
			{
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicShutdownLevelPOD Clone()
	{
		Game2LogicShutdownLevelPOD game2LogicShutdownLevelPOD = DynamicFactory();
		game2LogicShutdownLevelPOD.levelId = levelId;
		game2LogicShutdownLevelPOD.gameServerId = gameServerId;
		return game2LogicShutdownLevelPOD;
	}

	public void Clear()
	{
		levelId = 0L;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicShutdownLevelPOD [");
		stringBuilder.Append("levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
