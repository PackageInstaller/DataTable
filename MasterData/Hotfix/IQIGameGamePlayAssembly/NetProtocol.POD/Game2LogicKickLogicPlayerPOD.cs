using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class Game2LogicKickLogicPlayerPOD : IPOD
{
	public static readonly Func<Game2LogicKickLogicPlayerPOD> FACTORY = () => new Game2LogicKickLogicPlayerPOD();

	public static Func<Game2LogicKickLogicPlayerPOD> DynamicFactory = FACTORY;

	public KickLogicPlayerReason reason;

	public long pid;

	public string gameServerId;

	public Game2LogicKickLogicPlayerPOD()
	{
	}

	public Game2LogicKickLogicPlayerPOD(KickLogicPlayerReason reason, long pid, string gameServerId)
	{
		this.reason = reason;
		this.pid = pid;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_byte((sbyte)reason);
		_out.Write_long(pid);
		_out.Write_string(gameServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		reason = (KickLogicPlayerReason)_in.Read_byte();
		if (_in.HasRemaining())
		{
			pid = _in.Read_long();
			if (_in.HasRemaining())
			{
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicKickLogicPlayerPOD Clone()
	{
		Game2LogicKickLogicPlayerPOD game2LogicKickLogicPlayerPOD = DynamicFactory();
		game2LogicKickLogicPlayerPOD.reason = reason;
		game2LogicKickLogicPlayerPOD.pid = pid;
		game2LogicKickLogicPlayerPOD.gameServerId = gameServerId;
		return game2LogicKickLogicPlayerPOD;
	}

	public void Clear()
	{
		reason = KickLogicPlayerReason.Default;
		pid = 0L;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicKickLogicPlayerPOD [");
		stringBuilder.Append("reason=");
		stringBuilder.Append(reason);
		stringBuilder.Append(", pid=");
		stringBuilder.Append(pid);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
