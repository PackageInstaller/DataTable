using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleChallengeSettlementPOD : IPOD
{
	public static readonly Func<BattleChallengeSettlementPOD> FACTORY = () => new BattleChallengeSettlementPOD();

	public static Func<BattleChallengeSettlementPOD> DynamicFactory = FACTORY;

	public int levelCid;

	public BattleChallengeSettlementPOD()
	{
	}

	public BattleChallengeSettlementPOD(int levelCid)
	{
		this.levelCid = levelCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(levelCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			levelCid = _in.Read_int();
		}
	}

	public BattleChallengeSettlementPOD Clone()
	{
		BattleChallengeSettlementPOD battleChallengeSettlementPOD = DynamicFactory();
		battleChallengeSettlementPOD.levelCid = levelCid;
		return battleChallengeSettlementPOD;
	}

	public void Clear()
	{
		levelCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleChallengeSettlementPOD [");
		stringBuilder.Append("levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
