using System;
using System.Runtime.InteropServices;

public static class IAOALIIAIDF
{
	public static EODKCPEHHAO FCAOKKOHKLM(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (AABLEMALODN != null && AABLEMALODN.Length < 64)
		{
			throw new ArgumentException("areaToFlags 长度不足,需要至少 64");
		}
		if (PDKNOKKMCFB != null && PDKNOKKMCFB.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volVertCounts 长度不足,需要至少 volCount");
		}
		if (BPIKHPBOBOM != null && BPIKHPBOBOM.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmin 长度不足,需要至少 volCount");
		}
		if (LKNNECAHDMG != null && LKNNECAHDMG.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmax 长度不足,需要至少 volCount");
		}
		if (FAPOMMAOBOP != null && FAPOMMAOBOP.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volAreas 长度不足,需要至少 volCount");
		}
		if (EOBLCENEFKM != null && EOBLCENEFKM.Length < IGPENHDPDBK * 6)
		{
			throw new ArgumentException("omVerts 长度不足,需要至少 omCount*6");
		}
		if (MCPJIHKHOJE != null && MCPJIHKHOJE.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omRads 长度不足,需要至少 omCount");
		}
		if (HGAKELMHDGP != null && HGAKELMHDGP.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omDirs 长度不足,需要至少 omCount");
		}
		if (GONGKPMBKMD != null && GONGKPMBKMD.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omAreas 长度不足,需要至少 omCount");
		}
		if (BBNJMFGKENB != null && BBNJMFGKENB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omFlags 长度不足,需要至少 omCount");
		}
		if (GNHGMJNKHBB != null && GNHGMJNKHBB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omUserIds 长度不足,需要至少 omCount");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.ACCIBPEAPBL(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, AABLEMALODN, GHLENCODNMJ, PDKNOKKMCFB, BPIKHPBOBOM, LKNNECAHDMG, FAPOMMAOBOP, JHAGBOGACHG, EOBLCENEFKM, MCPJIHKHOJE, HGAKELMHDGP, GONGKPMBKMD, BBNJMFGKENB, GNHGMJNKHBB, IGPENHDPDBK, ref KJLDMPIDMEC, out KJOPGNCHDOD, out FNNOBLAGGFP);
	}

	public static byte[] NKHPDCNECKM(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI, int PCJNBGOFBEK, int FEGOCKJALNN, int PEMJGELLAAL)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (AABLEMALODN != null && AABLEMALODN.Length < 64)
		{
			throw new ArgumentException("areaToFlags 长度不足,需要至少 64");
		}
		if (PDKNOKKMCFB != null && PDKNOKKMCFB.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volVertCounts 长度不足,需要至少 volCount");
		}
		if (BPIKHPBOBOM != null && BPIKHPBOBOM.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmin 长度不足,需要至少 volCount");
		}
		if (LKNNECAHDMG != null && LKNNECAHDMG.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmax 长度不足,需要至少 volCount");
		}
		if (FAPOMMAOBOP != null && FAPOMMAOBOP.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volAreas 长度不足,需要至少 volCount");
		}
		if (EOBLCENEFKM != null && EOBLCENEFKM.Length < IGPENHDPDBK * 6)
		{
			throw new ArgumentException("omVerts 长度不足,需要至少 omCount*6");
		}
		if (MCPJIHKHOJE != null && MCPJIHKHOJE.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omRads 长度不足,需要至少 omCount");
		}
		if (HGAKELMHDGP != null && HGAKELMHDGP.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omDirs 长度不足,需要至少 omCount");
		}
		if (GONGKPMBKMD != null && GONGKPMBKMD.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omAreas 长度不足,需要至少 omCount");
		}
		if (BBNJMFGKENB != null && BBNJMFGKENB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omFlags 长度不足,需要至少 omCount");
		}
		if (GNHGMJNKHBB != null && GNHGMJNKHBB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omUserIds 长度不足,需要至少 omCount");
		}
		if (NFCJMAPJKKL != null && NFCJMAPJKKL.Length < 3)
		{
			throw new ArgumentException("bmin 长度不足,需要至少 3");
		}
		if (DEDHJCECOHI != null && DEDHJCECOHI.Length < 3)
		{
			throw new ArgumentException("bmax 长度不足,需要至少 3");
		}
		int num = BBBFILKGJLC.AFCMGDOFNHI(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, AABLEMALODN, GHLENCODNMJ, PDKNOKKMCFB, BPIKHPBOBOM, LKNNECAHDMG, FAPOMMAOBOP, JHAGBOGACHG, EOBLCENEFKM, MCPJIHKHOJE, HGAKELMHDGP, GONGKPMBKMD, BBNJMFGKENB, GNHGMJNKHBB, IGPENHDPDBK, ref KJLDMPIDMEC, NFCJMAPJKKL, DEDHJCECOHI, PCJNBGOFBEK, FEGOCKJALNN, PEMJGELLAAL, out var KJOPGNCHDOD, out var FNNOBLAGGFP);
		if (num != 0)
		{
			throw new InvalidOperationException("rcnBuildTileData failed: " + (EODKCPEHHAO)num);
		}
		try
		{
			byte[] array = new byte[FNNOBLAGGFP];
			Marshal.Copy(KJOPGNCHDOD, array, 0, FNNOBLAGGFP);
			return array;
		}
		finally
		{
			BBBFILKGJLC.GBFHFAGFAII(KJOPGNCHDOD);
		}
	}

	public static byte[] FCAOKKOHKLM(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (AABLEMALODN != null && AABLEMALODN.Length < 64)
		{
			throw new ArgumentException("areaToFlags 长度不足,需要至少 64");
		}
		if (PDKNOKKMCFB != null && PDKNOKKMCFB.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volVertCounts 长度不足,需要至少 volCount");
		}
		if (BPIKHPBOBOM != null && BPIKHPBOBOM.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmin 长度不足,需要至少 volCount");
		}
		if (LKNNECAHDMG != null && LKNNECAHDMG.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmax 长度不足,需要至少 volCount");
		}
		if (FAPOMMAOBOP != null && FAPOMMAOBOP.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volAreas 长度不足,需要至少 volCount");
		}
		if (EOBLCENEFKM != null && EOBLCENEFKM.Length < IGPENHDPDBK * 6)
		{
			throw new ArgumentException("omVerts 长度不足,需要至少 omCount*6");
		}
		if (MCPJIHKHOJE != null && MCPJIHKHOJE.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omRads 长度不足,需要至少 omCount");
		}
		if (HGAKELMHDGP != null && HGAKELMHDGP.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omDirs 长度不足,需要至少 omCount");
		}
		if (GONGKPMBKMD != null && GONGKPMBKMD.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omAreas 长度不足,需要至少 omCount");
		}
		if (BBNJMFGKENB != null && BBNJMFGKENB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omFlags 长度不足,需要至少 omCount");
		}
		if (GNHGMJNKHBB != null && GNHGMJNKHBB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omUserIds 长度不足,需要至少 omCount");
		}
		int num = BBBFILKGJLC.ACCIBPEAPBL(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, AABLEMALODN, GHLENCODNMJ, PDKNOKKMCFB, BPIKHPBOBOM, LKNNECAHDMG, FAPOMMAOBOP, JHAGBOGACHG, EOBLCENEFKM, MCPJIHKHOJE, HGAKELMHDGP, GONGKPMBKMD, BBNJMFGKENB, GNHGMJNKHBB, IGPENHDPDBK, ref KJLDMPIDMEC, out var KJOPGNCHDOD, out var FNNOBLAGGFP);
		if (num != 0)
		{
			throw new InvalidOperationException("rcnBuildSoloNavMesh failed: " + (EODKCPEHHAO)num);
		}
		try
		{
			byte[] array = new byte[FNNOBLAGGFP];
			Marshal.Copy(KJOPGNCHDOD, array, 0, FNNOBLAGGFP);
			return array;
		}
		finally
		{
			BBBFILKGJLC.GBFHFAGFAII(KJOPGNCHDOD);
		}
	}

	public static EODKCPEHHAO NKHPDCNECKM(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ushort[] AABLEMALODN, float[] GHLENCODNMJ, int[] PDKNOKKMCFB, float[] BPIKHPBOBOM, float[] LKNNECAHDMG, byte[] FAPOMMAOBOP, int JHAGBOGACHG, float[] EOBLCENEFKM, float[] MCPJIHKHOJE, byte[] HGAKELMHDGP, byte[] GONGKPMBKMD, ushort[] BBNJMFGKENB, uint[] GNHGMJNKHBB, int IGPENHDPDBK, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI, int PCJNBGOFBEK, int FEGOCKJALNN, int PEMJGELLAAL, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (AABLEMALODN != null && AABLEMALODN.Length < 64)
		{
			throw new ArgumentException("areaToFlags 长度不足,需要至少 64");
		}
		if (PDKNOKKMCFB != null && PDKNOKKMCFB.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volVertCounts 长度不足,需要至少 volCount");
		}
		if (BPIKHPBOBOM != null && BPIKHPBOBOM.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmin 长度不足,需要至少 volCount");
		}
		if (LKNNECAHDMG != null && LKNNECAHDMG.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volHmax 长度不足,需要至少 volCount");
		}
		if (FAPOMMAOBOP != null && FAPOMMAOBOP.Length < JHAGBOGACHG)
		{
			throw new ArgumentException("volAreas 长度不足,需要至少 volCount");
		}
		if (EOBLCENEFKM != null && EOBLCENEFKM.Length < IGPENHDPDBK * 6)
		{
			throw new ArgumentException("omVerts 长度不足,需要至少 omCount*6");
		}
		if (MCPJIHKHOJE != null && MCPJIHKHOJE.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omRads 长度不足,需要至少 omCount");
		}
		if (HGAKELMHDGP != null && HGAKELMHDGP.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omDirs 长度不足,需要至少 omCount");
		}
		if (GONGKPMBKMD != null && GONGKPMBKMD.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omAreas 长度不足,需要至少 omCount");
		}
		if (BBNJMFGKENB != null && BBNJMFGKENB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omFlags 长度不足,需要至少 omCount");
		}
		if (GNHGMJNKHBB != null && GNHGMJNKHBB.Length < IGPENHDPDBK)
		{
			throw new ArgumentException("omUserIds 长度不足,需要至少 omCount");
		}
		if (NFCJMAPJKKL != null && NFCJMAPJKKL.Length < 3)
		{
			throw new ArgumentException("bmin 长度不足,需要至少 3");
		}
		if (DEDHJCECOHI != null && DEDHJCECOHI.Length < 3)
		{
			throw new ArgumentException("bmax 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.AFCMGDOFNHI(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, AABLEMALODN, GHLENCODNMJ, PDKNOKKMCFB, BPIKHPBOBOM, LKNNECAHDMG, FAPOMMAOBOP, JHAGBOGACHG, EOBLCENEFKM, MCPJIHKHOJE, HGAKELMHDGP, GONGKPMBKMD, BBNJMFGKENB, GNHGMJNKHBB, IGPENHDPDBK, ref KJLDMPIDMEC, NFCJMAPJKKL, DEDHJCECOHI, PCJNBGOFBEK, FEGOCKJALNN, PEMJGELLAAL, out KJOPGNCHDOD, out FNNOBLAGGFP);
	}

	public static void LIBFGIHFHBL(out MBGJDFPMMBM CKBCJNENJDH)
	{
		BBBFILKGJLC.CMACKAFEEKM(out CKBCJNENJDH);
	}

	public static void DHCEODKFMFH(out GBFHDIMPEIK EONKEAMHIAL)
	{
		BBBFILKGJLC.FFFLMHGFIJJ(out EONKEAMHIAL);
	}

	public static void AHHLNPFIPKP(IntPtr DMLAAAJAFLL)
	{
		BBBFILKGJLC.GBFHFAGFAII(DMLAAAJAFLL);
	}

	public static byte[] LLDBFGAFMGP(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (NFCJMAPJKKL != null && NFCJMAPJKKL.Length < 3)
		{
			throw new ArgumentException("bmin 长度不足,需要至少 3");
		}
		if (DEDHJCECOHI != null && DEDHJCECOHI.Length < 3)
		{
			throw new ArgumentException("bmax 长度不足,需要至少 3");
		}
		int num = BBBFILKGJLC.OFJGFAPMCIC(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, ref KJLDMPIDMEC, NFCJMAPJKKL, DEDHJCECOHI, out var KJOPGNCHDOD, out var FNNOBLAGGFP);
		if (num != 0)
		{
			throw new InvalidOperationException("rcnDebugVoxelize failed: " + (EODKCPEHHAO)num);
		}
		try
		{
			byte[] array = new byte[FNNOBLAGGFP];
			Marshal.Copy(KJOPGNCHDOD, array, 0, FNNOBLAGGFP);
			return array;
		}
		finally
		{
			BBBFILKGJLC.GBFHFAGFAII(KJOPGNCHDOD);
		}
	}

	public static int PHAJNCABJFL()
	{
		return BBBFILKGJLC.HAJNNNJADIK();
	}

	public static EODKCPEHHAO LLDBFGAFMGP(float[] CAEJPILLHOL, int INLFHAIJKCM, int[] PIAHCADMAKO, int IHNABADJEPH, byte[] LFJEJNBCGHC, ref GBFHDIMPEIK KJLDMPIDMEC, float[] NFCJMAPJKKL, float[] DEDHJCECOHI, out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP)
	{
		if (CAEJPILLHOL != null && CAEJPILLHOL.Length < INLFHAIJKCM * 3)
		{
			throw new ArgumentException("verts 长度不足,需要至少 vertCount*3");
		}
		if (PIAHCADMAKO != null && PIAHCADMAKO.Length < IHNABADJEPH * 3)
		{
			throw new ArgumentException("tris 长度不足,需要至少 triCount*3");
		}
		if (LFJEJNBCGHC != null && LFJEJNBCGHC.Length < IHNABADJEPH)
		{
			throw new ArgumentException("triAreas 长度不足,需要至少 triCount");
		}
		if (NFCJMAPJKKL != null && NFCJMAPJKKL.Length < 3)
		{
			throw new ArgumentException("bmin 长度不足,需要至少 3");
		}
		if (DEDHJCECOHI != null && DEDHJCECOHI.Length < 3)
		{
			throw new ArgumentException("bmax 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.OFJGFAPMCIC(CAEJPILLHOL, INLFHAIJKCM, PIAHCADMAKO, IHNABADJEPH, LFJEJNBCGHC, ref KJLDMPIDMEC, NFCJMAPJKKL, DEDHJCECOHI, out KJOPGNCHDOD, out FNNOBLAGGFP);
	}
}
