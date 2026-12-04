using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicKickLevelPlayerOutPOD : IPOD
{
	public static readonly Func<Game2LogicKickLevelPlayerOutPOD> FACTORY = () => new Game2LogicKickLevelPlayerOutPOD();

	public static Func<Game2LogicKickLevelPlayerOutPOD> DynamicFactory = FACTORY;

	public long levelId;

	public long pid;

	public string gameServerId;

	public Game2LogicKickLevelPlayerOutPOD()
	{
	}

	public Game2LogicKickLevelPlayerOutPOD(long levelId, long pid, string gameServerId)
	{
		this.levelId = levelId;
		this.pid = pid;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(levelId);
		_out.Write_long(pid);
		_out.Write_string(gameServerId);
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
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicKickLevelPlayerOutPOD Clone()
	{
		Game2LogicKickLevelPlayerOutPOD game2LogicKickLevelPlayerOutPOD = DynamicFactory();
		game2LogicKickLevelPlayerOutPOD.levelId = levelId;
		game2LogicKickLevelPlayerOutPOD.pid = pid;
		game2LogicKickLevelPlayerOutPOD.gameServerId = gameServerId;
		return game2LogicKickLevelPlayerOutPOD;
	}

	public void Clear()
	{
		levelId = 0L;
		pid = 0L;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicKickLevelPlayerOutPOD [");
		stringBuilder.Append("levelId=");
		stringBuilder.Append(levelId);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
