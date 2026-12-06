using System.Collections.Generic;

internal sealed class AEJHLCEMAMO : LOMEODGEMOO
{
	private readonly List<BAFGDOHJGHK> IHHLFEFLNHK = new List<BAFGDOHJGHK>(8);

	private static bool CFBMGMEFOPF(BAFGDOHJGHK IEELGIJIDAL, uint HGPFOIDPJJD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0005: Stack underflow*/)[-92] == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private static GHCJGELIJML KFMINAFNFEC(List<BAFGDOHJGHK> JNPKKNPHAOK)
	{
		JNPKKNPHAOK?.Clear();
		if (JNPKKNPHAOK == null)
		{
			return null;
		}
		MILELMBOCLO mILELMBOCLO = (JCFBEKBMEJI.DALEECININJ?.MPDGANAOAKE)?.OBMDOFGHFBD ?? MILELMBOCLO.KCACOICILOO;
		LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
		if (!mILELMBOCLO.AFFJPPPMDLD || lKPOBDHKNKA == null || !lKPOBDHKNKA.KMPCABJPFMF(mILELMBOCLO.DBOHNGAAECE, out var NLNIODAMACF) || NLNIODAMACF == null)
		{
			return null;
		}
		JNPKKNPHAOK.AddRange(NLNIODAMACF.EHOMLJOEPPB());
		return NLNIODAMACF;
	}

	public void FDJBNFOCFGA(List<EKBHOIHCBHH> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		GHCJGELIJML gHCJGELIJML = KFMINAFNFEC(IHHLFEFLNHK);
		if (!DLLDAEDFBOF.LJOPGANNILO(gHCJGELIJML, out var CANCDAMJPBC))
		{
			return;
		}
		uint mBEJEOAELJK = gHCJGELIJML.NIGNAOPNOIE;
		uint hGPFOIDPJJD = OAPJEDFGEFL.IDLNKEFBOMD();
		for (int i = 0; i < IHHLFEFLNHK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = IHHLFEFLNHK.get_Item(i);
			if (CFBMGMEFOPF(bAFGDOHJGHK, hGPFOIDPJJD))
			{
				JNPKKNPHAOK.Add(new EKBHOIHCBHH
				{
					BJHIGAPDGBP = OELPNCEHFFN.OGDOEIAEDJA(bAFGDOHJGHK.AEBGIGLHENM),
					PKGABAEELAA = bAFGDOHJGHK.CHNEFAODPAD,
					MHEOFPKFHEI = CANCDAMJPBC.MHEOFPKFHEI,
					MDNDIBPPOFD = CANCDAMJPBC.MDNDIBPPOFD,
					MIAAHFLBBPC = CANCDAMJPBC.MIAAHFLBBPC,
					HEAKDELLBPK = gHCJGELIJML.MOLMKCBPIAH,
					AFCKCGOPEPP = GMKOGKNBNCK.Quest,
					IKCBLPCLLLK = HFOPHNKDKPL.APMMPCAAJID(mBEJEOAELJK, bAFGDOHJGHK)
				});
			}
		}
	}
}
