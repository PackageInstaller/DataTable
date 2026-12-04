using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicCreateBattlePOD : IPOD
{
	public static readonly Func<Game2LogicCreateBattlePOD> FACTORY = () => new Game2LogicCreateBattlePOD();

	public static Func<Game2LogicCreateBattlePOD> DynamicFactory = FACTORY;

	public CreateBattlePOD createBattlePOD;

	public string gameServerId;

	public Game2LogicCreateBattlePOD()
	{
	}

	public Game2LogicCreateBattlePOD(CreateBattlePOD createBattlePOD, string gameServerId)
	{
		this.createBattlePOD = createBattlePOD;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_pod(createBattlePOD);
		_out.Write_string(gameServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			createBattlePOD = _in.Read_pod(CreateBattlePOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicCreateBattlePOD Clone()
	{
		Game2LogicCreateBattlePOD game2LogicCreateBattlePOD = DynamicFactory();
		if (createBattlePOD != null)
		{
			game2LogicCreateBattlePOD.createBattlePOD = createBattlePOD.Clone();
		}
		game2LogicCreateBattlePOD.gameServerId = gameServerId;
		return game2LogicCreateBattlePOD;
	}

	public void Clear()
	{
		createBattlePOD = null;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicCreateBattlePOD [");
		stringBuilder.Append("createBattlePOD=");
		stringBuilder.Append(createBattlePOD);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
