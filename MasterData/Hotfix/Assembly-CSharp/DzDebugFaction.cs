using LogEngine;

public class DzDebugFaction : DzMonoDebugBase<DzDebugFaction>
{
	public uint aId;

	public uint bId;

	public ICDDKGJGNAI dzUnitInfoParse = new ICDDKGJGNAI(new CODMELHGCKD());

	public override string NFOHNMBCPAM()
	{
		return "暗区阵营工具";
	}

	private void DPHKEDHNPHO()
	{
		if (aId == 0)
		{
			aId = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.EJNJEKKMDMC;
		}
		if (bId == 0)
		{
			bId = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.EJNJEKKMDMC;
		}
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(aId, out var PLJIMODMACH))
		{
			LoggerHelper.Error($"客户端无法找到 aId = {aId} 的单位 ");
			return;
		}
		if (!DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(bId, out var PLJIMODMACH2))
		{
			LoggerHelper.Error($"客户端无法找到 bId = {bId} 的单位 ");
			return;
		}
		dzUnitInfoParse.EIBHFOGAMMM();
		dzUnitInfoParse.BMHNFIHMHCD(PLJIMODMACH);
		string text = dzUnitInfoParse.CKJJKFLLPIE();
		LoggerHelper.Error("Debug 信息输出 A对象 = " + text);
		dzUnitInfoParse.EIBHFOGAMMM();
		dzUnitInfoParse.BMHNFIHMHCD(PLJIMODMACH2);
		string text2 = dzUnitInfoParse.CKJJKFLLPIE();
		LoggerHelper.Error("Debug 信息输出 B对象 = " + text2);
	}
}
