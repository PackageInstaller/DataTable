using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;

public class NFFFEMMBPKK : NNADPDJJFJG
{
	private List<MBCIDHLGJAD> EKJBFIPKFGP = new List<MBCIDHLGJAD>();

	public const string LNIONPPPHPN = "Param";

	private const string AOKICEEGEHP = "(.+)\\[(.+)\\]\\.(.+)";

	private static readonly Regex GGJPICPKMNE = new Regex("(.+)\\[(.+)\\]\\.(.+)", RegexOptions.IgnorePatternWhitespace);

	[CompilerGenerated]
	private bool DPEACIKBADA__BackingField;

	private Dictionary<string, JICJLMCKKHO> PDMKPHNEBHC = new Dictionary<string, JICJLMCKKHO>();

	[CompilerGenerated]
	private bool GPEFBEHMPML__BackingField;

	[CompilerGenerated]
	private NFFFEMMBPKK KBPKODOLPPH__BackingField;

	public List<MBCIDHLGJAD> CLBEPHNHPGJ => EKJBFIPKFGP;

	public bool HPIFEMHEEMJ
	{
		[CompilerGenerated]
		get
		{
			return DPEACIKBADA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DPEACIKBADA__BackingField = value;
		}
	}

	public Dictionary<string, JICJLMCKKHO> JIFBFMJFIMP => PDMKPHNEBHC;

	public bool IGFFFALGBAD
	{
		[CompilerGenerated]
		get
		{
			return GPEFBEHMPML__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GPEFBEHMPML__BackingField = value;
		}
	}

	public NFFFEMMBPKK PIBDPCCDLLL
	{
		[CompilerGenerated]
		get
		{
			return KBPKODOLPPH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KBPKODOLPPH__BackingField = value;
		}
	}

	public void KDMLDFGDNLJ(string JJHIEGJDPCP, object OHONBAIHFMB)
	{
		if (!FPMCBGFFOJO(JJHIEGJDPCP, OHONBAIHFMB))
		{
			Debug.LogError(JJHIEGJDPCP + " is not parameter name");
		}
	}

	public float KDIHNFANEPB(DPNANFLDBLE GOLBJICPKEE)
	{
		object obj = GOLBJICPKEE.OAMFMNKDBJJ(KBIKIOLOJDH, FPMCBGFFOJO);
		if (obj.GetType() == typeof(int))
		{
			return (int)obj;
		}
		if (obj.GetType() == typeof(float))
		{
			return (float)obj;
		}
		Debug.LogError("Float Cast error : " + GOLBJICPKEE.LDGIGHCJCIM);
		return 0f;
	}

	public DPNANFLDBLE KOKLOJFGFAG(string GOLBJICPKEE)
	{
		return new DPNANFLDBLE(GOLBJICPKEE, KBIKIOLOJDH, KCKJPBHJOKM, CKHIOBBFPFB: true);
	}

	public object BDIIOPBHDKP(DPNANFLDBLE GOLBJICPKEE)
	{
		return GOLBJICPKEE.OAMFMNKDBJJ(KBIKIOLOJDH, FPMCBGFFOJO);
	}

	public T KBIKIOLOJDH<T>(string JJHIEGJDPCP)
	{
		return (T)KBIKIOLOJDH(JJHIEGJDPCP);
	}

	public float JLKEJJIKGAA(string JJHIEGJDPCP)
	{
		return IGKPOHDPCOD(JJHIEGJDPCP)?.EJGKDHBPJHO ?? 0f;
	}

	public string NIEEDKIMHAH(string JJHIEGJDPCP)
	{
		EKPNAOEFING eKPNAOEFING = IGKPOHDPCOD(JJHIEGJDPCP);
		if (eKPNAOEFING == null)
		{
			return "";
		}
		return eKPNAOEFING.FEGBNMBHLLI;
	}

	public void AKPCMOFFHCM(string JJHIEGJDPCP, int IMBDBDFDNLH)
	{
		KDMLDFGDNLJ(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public void OBPOHJFBLHH(string JJHIEGJDPCP, string IMBDBDFDNLH)
	{
		KDMLDFGDNLJ(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	internal static bool LGLHDLKKNFD(string JJHIEGJDPCP, out string FCBNBPFOMHE, out string OBCLFKALAMC, out string LEOFNNBAMNP)
	{
		FCBNBPFOMHE = (OBCLFKALAMC = (LEOFNNBAMNP = ""));
		if (!JJHIEGJDPCP.Contains("["))
		{
			return false;
		}
		Match match = GGJPICPKMNE.Match(JJHIEGJDPCP);
		if (!match.Success)
		{
			return false;
		}
		FCBNBPFOMHE = match.Groups.get_Item(1).Value + "{}";
		OBCLFKALAMC = match.Groups.get_Item(2).Value;
		LEOFNNBAMNP = match.Groups.get_Item(3).Value;
		return true;
	}

	public DGAFJNFGKMO OMJCOOGGPJB()
	{
		if (!JIFBFMJFIMP.ContainsKey("Param"))
		{
			return null;
		}
		return JIFBFMJFIMP.get_Item("Param").DMKPMBCEMEA.get_Item("");
	}

	public bool OMLFMNLNOCD(DPNANFLDBLE GOLBJICPKEE)
	{
		bool result = GOLBJICPKEE.PAEELMDFNLF(KBIKIOLOJDH, FPMCBGFFOJO);
		if (!string.IsNullOrEmpty(GOLBJICPKEE.GNDKNKEGABP))
		{
			Debug.LogError(GOLBJICPKEE.GNDKNKEGABP);
		}
		return result;
	}

	public bool OMLFMNLNOCD(string GOLBJICPKEE)
	{
		return OMLFMNLNOCD(KOKLOJFGFAG(GOLBJICPKEE));
	}

	private bool POOBLDECIAJ(string JJHIEGJDPCP, object OHONBAIHFMB, out EKPNAOEFING DMLAAAJAFLL)
	{
		if (!BEFDNJPCLMB(JJHIEGJDPCP, out DMLAAAJAFLL))
		{
			return false;
		}
		if (DMLAAAJAFLL.HBPGGGBHOPK == EKPNAOEFING.AABMOFGOPFD.Const)
		{
			return false;
		}
		if ((DMLAAAJAFLL.NLCEOGLCJCH == EKPNAOEFING.PEEMNEMIEHK.Bool || OHONBAIHFMB is bool) && (DMLAAAJAFLL.NLCEOGLCJCH != EKPNAOEFING.PEEMNEMIEHK.Bool || !(OHONBAIHFMB is bool)))
		{
			return false;
		}
		if (OHONBAIHFMB is string && DMLAAAJAFLL.NLCEOGLCJCH != EKPNAOEFING.PEEMNEMIEHK.String)
		{
			return false;
		}
		if (DMLAAAJAFLL.NLCEOGLCJCH == EKPNAOEFING.PEEMNEMIEHK.String && OHONBAIHFMB is bool)
		{
			return false;
		}
		return true;
	}

	public object OMMFAHOALFH(string GOLBJICPKEE)
	{
		DPNANFLDBLE dPNANFLDBLE = BNFKMMNIIAL(GOLBJICPKEE);
		if (string.IsNullOrEmpty(dPNANFLDBLE.GNDKNKEGABP))
		{
			return dPNANFLDBLE.OAMFMNKDBJJ(KBIKIOLOJDH, KCKJPBHJOKM);
		}
		throw new Exception(dPNANFLDBLE.GNDKNKEGABP);
	}

	public DPNANFLDBLE BNFKMMNIIAL(string GOLBJICPKEE)
	{
		return new DPNANFLDBLE(GOLBJICPKEE, KBIKIOLOJDH, KCKJPBHJOKM);
	}

	public object KBIKIOLOJDH(string JJHIEGJDPCP)
	{
		if (HBCDDMPCHMC(JJHIEGJDPCP, out var OHONBAIHFMB))
		{
			return OHONBAIHFMB;
		}
		return null;
	}

	public int FFGDDDBJJNN(string JJHIEGJDPCP)
	{
		return IGKPOHDPCOD(JJHIEGJDPCP)?.MPLIAOHHMHE ?? 0;
	}

	public void OLHFDDNMNEA(string JJHIEGJDPCP, float IMBDBDFDNLH)
	{
		KDMLDFGDNLJ(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public bool KCKJPBHJOKM(string JJHIEGJDPCP, object OHONBAIHFMB)
	{
		EKPNAOEFING DMLAAAJAFLL;
		return POOBLDECIAJ(JJHIEGJDPCP, OHONBAIHFMB, out DMLAAAJAFLL);
	}

	public bool FPMCBGFFOJO(string JJHIEGJDPCP, object OHONBAIHFMB)
	{
		if (!POOBLDECIAJ(JJHIEGJDPCP, OHONBAIHFMB, out var DMLAAAJAFLL))
		{
			return false;
		}
		DMLAAAJAFLL.OKGDADKEBFL = OHONBAIHFMB;
		if (DMLAAAJAFLL.HBPGGGBHOPK == EKPNAOEFING.AABMOFGOPFD.System)
		{
			IGFFFALGBAD = true;
		}
		return true;
	}

	public bool CLJFHLOCNEA(string FCBNBPFOMHE, string OBCLFKALAMC, out DGAFJNFGKMO LMOPBMDPBPP)
	{
		LMOPBMDPBPP = null;
		if (!JIFBFMJFIMP.ContainsKey(FCBNBPFOMHE))
		{
			return false;
		}
		if (!JIFBFMJFIMP.get_Item(FCBNBPFOMHE).DMKPMBCEMEA.ContainsKey(OBCLFKALAMC))
		{
			return false;
		}
		LMOPBMDPBPP = JIFBFMJFIMP.get_Item(FCBNBPFOMHE).DMKPMBCEMEA.get_Item(OBCLFKALAMC);
		return true;
	}

	public int GFELDPHBBPK(DPNANFLDBLE GOLBJICPKEE)
	{
		object obj = GOLBJICPKEE.OAMFMNKDBJJ(KBIKIOLOJDH, FPMCBGFFOJO);
		if (obj.GetType() == typeof(int))
		{
			return (int)obj;
		}
		if (obj.GetType() == typeof(float))
		{
			return (int)(float)obj;
		}
		Debug.LogError("Int Cast error : " + GOLBJICPKEE.LDGIGHCJCIM);
		return 0;
	}

	internal void CLKDPAKHIJA(NFFFEMMBPKK IKFIGPANENK)
	{
		foreach (KeyValuePair<string, JICJLMCKKHO> item in IKFIGPANENK.JIFBFMJFIMP)
		{
			if (JIFBFMJFIMP.TryGetValue(item.Key, out var value))
			{
				value.CLKDPAKHIJA(item.Value);
			}
			else
			{
				Debug.LogError("Param: " + item.Key + "  is not found in default param");
			}
		}
	}

	public bool HBCDDMPCHMC(string JJHIEGJDPCP, out object OHONBAIHFMB)
	{
		if (BEFDNJPCLMB(JJHIEGJDPCP, out var DMLAAAJAFLL))
		{
			OHONBAIHFMB = DMLAAAJAFLL.OKGDADKEBFL;
			return true;
		}
		OHONBAIHFMB = null;
		return false;
	}

	public bool MCCOOJAEDHJ(string JJHIEGJDPCP)
	{
		return IGKPOHDPCOD(JJHIEGJDPCP)?.FHFMMCHILHP ?? false;
	}

	public void HFJJDPGAKAI(string JJHIEGJDPCP, bool IMBDBDFDNLH)
	{
		KDMLDFGDNLJ(JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public void KDMLDFGDNLJ<T>(string JJHIEGJDPCP, T IMBDBDFDNLH)
	{
		KDMLDFGDNLJ(JJHIEGJDPCP, (object)IMBDBDFDNLH);
	}

	private bool BEFDNJPCLMB(string JJHIEGJDPCP, out EKPNAOEFING DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (!LGLHDLKKNFD(JJHIEGJDPCP, out var FCBNBPFOMHE, out var OBCLFKALAMC, out var LEOFNNBAMNP))
		{
			return OMJCOOGGPJB()?.DMKPMBCEMEA.TryGetValue(JJHIEGJDPCP, out DMLAAAJAFLL) ?? false;
		}
		if (!CLJFHLOCNEA(FCBNBPFOMHE, OBCLFKALAMC, out var LMOPBMDPBPP))
		{
			return false;
		}
		return LMOPBMDPBPP.DMKPMBCEMEA.TryGetValue(LEOFNNBAMNP, out DMLAAAJAFLL);
	}

	private EKPNAOEFING IGKPOHDPCOD(string JJHIEGJDPCP)
	{
		if (!BEFDNJPCLMB(JJHIEGJDPCP, out var DMLAAAJAFLL))
		{
			Debug.LogErrorFormat("{0} is not found in parameter", JJHIEGJDPCP);
			return null;
		}
		return DMLAAAJAFLL;
	}

	public void ODAKJPBHIDJ(NFFFEMMBPKK IKFIGPANENK)
	{
		PIBDPCCDLLL = IKFIGPANENK;
		JIFBFMJFIMP.Clear();
		foreach (KeyValuePair<string, JICJLMCKKHO> item in IKFIGPANENK.JIFBFMJFIMP)
		{
			JIFBFMJFIMP.Add(item.Key, item.Value.MIAONEDPMMA());
		}
		HPIFEMHEEMJ = true;
	}
}
