using CommonFrameWork;
using GF2.Message;

public class DOBOEAHDJGB : ACBPBAFIGED
{
	public uint NEJIDECLNML;

	public KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK;

	private void FCEJIHFPDJI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KOOODOBOGBA.GMLPMNKCHCO gMLPMNKCHCO = (KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD;
		if (!(bool)DKMPBDOFJNA.JOKJKBCBJAG("IsByShowUIGroup") && gMLPMNKCHCO.NHKPCEKHMKG == NEJIDECLNML)
		{
			PCLKPBIJAPE();
		}
	}

	private void FCMIFLNLJGC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (((KOOODOBOGBA.GMLPMNKCHCO)DKMPBDOFJNA.NGKDJOAJPGD).NHKPCEKHMKG == NEJIDECLNML)
		{
			PCLKPBIJAPE();
		}
	}

	public override bool NDPNBENBNIG()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN(NCIOMIIICEK);
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == NEJIDECLNML)
		{
			return true;
		}
		return false;
	}

	public DOBOEAHDJGB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 1 (out-of-bounds)*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public override void AOHFNECFOOE()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1449u, FCEJIHFPDJI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1426u, FCMIFLNLJGC);
	}

	public override void CMCICNKIAHA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1449u, FCEJIHFPDJI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1426u, FCMIFLNLJGC);
	}
}
