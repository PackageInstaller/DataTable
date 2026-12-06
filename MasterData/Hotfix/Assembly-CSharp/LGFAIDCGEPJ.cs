using System.Collections.Generic;

public class LGFAIDCGEPJ
{
	private uint LMPNNOAMICJ;

	private PHGOLGFEFCH OHEANIJCCOK = new PHGOLGFEFCH();

	private List<uint> AKEAIBNBJGD;

	private List<uint> MHLCBJOLNPF;

	private List<uint> DMIMHJKDNBP;

	private Dictionary<uint, List<uint>> KJAPKMAHMNA;

	private List<uint> NPNFGGACMHN;

	private List<uint> IGLOLGIHOBE;

	private Dictionary<uint, List<uint>> OAINKLPLEPA;

	private List<uint> GMJOKPGHJOJ;

	private List<BAENDFGEOBE> DKBGMEPFKED;

	private List<uint> JBIHJNBHPOC;

	private List<uint> OEBACMNHGAP;

	private Dictionary<uint, string> CHIKHNHIJMK;

	private Dictionary<uint, List<uint>> FHICDOINHCK;

	public PHGOLGFEFCH EGLPDPCLLEL => OHEANIJCCOK;

	public List<uint> FKPHDNCIFLB()
	{
		if (GMJOKPGHJOJ == null)
		{
			GMJOKPGHJOJ = new List<uint>(8);
			LKPKEOCIFAI.EHLOAOPJPAI.ForcePreLoadAll();
			foreach (KEPPEMGMLGD item in LKPKEOCIFAI.EHLOAOPJPAI.GetList())
			{
				if (item.NLNIODAMACF == OHEANIJCCOK.KLBPMFNKIEI && item.PABLGKGCLAJ != 0)
				{
					GMJOKPGHJOJ.Add(item.EAHLKOBOILN);
				}
			}
			GMJOKPGHJOJ.Sort();
		}
		return GMJOKPGHJOJ;
	}

	public static FOLFBBEPBIF ELIIFDALLGL(uint GLMHFKJLMDP, uint DONIJOKCEHD)
	{
		foreach (uint item in LKPKEOCIFAI.KNGGGDIJIIM.GetDataById(GLMHFKJLMDP).BJHIGAPDGBP)
		{
			FOLFBBEPBIF dataById = LKPKEOCIFAI.EFOMMLFLOOD.GetDataById(item);
			if (dataById.NLNIODAMACF == DONIJOKCEHD)
			{
				return dataById;
			}
		}
		return null;
	}

	public void NIJCKENBIHJ()
	{
		AKHKKBIJPHL();
		KIBBGCEKDJE();
		OMLOJKPHMIL();
		DCGNKAJGPGM();
		NPLLEBAKLNO();
		FCCCPGJJJEO();
	}

	public List<BAENDFGEOBE> AOHKGJJBKGN()
	{
		if (DKBGMEPFKED == null)
		{
			DKBGMEPFKED = new List<BAENDFGEOBE>(32);
			LKPKEOCIFAI.IKOKJHNOOHM.ForcePreLoadAll();
			foreach (BAENDFGEOBE item in LKPKEOCIFAI.IKOKJHNOOHM.GetList())
			{
				if (item.OCEIMFDPMDO == LMPNNOAMICJ)
				{
					DKBGMEPFKED.Add(item);
				}
			}
			DKBGMEPFKED.Sort((BAENDFGEOBE a, BAENDFGEOBE b) => a.JJDBINEHHEK.CompareTo(b.JJDBINEHHEK));
		}
		return DKBGMEPFKED;
	}

	private void FKMBIDEEHOA()
	{
		AKEAIBNBJGD = new List<uint>(10);
		LKPKEOCIFAI.JFAJFNOCONN.ForcePreLoadAll();
		List<EBKDDIEBKNH> list = LKPKEOCIFAI.JFAJFNOCONN.GetList();
		list.Sort((EBKDDIEBKNH a, EBKDDIEBKNH b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (EBKDDIEBKNH item in list)
		{
			if (item.CPPLAIDBBMB == OHEANIJCCOK.CPPLAIDBBMB)
			{
				AKEAIBNBJGD.Add(item.IHCHOJFOAAJ);
			}
		}
		MHLCBJOLNPF = new List<uint>(10);
		KJAPKMAHMNA = new Dictionary<uint, List<uint>>(10);
		LKPKEOCIFAI.DACEGIKHFLO.ForcePreLoadAll();
		List<PNLFMPHBADK> list2 = LKPKEOCIFAI.DACEGIKHFLO.GetList();
		list2.Sort((PNLFMPHBADK a, PNLFMPHBADK b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (PNLFMPHBADK item2 in list2)
		{
			MHLCBJOLNPF.Add(item2.IHCHOJFOAAJ);
			KJAPKMAHMNA.Add(item2.BJHIGAPDGBP, new List<uint>(16));
		}
		DMIMHJKDNBP = new List<uint>(32);
		LKPKEOCIFAI.MLIHMGHKANI.ForcePreLoadAll();
		foreach (CFDCFBABLGI item3 in LKPKEOCIFAI.MLIHMGHKANI.GetList())
		{
			if (item3.NLNIODAMACF == OHEANIJCCOK.PJKOJDMKMKK)
			{
				DMIMHJKDNBP.Add(item3.IHCHOJFOAAJ);
				CFDCFBABLGI dataById = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(item3.IHCHOJFOAAJ);
				if (KJAPKMAHMNA.TryGetValue(dataById.ICLJHEGOPKG, out var value))
				{
					value.Add(item3.IHCHOJFOAAJ);
				}
			}
		}
		DMIMHJKDNBP.Sort();
		foreach (List<uint> value2 in KJAPKMAHMNA.Values)
		{
			value2.Sort((uint a, uint b) =>
			{
				CFDCFBABLGI dataById2 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(a);
				CFDCFBABLGI dataById3 = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(b);
				int num = -dataById2.LLHOLOLDGHL.CompareTo(dataById3.LLHOLOLDGHL);
				return (num != 0) ? num : a.CompareTo(b);
			});
		}
	}

	public string[] HAFHJKGEDBP(uint IHCHOJFOAAJ)
	{
		PBBGADFCONH dataById = LKPKEOCIFAI.IOMDLLBEILD.GetDataById(IHCHOJFOAAJ);
		string[] array = new string[dataById.BFMLOLHOLPC.Count];
		for (int i = 0; i < array.Length; i++)
		{
			if (LKPKEOCIFAI.LIHJCAMGELB.GetDataById(dataById.BFMLOLHOLPC[i]) == null)
			{
				array[i] = HOMJKCMHFCE.OEFJKLGKDEC((int)dataById.BFMLOLHOLPC[i]);
				continue;
			}
			string text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.BFMLOLHOLPC[i]);
			array[i] = text;
		}
		return array;
	}

	private void KIJPGHMLLAN()
	{
		NPNFGGACMHN = new List<uint>(32);
		LKPKEOCIFAI.ANMIEKDMOJP.ForcePreLoadAll();
		foreach (OKIMLLFDIBM item in LKPKEOCIFAI.ANMIEKDMOJP.GetList())
		{
			if (item.NLNIODAMACF == OHEANIJCCOK.IDBDNHOKNHJ)
			{
				NPNFGGACMHN.Add(item.IHCHOJFOAAJ);
			}
		}
	}

	private void DDBMDLLONNO()
	{
		IGLOLGIHOBE = new List<uint>(4);
		foreach (NKBILMBBIKL item in LKPKEOCIFAI.DGNPEIAHDAM.GetList())
		{
			if (item.OCEIMFDPMDO == OHEANIJCCOK.OECEECCBCHC)
			{
				IGLOLGIHOBE.Add(item.IHCHOJFOAAJ);
			}
		}
		IGLOLGIHOBE.Sort();
		OAINKLPLEPA = new Dictionary<uint, List<uint>>(IGLOLGIHOBE.Count);
		LKPKEOCIFAI.JNANPEKCPJA.ForcePreLoadAll();
		foreach (CIIGDPDNAJC item2 in LKPKEOCIFAI.JNANPEKCPJA.GetList())
		{
			if (item2.NLNIODAMACF == OHEANIJCCOK.OECEECCBCHC)
			{
				if (!OAINKLPLEPA.TryGetValue(item2.DEGOMGHBKDB, out var value))
				{
					value = new List<uint>();
					OAINKLPLEPA.Add(item2.DEGOMGHBKDB, value);
				}
				value.Add(item2.IHCHOJFOAAJ);
			}
		}
		foreach (List<uint> value2 in OAINKLPLEPA.Values)
		{
			value2.Sort();
		}
	}

	public void NOFGECIHNJN(uint CIKJEHLNBCI)
	{
		if (LMPNNOAMICJ != CIKJEHLNBCI)
		{
			LMPNNOAMICJ = CIKJEHLNBCI;
			OHEANIJCCOK = LKPKEOCIFAI.DFFPLONAOGH.GetDataById(LMPNNOAMICJ);
			NIJCKENBIHJ();
		}
	}

	public List<uint> NLOJCNMEIKJ()
	{
		if (IGLOLGIHOBE == null)
		{
			DDBMDLLONNO();
		}
		return IGLOLGIHOBE;
	}

	public static (string name, string des, string icon) EAOFFIFFGIE(EBKDDIEBKNH LNGOOLDOFDF, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= LNGOOLDOFDF.CKPFBPADCPB.Count)
		{
			return (name: string.Empty, des: string.Empty, icon: string.Empty);
		}
		uint num = LNGOOLDOFDF.CKPFBPADCPB[JFDBEBMJNEE];
		MDIKHLFAAKO dataById = LKPKEOCIFAI.LJLJFBODFMH.GetDataById(num);
		string item = string.Empty;
		if (dataById != null)
		{
			item = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
		}
		return (name: dataById.AGOLOFCLHML.EFBNCCHMFCE, des: item, icon: dataById.HJANMMINPGN);
	}

	public string HKNGPGCCDAN()
	{
		return OHEANIJCCOK?.FGEANDDHBBM?.EFBNCCHMFCE;
	}

	public List<uint> LCLLNMKHOKJ()
	{
		if (JBIHJNBHPOC == null)
		{
			KMFBDJBBFBE();
		}
		return JBIHJNBHPOC;
	}

	public List<uint> OHGKHOBNHHH(uint IHCHOJFOAAJ)
	{
		if (KJAPKMAHMNA == null)
		{
			FKMBIDEEHOA();
		}
		if (IHCHOJFOAAJ == 0)
		{
			return DMIMHJKDNBP;
		}
		if (KJAPKMAHMNA.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return new List<uint>();
	}

	private void KMFBDJBBFBE()
	{
		if (JBIHJNBHPOC == null)
		{
			JBIHJNBHPOC = new List<uint>(5);
			foreach (MJABPNIMNFJ item in LKPKEOCIFAI.MCKOANPMAPJ.GetList())
			{
				if (item.OCEIMFDPMDO == OHEANIJCCOK.IHCHOJFOAAJ)
				{
					JBIHJNBHPOC.Add(item.IHCHOJFOAAJ);
				}
			}
			JBIHJNBHPOC.Sort();
		}
		if (OEBACMNHGAP != null)
		{
			return;
		}
		OEBACMNHGAP = new List<uint>(2);
		CHIKHNHIJMK = new Dictionary<uint, string>(2);
		FHICDOINHCK = new Dictionary<uint, List<uint>>(2);
		LKPKEOCIFAI.IOMDLLBEILD.ForcePreLoadAll();
		foreach (PBBGADFCONH item2 in LKPKEOCIFAI.IOMDLLBEILD.GetList())
		{
			if (item2.NLNIODAMACF == OHEANIJCCOK.ONEMEAJNAKC)
			{
				if (!OEBACMNHGAP.Contains(item2.LKKDKMMMOKM))
				{
					OEBACMNHGAP.Add(item2.LKKDKMMMOKM);
					CHIKHNHIJMK.Add(item2.LKKDKMMMOKM, JPKBLHJDOAI.MEKONCAOKFG(item2.LOLMNEAPMIO));
				}
				if (!FHICDOINHCK.TryGetValue(item2.LKKDKMMMOKM, out var value))
				{
					value = new List<uint>(5);
					FHICDOINHCK.Add(item2.LKKDKMMMOKM, value);
				}
				if (!value.Contains(item2.IHCHOJFOAAJ))
				{
					value.Add(item2.IHCHOJFOAAJ);
				}
			}
		}
		OEBACMNHGAP.Sort();
		foreach (List<uint> value2 in FHICDOINHCK.Values)
		{
			value2.Sort();
		}
	}

	public string GNMMJGGLCFF()
	{
		return LKPKEOCIFAI.FOCPJFFIMGC.GetDataById(LMPNNOAMICJ)?.BFMLOLHOLPC.EFBNCCHMFCE;
	}

	public static (string name, string des, string icon) OPGGAPLPMAL(EBKDDIEBKNH LNGOOLDOFDF, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= LNGOOLDOFDF.IFBNAPHAPGF.Count)
		{
			return (name: string.Empty, des: string.Empty, icon: string.Empty);
		}
		uint num = LNGOOLDOFDF.IFBNAPHAPGF[JFDBEBMJNEE];
		EABPAPMLFGM dataById = LKPKEOCIFAI.EDGEGNJIANJ.GetDataById(num);
		string item = string.Empty;
		if (dataById != null)
		{
			item = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
		}
		return (name: dataById.CMJIPALNOJH.EFBNCCHMFCE, des: item, icon: dataById.HJANMMINPGN);
	}

	public List<uint> JHPMNKPCFOM()
	{
		if (NPNFGGACMHN == null)
		{
			KIJPGHMLLAN();
		}
		return NPNFGGACMHN;
	}

	public uint IBDPDPOHGDH(uint PAPJDGEPNMB, int JFDBEBMJNEE)
	{
		if (FHICDOINHCK == null)
		{
			KMFBDJBBFBE();
		}
		if (FHICDOINHCK.TryGetValue(PAPJDGEPNMB, out var value) && JFDBEBMJNEE > -1 && JFDBEBMJNEE < value.Count)
		{
			return value.get_Item(JFDBEBMJNEE);
		}
		return 0u;
	}

	public string ACNCMCEPIAI(uint IHCHOJFOAAJ)
	{
		string text = "";
		foreach (uint item in LKPKEOCIFAI.IOMDLLBEILD.GetDataById(IHCHOJFOAAJ).BFMLOLHOLPC)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += "\n";
			}
			text += HOMJKCMHFCE.OEFJKLGKDEC((int)item);
		}
		return text;
	}

	private void AKHKKBIJPHL()
	{
		if (DKBGMEPFKED != null)
		{
			DKBGMEPFKED.Clear();
		}
		DKBGMEPFKED = null;
	}

	public string OJEPPHJHBAF(uint PAPJDGEPNMB)
	{
		if (CHIKHNHIJMK == null)
		{
			KMFBDJBBFBE();
		}
		if (CHIKHNHIJMK.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return "undefined";
	}

	public List<uint> DEMMLIOOLNA(uint KPGMDJHGADN)
	{
		if (OAINKLPLEPA == null)
		{
			DDBMDLLONNO();
		}
		if (OAINKLPLEPA.TryGetValue(KPGMDJHGADN, out var value))
		{
			return value;
		}
		return null;
	}

	public List<uint> PLAABCJAGAK()
	{
		if (AKEAIBNBJGD == null)
		{
			FKMBIDEEHOA();
		}
		return AKEAIBNBJGD;
	}

	public List<uint> KCFJGOGNLNM(uint PAPJDGEPNMB)
	{
		if (FHICDOINHCK == null)
		{
			KMFBDJBBFBE();
		}
		if (FHICDOINHCK.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	public static BPIILPDNIFM OGFHIEKPOKI(uint GLMHFKJLMDP, uint KFAEKJJCGKP)
	{
		KMMGNENGJEB dataById = LKPKEOCIFAI.GCAIBCEOGFC.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			BPIILPDNIFM dataById2 = LKPKEOCIFAI.PNICHOAHOLF.GetDataById(num, ignoreEmpty: true);
			if (dataById2.MFEDIPDEJIO == KFAEKJJCGKP)
			{
				return dataById2;
			}
		}
		return null;
	}

	public List<uint> ICMLAKOGHJF()
	{
		if (MHLCBJOLNPF == null)
		{
			FKMBIDEEHOA();
		}
		return MHLCBJOLNPF;
	}

	private void FCCCPGJJJEO()
	{
		if (GMJOKPGHJOJ != null)
		{
			GMJOKPGHJOJ.Clear();
		}
		GMJOKPGHJOJ = null;
	}

	private void NPLLEBAKLNO()
	{
		if (IGLOLGIHOBE != null)
		{
			IGLOLGIHOBE.Clear();
		}
		IGLOLGIHOBE = null;
		if (OAINKLPLEPA != null)
		{
			OAINKLPLEPA.Clear();
		}
		OAINKLPLEPA = null;
	}

	private void DCGNKAJGPGM()
	{
		if (NPNFGGACMHN != null)
		{
			NPNFGGACMHN.Clear();
		}
		NPNFGGACMHN = null;
	}

	private void OMLOJKPHMIL()
	{
		if (AKEAIBNBJGD != null)
		{
			AKEAIBNBJGD.Clear();
		}
		AKEAIBNBJGD = null;
		if (DMIMHJKDNBP != null)
		{
			DMIMHJKDNBP.Clear();
		}
		DMIMHJKDNBP = null;
		if (KJAPKMAHMNA != null)
		{
			KJAPKMAHMNA.Clear();
		}
		KJAPKMAHMNA = null;
	}

	public List<uint> KJPMIIFBDKC()
	{
		if (DMIMHJKDNBP == null)
		{
			FKMBIDEEHOA();
		}
		return DMIMHJKDNBP;
	}

	public List<uint> EJMNFPHKEHM()
	{
		if (OEBACMNHGAP == null)
		{
			KMFBDJBBFBE();
		}
		return OEBACMNHGAP;
	}

	private void KIBBGCEKDJE()
	{
		if (JBIHJNBHPOC != null)
		{
			JBIHJNBHPOC.Clear();
		}
		JBIHJNBHPOC = null;
		if (OEBACMNHGAP != null)
		{
			OEBACMNHGAP.Clear();
		}
		OEBACMNHGAP = null;
		if (CHIKHNHIJMK != null)
		{
			CHIKHNHIJMK.Clear();
		}
		CHIKHNHIJMK = null;
		if (FHICDOINHCK != null)
		{
			FHICDOINHCK.Clear();
		}
		FHICDOINHCK = null;
	}
}
