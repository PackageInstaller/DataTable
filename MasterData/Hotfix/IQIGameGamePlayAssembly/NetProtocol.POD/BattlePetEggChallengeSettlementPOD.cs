using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattlePetEggChallengeSettlementPOD : IPOD
{
	public static readonly Func<BattlePetEggChallengeSettlementPOD> FACTORY = () => new BattlePetEggChallengeSettlementPOD();

	public static Func<BattlePetEggChallengeSettlementPOD> DynamicFactory = FACTORY;

	public int levelCid;

	public int lastChallengePetEggTime;

	public BattlePetEggChallengeSettlementPOD()
	{
	}

	public BattlePetEggChallengeSettlementPOD(int levelCid, int lastChallengePetEggTime)
	{
		this.levelCid = levelCid;
		this.lastChallengePetEggTime = lastChallengePetEggTime;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(levelCid);
		_out.Write_int(lastChallengePetEggTime);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			levelCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				lastChallengePetEggTime = _in.Read_int();
			}
		}
	}

	public BattlePetEggChallengeSettlementPOD Clone()
	{
		BattlePetEggChallengeSettlementPOD battlePetEggChallengeSettlementPOD = DynamicFactory();
		battlePetEggChallengeSettlementPOD.levelCid = levelCid;
		battlePetEggChallengeSettlementPOD.lastChallengePetEggTime = lastChallengePetEggTime;
		return battlePetEggChallengeSettlementPOD;
	}

	public void Clear()
	{
		levelCid = 0;
		lastChallengePetEggTime = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattlePetEggChallengeSettlementPOD [");
		stringBuilder.Append("levelCid=");
		stringBuilder.Append(levelCid);
		stringBuilder.Append(", lastChallengePetEggTime=");
		stringBuilder.Append(lastChallengePetEggTime);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
