using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KCJHFLNNKKN
{
	public static Func<string, FIGCMCFOLMA> GHIPDJJEIBM = null;

	public static Func<string, string> GGBHNODJHFG = null;

	public static readonly KCJHFLNNKKN KCACOICILOO = new KCJHFLNNKKN(string.Empty);

	[CompilerGenerated]
	private FIGCMCFOLMA FIDDPOHAKDM__BackingField;

	[CompilerGenerated]
	private bool HLCINLHLPCD__BackingField;

	[CompilerGenerated]
	private bool NCNEGNGCJJA__BackingField;

	private string GLDGEDPOEKI;

	private const string AINNLOLHNMK = "</b>";

	private const string BPOJJIFIJAI = "</i>";

	private const string LANKPAPNGEO = "</color>";

	private const string PBEBFOADEIL = "</size>";

	public FIGCMCFOLMA JMKGMAJDHIH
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

	public List<JEKGHNMCPCC> KJDCCJNMJML => JMKGMAJDHIH.KJDCCJNMJML;

	public int LFBGOBBCKDE => KJDCCJNMJML.Count;

	public string KAILNOCGCEC => JMKGMAJDHIH.GNDKNKEGABP;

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

	public void HPENMMAGLAN()
	{
		if (!string.IsNullOrEmpty(GLDGEDPOEKI))
		{
			return;
		}
		GLDGEDPOEKI = "";
		JEKGHNMCPCC.HPLDOKNDNPA hPLDOKNDNPA = new JEKGHNMCPCC.HPLDOKNDNPA();
		Stack<string> stack = new Stack<string>();
		for (int i = 0; i < KJDCCJNMJML.Count; i++)
		{
			JEKGHNMCPCC jEKGHNMCPCC = KJDCCJNMJML.get_Item(i);
			if (jEKGHNMCPCC.CJLJCNEAJNB.NKOGCMNCHIE(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.BIJOHHOANLE(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.KCOEHGNOLDO(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.NJENKMIBLJD(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += stack.Pop();
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.OGBFNMHCLAF(hPLDOKNDNPA))
			{
				GLDGEDPOEKI = GLDGEDPOEKI + "<color=" + jEKGHNMCPCC.CJLJCNEAJNB.MGGJLFCKDJH + ">";
				stack.Push("</color>");
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.BHJOKMDODFO(hPLDOKNDNPA))
			{
				GLDGEDPOEKI = GLDGEDPOEKI + "<size=" + jEKGHNMCPCC.CJLJCNEAJNB.MICLJJNHJEA + ">";
				stack.Push("</size>");
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.EAPOBAMLHIK(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += "<i>";
				stack.Push("</i>");
			}
			if (jEKGHNMCPCC.CJLJCNEAJNB.DLLMJCAIBAA(hPLDOKNDNPA))
			{
				GLDGEDPOEKI += "<b>";
				stack.Push("</b>");
			}
			jEKGHNMCPCC.HFEBONJGCIB = GLDGEDPOEKI.Length;
			GLDGEDPOEKI += jEKGHNMCPCC.PMOEFCHJCHB;
			if (jEKGHNMCPCC.CJLJCNEAJNB.GHLLMNPHGLI)
			{
				GLDGEDPOEKI += " ";
			}
			hPLDOKNDNPA = jEKGHNMCPCC.CJLJCNEAJNB;
		}
		if (hPLDOKNDNPA.LGKIJKFCNDO)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (hPLDOKNDNPA.BBOGNFNKCGK)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (hPLDOKNDNPA.MHMLHFDOMGO)
		{
			GLDGEDPOEKI += stack.Pop();
		}
		if (hPLDOKNDNPA.MDECHMDHCKH)
		{
			GLDGEDPOEKI += stack.Pop();
		}
	}

	public KCJHFLNNKKN(string EFAOABPGIJN)
	{
		JMKGMAJDHIH = NPBDGKDFPKK(EFAOABPGIJN);
		LDBDDGDGIFC = true;
		foreach (JEKGHNMCPCC item in JMKGMAJDHIH.KJDCCJNMJML)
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

	internal static string NGNMENMCAKI(string EFAOABPGIJN)
	{
		if (GGBHNODJHFG == null)
		{
			return new JMAENCEEPJE(EFAOABPGIJN, AKFAKGGKIBB: true).FGPCNPPDKJA;
		}
		return GGBHNODJHFG(EFAOABPGIJN);
	}

	private static FIGCMCFOLMA NPBDGKDFPKK(string EFAOABPGIJN)
	{
		if (GHIPDJJEIBM == null)
		{
			return new JMAENCEEPJE(EFAOABPGIJN);
		}
		return GHIPDJJEIBM(EFAOABPGIJN);
	}
}
