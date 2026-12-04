using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class GameEnterBattlePOD : IPOD
{
	public static readonly Func<GameEnterBattlePOD> FACTORY = () => new GameEnterBattlePOD();

	public static Func<GameEnterBattlePOD> DynamicFactory = FACTORY;

	public long battleId;

	public int levelCid;

	public GameEnterBattlePOD()
	{
	}

	public GameEnterBattlePOD(long battleId, int levelCid)
	{
		this.battleId = battleId;
		this.levelCid = levelCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(battleId);
		_out.Write_int(levelCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			battleId = _in.Read_long();
			if (_in.HasRemaining())
			{
				levelCid = _in.Read_int();
			}
		}
	}

	public GameEnterBattlePOD Clone()
	{
		GameEnterBattlePOD gameEnterBattlePOD = DynamicFactory();
		gameEnterBattlePOD.battleId = battleId;
		gameEnterBattlePOD.levelCid = levelCid;
		return gameEnterBattlePOD;
	}

	public void Clear()
	{
		battleId = 0L;
		levelCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameEnterBattlePOD [");
		stringBuilder.Append("battleId=");
		stringBuilder.Append(battleId);
		stringBuilder.Append(", levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
