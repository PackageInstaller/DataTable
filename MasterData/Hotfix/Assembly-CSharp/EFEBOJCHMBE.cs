using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class EFEBOJCHMBE
{
	public static Func<string, NDEKIOLBBKN> GHIPDJJEIBM = null;

	public static Func<string, string> GGBHNODJHFG = null;

	public static readonly EFEBOJCHMBE KCACOICILOO = new EFEBOJCHMBE(string.Empty);

	[CompilerGenerated]
	private NDEKIOLBBKN FIDDPOHAKDM__BackingField;

	[CompilerGenerated]
	private bool HLCINLHLPCD__BackingField;

	[CompilerGenerated]
	private bool NCNEGNGCJJA__BackingField;

	private string GLDGEDPOEKI;

	private const string AINNLOLHNMK = "</b>";

	private const string BPOJJIFIJAI = "</i>";

	private const string LANKPAPNGEO = "</color>";

	private const string PBEBFOADEIL = "</size>";

	public NDEKIOLBBKN JMKGMAJDHIH
	{
		[CompilerGenerated]
		get
		{
			return FIDDPOHAKDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FIDDPOHAKDM__BackingField = value;
		}
	}

	public string DPNNMBAJPLN => JMKGMAJDHIH.DPNNMBAJPLN;

	public string FGPCNPPDKJA => JMKGMAJDHIH.FGPCNPPDKJA;

	public List<IMLEDMPLOGD> KJDCCJNMJML => JMKGMAJDHIH.KJDCCJNMJML;

	public int LFBGOBBCKDE => KJDCCJNMJML.Count;

	public string GNDKNKEGABP => JMKGMAJDHIH.GNDKNKEGABP;

	public bool KBKBKDDGHHB
	{
		[CompilerGenerated]
		get
		{
			return HLCINLHLPCD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HLCINLHLPCD__BackingField = value;
		}
	}

	public bool LDBDDGDGIFC
	{
		[CompilerGenerated]
		get
		{
			return NCNEGNGCJJA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NCNEGNGCJJA__BackingField = value;
		}
	}

	public string HKBPAGMBLNP
	{
		get
		{
			HPENMMAGLAN();
			return GLDGEDPOEKI;
		}
	}

	private static NDEKIOLBBKN NPBDGKDFPKK(string EFAOABPGIJN)
	{
		if (GHIPDJJEIBM == null)
		{
			return new KGDNAADPKFC(EFAOABPGIJN);
		}
		return GHIPDJJEIBM(EFAOABPGIJN);
	}

	internal static string NGNMENMCAKI(string EFAOABPGIJN)
	{
		if (GGBHNODJHFG == null)
		{
			return new KGDNAADPKFC(EFAOABPGIJN, AKFAKGGKIBB: true).FGPCNPPDKJA;
		}
		return GGBHNODJHFG(EFAOABPGIJN);
	}

	public void HPENMMAGLAN()
	{
		if (!string.IsNullOrEmpty(GLDGEDPOEKI))
		{
			return;
		}
		GLDGEDPOEKI = "";
		IMLEDMPLOGD.JGOOHKNAECO jGOOHKNAECO = new IMLEDMPLOGD.JGOOHKNAECO();
		Stack<string> stack = new Stack<string>();
		for (int i = 0; i < KJDCCJNMJML.Count; i++)
		{
			IMLEDMPLOGD iMLEDMPLOGD = KJDCCJNMJML.get_Item(i);
			if (iMLEDMPLOGD.CJLJCNEAJNB.NKOGCMNCHIE(jGOOHKNAECO))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.BIJOHHOANLE(jGOOHKNAECO))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.KCOEHGNOLDO(jGOOHKNAECO))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.NJENKMIBLJD(jGOOHKNAECO))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.OGBFNMHCLAF(jGOOHKNAECO))
			{
				GLDGEDPOEKI = GLDGEDPOEKI + "<color=" + iMLEDMPLOGD.CJLJCNEAJNB.MGGJLFCKDJH + ">";
				stack.Push("</color>");
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.BHJOKMDODFO(jGOOHKNAECO))
			{
				GLDGEDPOEKI = GLDGEDPOEKI + "<size=" + iMLEDMPLOGD.CJLJCNEAJNB.MICLJJNHJEA + ">";
				stack.Push("</size>");
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.EAPOBAMLHIK(jGOOHKNAECO))
			{
				GLDGEDPOEKI += "<i>";
				stack.Push("</i>");
			}
			if (iMLEDMPLOGD.CJLJCNEAJNB.DLLMJCAIBAA(jGOOHKNAECO))
			{
				GLDGEDPOEKI += "<b>";
				stack.Push("</b>");
			}
			iMLEDMPLOGD.HFEBONJGCIB = GLDGEDPOEKI.Length;
			GLDGEDPOEKI += iMLEDMPLOGD.PMOEFCHJCHB;
			if (iMLEDMPLOGD.CJLJCNEAJNB.GHLLMNPHGLI)
			{
				GLDGEDPOEKI += " ";
			}
			jGOOHKNAECO = iMLEDMPLOGD.CJLJCNEAJNB;
		}
		if (jGOOHKNAECO.LGKIJKFCNDO)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (jGOOHKNAECO.BBOGNFNKCGK)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (jGOOHKNAECO.MHMLHFDOMGO)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (jGOOHKNAECO.MDECHMDHCKH)
		{
			GLDGEDPOEKI += stack.Pop();
		}
	}

	public EFEBOJCHMBE(string EFAOABPGIJN)
	{
		JMKGMAJDHIH = NPBDGKDFPKK(EFAOABPGIJN);
		LDBDDGDGIFC = true;
		foreach (IMLEDMPLOGD item in JMKGMAJDHIH.KJDCCJNMJML)
		{
			if (item.CJLJCNEAJNB.MOCCNNDHOCA)
			{
				KBKBKDDGHHB = true;
			}
			if (!item.CJLJCNEAJNB.MOCCNNDHOCA || item.CJLJCNEAJNB.GMLNMKJCLGK != 0f)
			{
				LDBDDGDGIFC = false;
			}
		}
	}
}
