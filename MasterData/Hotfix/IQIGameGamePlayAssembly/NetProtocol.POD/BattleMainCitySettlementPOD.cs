using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleMainCitySettlementPOD : IPOD
{
	public static readonly Func<BattleMainCitySettlementPOD> FACTORY = () => new BattleMainCitySettlementPOD();

	public static Func<BattleMainCitySettlementPOD> DynamicFactory = FACTORY;

	public int npcId;

	public BattleMainCitySettlementPOD()
	{
	}

	public BattleMainCitySettlementPOD(int npcId)
	{
		this.npcId = npcId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(npcId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			npcId = _in.Read_int();
		}
	}

	public BattleMainCitySettlementPOD Clone()
	{
		BattleMainCitySettlementPOD battleMainCitySettlementPOD = DynamicFactory();
		battleMainCitySettlementPOD.npcId = npcId;
		return battleMainCitySettlementPOD;
	}

	public void Clear()
	{
		npcId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleMainCitySettlementPOD [");
		stringBuilder.Append("npcId=");
		stringBuilder.Append(npcId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
