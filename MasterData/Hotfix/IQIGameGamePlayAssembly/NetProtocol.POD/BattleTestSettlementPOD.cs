using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleTestSettlementPOD : IPOD
{
	public static readonly Func<BattleTestSettlementPOD> FACTORY = () => new BattleTestSettlementPOD();

	public static Func<BattleTestSettlementPOD> DynamicFactory = FACTORY;

	public void Serial(SOutputStream _out)
	{
	}

	public void UnSerial(SInputStream _in)
	{
	}

	public BattleTestSettlementPOD Clone()
	{
		return DynamicFactory();
	}

	public void Clear()
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleTestSettlementPOD [");
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
