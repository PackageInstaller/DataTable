using GF2.Data;

public sealed class ONIMDBCAOLI : HCJBDCOCNMO
{
	public bool AIANGCKKDDJ;

	public int LLPAGCDGMIK;

	public string CNCJDBCHNAA;

	public uint FPEPIPDMJJO;

	public DevelopProperty[] PALAOFHEOLC;

	public int[] HONLDNDPECA;

	public ONIMDBCAOLI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		AIANGCKKDDJ = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[1].BBIDCLOJABF());
		LLPAGCDGMIK = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		CNCJDBCHNAA = ((AGPGLEMOGIM.Length > 3) ? AGPGLEMOGIM[3] : "");
		FPEPIPDMJJO = ((AGPGLEMOGIM.Length > 4) ? ((uint)OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[4].BBIDCLOJABF())) : 0u);
		if (AGPGLEMOGIM.Length > 5 && !string.IsNullOrEmpty(AGPGLEMOGIM[5]))
		{
			string[] array = AGPGLEMOGIM[5].DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			PALAOFHEOLC = new DevelopProperty[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				PALAOFHEOLC[i] = array[i].CDDOOMEOCPC<DevelopProperty>();
			}
		}
		if (AGPGLEMOGIM.Length > 6 && !string.IsNullOrEmpty(AGPGLEMOGIM[6]))
		{
			string[] array2 = AGPGLEMOGIM[6].DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			HONLDNDPECA = new int[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				HONLDNDPECA[j] = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array2[j].BBIDCLOJABF());
			}
		}
	}
}
