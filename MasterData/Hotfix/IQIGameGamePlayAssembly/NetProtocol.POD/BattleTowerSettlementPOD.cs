using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleTowerSettlementPOD : IPOD
{
	public static readonly Func<BattleTowerSettlementPOD> FACTORY = () => new BattleTowerSettlementPOD();

	public static Func<BattleTowerSettlementPOD> DynamicFactory = FACTORY;

	public int towerFloorCid;

	public BattleTowerSettlementPOD()
	{
	}

	public BattleTowerSettlementPOD(int towerFloorCid)
	{
		this.towerFloorCid = towerFloorCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(towerFloorCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (_in.HasRemaining())
		{
			towerFloorCid = _in.Read_int();
		}
	}

	public BattleTowerSettlementPOD Clone()
	{
		BattleTowerSettlementPOD battleTowerSettlementPOD = DynamicFactory();
		battleTowerSettlementPOD.towerFloorCid = towerFloorCid;
		return battleTowerSettlementPOD;
	}

	public void Clear()
	{
		towerFloorCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleTowerSettlementPOD [");
		stringBuilder.Append("towerFloorCid=");
		stringBuilder.Append(towerFloorCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
