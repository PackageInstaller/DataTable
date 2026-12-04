using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicHeartbeatPOD : IPOD
{
	public static readonly Func<Game2LogicHeartbeatPOD> FACTORY = () => new Game2LogicHeartbeatPOD();

	public static Func<Game2LogicHeartbeatPOD> DynamicFactory = FACTORY;

	public string gameServerId;

	public long time;

	public string progressId;

	public Game2LogicHeartbeatPOD()
	{
	}

	public Game2LogicHeartbeatPOD(string gameServerId, long time, string progressId)
	{
		this.gameServerId = gameServerId;
		this.time = time;
		this.progressId = progressId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(gameServerId);
		_out.Write_long(time);
		_out.Write_string(progressId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		gameServerId = _in.Read_string();
		if (_in.HasRemaining())
		{
			time = _in.Read_long();
			if (_in.HasRemaining())
			{
				progressId = _in.Read_string();
			}
		}
	}

	public Game2LogicHeartbeatPOD Clone()
	{
		Game2LogicHeartbeatPOD game2LogicHeartbeatPOD = DynamicFactory();
		game2LogicHeartbeatPOD.gameServerId = gameServerId;
		game2LogicHeartbeatPOD.time = time;
		game2LogicHeartbeatPOD.progressId = progressId;
		return game2LogicHeartbeatPOD;
	}

	public void Clear()
	{
		gameServerId = null;
		time = 0L;
		progressId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicHeartbeatPOD [");
		stringBuilder.Append("gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append(", time=");
		stringBuilder.Append(time);
		stringBuilder.Append(", progressId=");
		stringBuilder.Append(progressId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
