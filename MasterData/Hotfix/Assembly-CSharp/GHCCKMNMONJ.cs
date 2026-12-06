using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class GHCCKMNMONJ : FOMOACPELIG
{
	protected override PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO FPKOKNHAMMA()
	{
		return PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO.MapInfo;
	}

	public GHCCKMNMONJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	protected override bool IAEAODFINFO(PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF CBJNHMPKKCN)
	{
		foreach (KeyValuePair<uint, int> item in CBJNHMPKKCN.HKDFPCHFHEB.HAAPBONNPNI)
		{
			DMAIBPDOCDD.CNEGNMJOJDI.LAHPKNFFMKO(item.Key, item.Value);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(110087u, null);
		return true;
	}
}
