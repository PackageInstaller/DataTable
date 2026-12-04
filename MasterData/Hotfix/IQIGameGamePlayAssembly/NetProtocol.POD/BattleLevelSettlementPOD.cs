using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleLevelSettlementPOD : IPOD
{
	public static readonly Func<BattleLevelSettlementPOD> FACTORY = () => new BattleLevelSettlementPOD();

	public static Func<BattleLevelSettlementPOD> DynamicFactory = FACTORY;

	public void Serial(SOutputStream _out)
	{
	}

	public void UnSerial(SInputStream _in)
	{
	}

	public BattleLevelSettlementPOD Clone()
	{
		return DynamicFactory();
	}

	public void Clear()
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleLevelSettlementPOD [");
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
