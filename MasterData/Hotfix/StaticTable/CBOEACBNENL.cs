public class CBOEACBNENL : HCJBDCOCNMO
{
	public int? BDHGDJONDPK;

	public int JDCDOLCKCAG;

	public ulong MOPIOJCKOIO;

	public int PLOJGEPEHHL;

	public int HNOEJNCHJKJ;

	public int? GBDMJMAGKEA;

	public int DOIJMAOMPCB;

	public ulong FLIPGNCLGIP;

	public int CJOMAJGLOCJ;

	public string IOJOKEPMCJO;

	public string FLLNAOLIOJN;

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		if (!string.IsNullOrEmpty(AGPGLEMOGIM[1]))
		{
			BFBFMPAOHHK(AGPGLEMOGIM[1], out var HIDMHKCBMGC, out JDCDOLCKCAG);
			BDHGDJONDPK = HIDMHKCBMGC;
		}
		else
		{
			BDHGDJONDPK = null;
		}
		MOPIOJCKOIO = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		PLOJGEPEHHL = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[3].BBIDCLOJABF());
		HNOEJNCHJKJ = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[4].BBIDCLOJABF());
		if (!string.IsNullOrEmpty(AGPGLEMOGIM[5]))
		{
			BFBFMPAOHHK(AGPGLEMOGIM[5], out var HIDMHKCBMGC2, out DOIJMAOMPCB);
			GBDMJMAGKEA = HIDMHKCBMGC2;
		}
		else
		{
			GBDMJMAGKEA = null;
		}
		FLIPGNCLGIP = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[6].BBIDCLOJABF());
		CJOMAJGLOCJ = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[7].BBIDCLOJABF());
		IOJOKEPMCJO = AGPGLEMOGIM[8];
		FLLNAOLIOJN = AGPGLEMOGIM[9];
	}

	private void BFBFMPAOHHK(string EFBNCCHMFCE, out int HIDMHKCBMGC, out int AHODKMPDNEP)
	{
		string[] array = EFBNCCHMFCE.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out HIDMHKCBMGC);
			int.TryParse(array[1], out AHODKMPDNEP);
		}
		else
		{
			HIDMHKCBMGC = 0;
			AHODKMPDNEP = 0;
		}
	}

	public CBOEACBNENL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
