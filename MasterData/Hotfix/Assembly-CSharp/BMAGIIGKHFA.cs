using System.Collections.Generic;
using UnityEngine;

internal static class BMAGIIGKHFA
{
	private const string LAPKLHFDPJA = "{0} <color=#{1}>{2}</color>";

	private const string CGJGCCDJDLP = "{0} <color=#{1}>{2}</color>";

	private const string BJBBKMIGJCG = "<color=#{0}>{1}</color>";

	private const string BFCBGHLKDGJ = "<color=#{0}>{1}</color>";

	private const string HIOELAAPKGL = "21d65cff";

	private const string CPBPGPCJPIH = "eb3a3aff";

	private const string FDNHILMCMML = "<color=#{0}>{1}</color>{2}";

	private static readonly Dictionary<uint, int> LCGHGOKHGKB = new Dictionary<uint, int>();

	private static readonly Dictionary<uint, int> LEKMOECGFAO = new Dictionary<uint, int>();

	private static readonly List<IDFCKGJCCBC> MEDOEBOKODF = new List<IDFCKGJCCBC>();

	private static readonly Dictionary<uint, uint> LHJFJJKDPHO = new Dictionary<uint, uint>();

	private static readonly Dictionary<uint, uint> AAHAGHLNIEE = new Dictionary<uint, uint>();

	private static HashSet<(bool, uint, uint)> OLKPLGCIEFG = new HashSet<(bool, uint, uint)>();

	private static void HHKPAAKHIHO(uint GLMHFKJLMDP)
	{
		foreach (KeyValuePair<uint, int> item in LEKMOECGFAO)
		{
			LCGHGOKHGKB.TryGetValue(item.Key, out var value);
			HNJKFOPBOOI(item.Key, item.Value - value, GLMHFKJLMDP);
		}
		foreach (KeyValuePair<uint, int> item2 in LCGHGOKHGKB)
		{
			if (!LEKMOECGFAO.ContainsKey(item2.Key))
			{
				HNJKFOPBOOI(item2.Key, -item2.Value, GLMHFKJLMDP);
			}
		}
	}

	private static void KPCBIGPMEIM(Dictionary<uint, uint> PECHCGIGDGI, uint NDJODELPCEN, uint HIDMJEDMHOP)
	{
		if (NDJODELPCEN != 0 && !PECHCGIGDGI.ContainsKey(NDJODELPCEN))
		{
			PECHCGIGDGI.set_Item(NDJODELPCEN, HIDMJEDMHOP);
		}
	}

	private static List<IDFCKGJCCBC> MLLHBGLBLNK(uint GLMHFKJLMDP)
	{
		MEDOEBOKODF.Clear();
		HHKPAAKHIHO(GLMHFKJLMDP);
		bool flag = MEDOEBOKODF.Count > 0;
		EACMNNMMDBA(GLMHFKJLMDP);
		if (!flag)
		{
			MEDOEBOKODF.Add(new IDFCKGJCCBC
			{
				ENMNKBIPHDM = HOMJKCMHFCE.OEFJKLGKDEC(2002059)
			});
		}
		return new List<IDFCKGJCCBC>(MEDOEBOKODF);
	}

	private static void AOBDHECIBPO(FGIOKKHPEEG PICBEFOMNIB, Dictionary<uint, int> DCIAPEFGHDL, Dictionary<uint, uint> PECHCGIGDGI)
	{
		foreach (NECLILPFLMN item in PICBEFOMNIB.CGEIPFNNNGC)
		{
			HIHIFAFGBPG hIHIFAFGBPG = item.HLBEMDFFEFE;
			if (!hIHIFAFGBPG.AFFJPPPMDLD)
			{
				continue;
			}
			CLCJGFIDCEL dataById = LKPKEOCIFAI.HAKGEHAHPBD.GetDataById(hIHIFAFGBPG.KOKKEMABOMA, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			PGOLDNFIFIP(LKPKEOCIFAI.FIDKHGMPMFN.GetDataById(dataById.NCOHJEOJKMJ, ignoreEmpty: true)?.NOMENHIKNNL, DCIAPEFGHDL);
			foreach (BCHKHEDFKBF item2 in AEMEKFMHGBC.JLMICOGNMBA(hIHIFAFGBPG.BICJJKIHNMA))
			{
				DCIAPEFGHDL.TryGetValue(item2.KDJCJGALJNF, out var value);
				DCIAPEFGHDL.set_Item(item2.KDJCJGALJNF, value + item2.EDBCMBNFHAN);
			}
			if (dataById.JECGNLBOHDK == null)
			{
				continue;
			}
			foreach (uint item3 in dataById.JECGNLBOHDK)
			{
				KPCBIGPMEIM(PECHCGIGDGI, item3, hIHIFAFGBPG.KOKKEMABOMA);
			}
		}
	}

	private static void EACMNNMMDBA(uint GLMHFKJLMDP)
	{
		OLKPLGCIEFG.Clear();
		foreach (KeyValuePair<uint, uint> item in AAHAGHLNIEE)
		{
			if (!LHJFJJKDPHO.ContainsKey(item.Key))
			{
				OLKPLGCIEFG.Add((true, item.Value, GLMHFKJLMDP));
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in LHJFJJKDPHO)
		{
			if (!AAHAGHLNIEE.ContainsKey(item2.Key))
			{
				OLKPLGCIEFG.Add((false, item2.Value, GLMHFKJLMDP));
			}
		}
		foreach (var item3 in OLKPLGCIEFG)
		{
			NJDMCELNLDN(item3.Item1, item3.Item2, item3.Item3);
		}
	}

	public static List<IDFCKGJCCBC> AINJOJFPFIP(HIHIFAFGBPG FJCFFBEJDFK, HIHIFAFGBPG NDAPCHJMBGA)
	{
		if (!GNLFONGCAGI(FJCFFBEJDFK, NDAPCHJMBGA))
		{
			return null;
		}
		DADLEOFJACD();
		HAMCJPBADPC(FJCFFBEJDFK, LCGHGOKHGKB, LHJFJJKDPHO);
		HAMCJPBADPC(NDAPCHJMBGA, LEKMOECGFAO, AAHAGHLNIEE);
		ADDKCEMIDCF(FJCFFBEJDFK, LCGHGOKHGKB);
		ADDKCEMIDCF(NDAPCHJMBGA, LEKMOECGFAO);
		return MLLHBGLBLNK(0u);
	}

	private static void DPGPBEPEKIB(HIHIFAFGBPG OIAPNLFMIFI, Dictionary<uint, int> DCIAPEFGHDL, Dictionary<uint, uint> PECHCGIGDGI)
	{
		if (OIAPNLFMIFI.AFFJPPPMDLD && OIAPNLFMIFI.KOKKEMABOMA != 0)
		{
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(OIAPNLFMIFI.KOKKEMABOMA);
			if (dataById != null)
			{
				PGOLDNFIFIP(LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.CBFPNKJJKLB)?.NOMENHIKNNL, DCIAPEFGHDL);
				KPCBIGPMEIM(PECHCGIGDGI, dataById.KCHBNAKPMJI, OIAPNLFMIFI.KOKKEMABOMA);
			}
		}
	}

	private static void HNJKFOPBOOI(uint KJIHJJBIAOP, int LNMBPJHDCHD, uint GLMHFKJLMDP)
	{
		if (LNMBPJHDCHD == 0)
		{
			return;
		}
		HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(KJIHJJBIAOP);
		if (dataById == null || MHJIIPMGNOD.BLIHCIBNHFD(dataById, LNMBPJHDCHD))
		{
			string arg = dataById?.NALBOGJHKLA?.EFBNCCHMFCE ?? EBKIANCIKLJ.GMBACJEEACH(2001013, KJIHJJBIAOP);
			string text = ((LNMBPJHDCHD > 0) ? "21d65cff" : "eb3a3aff");
			if (dataById != null && dataById.GJPOLHLNGLC)
			{
				text = ((LNMBPJHDCHD > 0) ? "eb3a3aff" : "21d65cff");
			}
			string arg2 = MHJIIPMGNOD.CBLFCCPEIII((KPNIDJECOML)KJIHJJBIAOP, LNMBPJHDCHD);
			string fCMKJABEDAA = ((LNMBPJHDCHD > 0) ? $"{arg} <color=#{text}>{arg2}</color>" : $"{arg} <color=#{text}>{arg2}</color>");
			fCMKJABEDAA = MCIBIGFCAIP(GLMHFKJLMDP, fCMKJABEDAA);
			MEDOEBOKODF.Add(new IDFCKGJCCBC
			{
				ENMNKBIPHDM = fCMKJABEDAA,
				CKLEOGKLDFC = (text == "eb3a3aff"),
				ODHPGJCLDJN = (text == "21d65cff")
			});
		}
	}

	private static void PGOLDNFIFIP(BNCGODHBJKK MBHMHPGJACG, Dictionary<uint, int> DCIAPEFGHDL)
	{
		if (MBHMHPGJACG != null)
		{
			int num = Mathf.Min(MBHMHPGJACG.OMLJOLDNBOE.Count, MBHMHPGJACG.DNKINNAGKKE.Count);
			for (int i = 0; i < num; i++)
			{
				uint key = (uint)MBHMHPGJACG.OMLJOLDNBOE[i];
				DCIAPEFGHDL.TryGetValue(key, out var value);
				DCIAPEFGHDL.set_Item(key, value + MBHMHPGJACG.DNKINNAGKKE[i]);
			}
		}
	}

	private static void NJDMCELNLDN(bool CLLPKJLELLP, uint HIDMJEDMHOP, uint GLMHFKJLMDP)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(HIDMJEDMHOP);
		string text = oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE;
		if (!string.IsNullOrEmpty(text))
		{
			GJJPCOCCAGC dataById = LKPKEOCIFAI.AIMHKGACEAG.GetDataById(oIJFLKHENML.LLHOLOLDGHL);
			string format = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015001), "<color=#{0}>{1}</color>");
			string format2 = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2015002), "<color=#{0}>{1}</color>");
			string fCMKJABEDAA = (CLLPKJLELLP ? string.Format(format, dataById.MPHOLGDFEIP, text) : string.Format(format2, dataById.MPHOLGDFEIP, text));
			fCMKJABEDAA = MCIBIGFCAIP(GLMHFKJLMDP, fCMKJABEDAA);
			MEDOEBOKODF.Add(new IDFCKGJCCBC
			{
				ENMNKBIPHDM = fCMKJABEDAA
			});
		}
	}

	public static List<IDFCKGJCCBC> ADGJMFHKIGO(uint GLMHFKJLMDP, HIHIFAFGBPG FJCFFBEJDFK, HIHIFAFGBPG NDAPCHJMBGA)
	{
		if (!GNLFONGCAGI(FJCFFBEJDFK, NDAPCHJMBGA))
		{
			return null;
		}
		DADLEOFJACD();
		DPGPBEPEKIB(FJCFFBEJDFK, LCGHGOKHGKB, LHJFJJKDPHO);
		DPGPBEPEKIB(NDAPCHJMBGA, LEKMOECGFAO, AAHAGHLNIEE);
		ADDKCEMIDCF(FJCFFBEJDFK, LCGHGOKHGKB);
		ADDKCEMIDCF(NDAPCHJMBGA, LEKMOECGFAO);
		return MLLHBGLBLNK(GLMHFKJLMDP);
	}

	private static bool GNLFONGCAGI(HIHIFAFGBPG FJCFFBEJDFK, HIHIFAFGBPG NDAPCHJMBGA)
	{
		if (FJCFFBEJDFK.FJLPDJOIEAI == NDAPCHJMBGA.FJLPDJOIEAI && FJCFFBEJDFK.KOKKEMABOMA == NDAPCHJMBGA.KOKKEMABOMA)
		{
			return FJCFFBEJDFK.MLMJINPDLGI != NDAPCHJMBGA.MLMJINPDLGI;
		}
		return true;
	}

	private static void DADLEOFJACD()
	{
		LCGHGOKHGKB.Clear();
		LEKMOECGFAO.Clear();
		LHJFJJKDPHO.Clear();
		AAHAGHLNIEE.Clear();
	}

	public static List<IDFCKGJCCBC> IPLGBJKCBNJ(FGIOKKHPEEG GODNGFGHEEI, FGIOKKHPEEG JDOIPGEIBFH)
	{
		if (GODNGFGHEEI == null || JDOIPGEIBFH == null || GODNGFGHEEI.OMPKIALFHKL != JDOIPGEIBFH.OMPKIALFHKL || GODNGFGHEEI.PPPBHNNFAHA != JDOIPGEIBFH.PPPBHNNFAHA)
		{
			return null;
		}
		bool flag = false;
		foreach (NECLILPFLMN item in JDOIPGEIBFH.CGEIPFNNNGC)
		{
			if (!GODNGFGHEEI.NGHAKBKGOLE(item.MHKODMDMAPH, out var MJCKAFAFJCH) || GNLFONGCAGI(MJCKAFAFJCH.HLBEMDFFEFE, item.HLBEMDFFEFE) || MJCKAFAFJCH.HLBEMDFFEFE.BICJJKIHNMA != item.HLBEMDFFEFE.BICJJKIHNMA)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return null;
		}
		DADLEOFJACD();
		AOBDHECIBPO(GODNGFGHEEI, LCGHGOKHGKB, LHJFJJKDPHO);
		AOBDHECIBPO(JDOIPGEIBFH, LEKMOECGFAO, AAHAGHLNIEE);
		return MLLHBGLBLNK(JDOIPGEIBFH.OMPKIALFHKL);
	}

	private static void ADDKCEMIDCF(HIHIFAFGBPG OIAPNLFMIFI, Dictionary<uint, int> DCIAPEFGHDL)
	{
		if (!OIAPNLFMIFI.AFFJPPPMDLD || DCIAPEFGHDL.Count == 0)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = AHMHPBHMAMM.JNFBBIDJHHI(OIAPNLFMIFI);
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			if (DCIAPEFGHDL.TryGetValue(item.Key, out var value))
			{
				DCIAPEFGHDL.set_Item(item.Key, AHMHPBHMAMM.JGKMGDHCKBG(value, item.Key, dictionary));
			}
		}
	}

	private static void HAMCJPBADPC(HIHIFAFGBPG OIAPNLFMIFI, Dictionary<uint, int> DCIAPEFGHDL, Dictionary<uint, uint> PECHCGIGDGI)
	{
		if (!OIAPNLFMIFI.AFFJPPPMDLD || OIAPNLFMIFI.KOKKEMABOMA == 0)
		{
			return;
		}
		KNAOGKHFFAI dataById = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(OIAPNLFMIFI.KOKKEMABOMA);
		if (dataById == null)
		{
			return;
		}
		PGOLDNFIFIP(LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById.CBFPNKJJKLB)?.NOMENHIKNNL, DCIAPEFGHDL);
		KPCBIGPMEIM(PECHCGIGDGI, dataById.KCHBNAKPMJI, OIAPNLFMIFI.KOKKEMABOMA);
		uint num = OIAPNLFMIFI.MLMJINPDLGI;
		if (num == 0 || !AKDFOIBPNNM.HAPILNAONJG(num, out var BLDFOABBNLO))
		{
			return;
		}
		PGOLDNFIFIP(LKPKEOCIFAI.BKLMFAHACEH.GetDataById(BLDFOABBNLO.FMJHIGHOPMK)?.NOMENHIKNNL, DCIAPEFGHDL);
		if (BLDFOABBNLO.GGPDMOCONEJ == null)
		{
			return;
		}
		foreach (uint item in BLDFOABBNLO.GGPDMOCONEJ)
		{
			KPCBIGPMEIM(PECHCGIGDGI, item, num);
		}
	}

	private static string MCIBIGFCAIP(uint GLMHFKJLMDP, string FCMKJABEDAA)
	{
		if (GLMHFKJLMDP == 0)
		{
			return FCMKJABEDAA;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		string text = dataById?.LOFOELMBDBM?.EFBNCCHMFCE;
		if (string.IsNullOrEmpty(text))
		{
			return FCMKJABEDAA;
		}
		string arg = ColorUtility.ToHtmlStringRGBA(APCFNMEIDEM.ONJGAEDNGAH(dataById.LLHOLOLDGHL));
		return $"<color=#{arg}>{text}</color>{FCMKJABEDAA}";
	}
}
