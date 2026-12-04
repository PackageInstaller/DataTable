using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicKickLogicPlayerResultPOD : IPOD
{
	public static readonly Func<Game2LogicKickLogicPlayerResultPOD> FACTORY = () => new Game2LogicKickLogicPlayerResultPOD();

	public static Func<Game2LogicKickLogicPlayerResultPOD> DynamicFactory = FACTORY;

	public int code;

	public Game2LogicKickLogicPlayerResultPOD()
	{
	}

	public Game2LogicKickLogicPlayerResultPOD(int code)
	{
		this.code = code;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(code);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			code = _in.Read_int();
		}
	}

	public Game2LogicKickLogicPlayerResultPOD Clone()
	{
		Game2LogicKickLogicPlayerResultPOD game2LogicKickLogicPlayerResultPOD = DynamicFactory();
		game2LogicKickLogicPlayerResultPOD.code = code;
		return game2LogicKickLogicPlayerResultPOD;
	}

	public void Clear()
	{
		code = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicKickLogicPlayerResultPOD [");
		stringBuilder.Append("code=");
		stringBuilder.Append(code);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
