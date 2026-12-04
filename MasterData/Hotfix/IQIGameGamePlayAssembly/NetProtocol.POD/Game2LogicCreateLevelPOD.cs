using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class Game2LogicCreateLevelPOD : IPOD
{
	public static readonly Func<Game2LogicCreateLevelPOD> FACTORY = () => new Game2LogicCreateLevelPOD();

	public static Func<Game2LogicCreateLevelPOD> DynamicFactory = FACTORY;

	public CreateLevelPOD createLevelPOD;

	public string gameServerId;

	public Game2LogicCreateLevelPOD()
	{
	}

	public Game2LogicCreateLevelPOD(CreateLevelPOD createLevelPOD, string gameServerId)
	{
		this.createLevelPOD = createLevelPOD;
		this.gameServerId = gameServerId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_pod(createLevelPOD);
		_out.Write_string(gameServerId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			createLevelPOD = _in.Read_pod(CreateLevelPOD.DynamicFactory);
			if (_in.HasRemaining())
			{
				gameServerId = _in.Read_string();
			}
		}
	}

	public Game2LogicCreateLevelPOD Clone()
	{
		Game2LogicCreateLevelPOD game2LogicCreateLevelPOD = DynamicFactory();
		if (createLevelPOD != null)
		{
			game2LogicCreateLevelPOD.createLevelPOD = createLevelPOD.Clone();
		}
		game2LogicCreateLevelPOD.gameServerId = gameServerId;
		return game2LogicCreateLevelPOD;
	}

	public void Clear()
	{
		createLevelPOD = null;
		gameServerId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Game2LogicCreateLevelPOD [");
		stringBuilder.Append("createLevelPOD=");
		stringBuilder.Append(createLevelPOD);
		stringBuilder.Append(", gameServerId=");
		stringBuilder.Append(gameServerId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
