using System;
using System.Collections.Generic;

public class KGDNAADPKFC : NDEKIOLBBKN
{
	public const string ACCEMEDMAAI = "sound";

	public const string DEINGCMFBCH = "speed";

	public const string FNDFFOCEIEK = "u";

	public static Func<string, object> NILONFLPBLD;

	protected bool AKFAKGGKIBB;

	public KGDNAADPKFC(string EFAOABPGIJN, bool AKFAKGGKIBB = false)
		: base(EFAOABPGIJN)
	{
		this.AKFAKGGKIBB = AKFAKGGKIBB;
		MCJIKJFDIIN();
	}

	protected virtual bool HPDBFGFHLIE(string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		switch (LOFOELMBDBM)
		{
		case "b":
			return NAMJDAMCMAD.MOOFFBKLBCM(CHLOOJCBMLD);
		case "/b":
			NAMJDAMCMAD.FMKPNIEEFBE();
			return true;
		case "i":
			return NAMJDAMCMAD.HHBJAINHBNB(CHLOOJCBMLD);
		case "/i":
			NAMJDAMCMAD.CPCNAPBJOAH();
			return true;
		case "color":
			return NAMJDAMCMAD.HNCAKOMPGOM(CHLOOJCBMLD);
		case "/color":
			NAMJDAMCMAD.CMHPDPOPLNE();
			return true;
		case "size":
			return NAMJDAMCMAD.IIHDMLHIGNB(CHLOOJCBMLD);
		case "/size":
			NAMJDAMCMAD.JLBJOJPAPGH();
			return true;
		case "ruby":
			return NAMJDAMCMAD.IEPJCMEDNON(CHLOOJCBMLD);
		case "/ruby":
			NAMJDAMCMAD.EBCEPGLHFPF();
			return true;
		case "em":
			return NAMJDAMCMAD.EHMGOIPBCFP(CHLOOJCBMLD);
		case "/em":
			NAMJDAMCMAD.NPKBBGINHIJ();
			return true;
		case "sup":
			return NAMJDAMCMAD.NFMGBHMNAEH(CHLOOJCBMLD);
		case "/sup":
			NAMJDAMCMAD.ODONAHKJNJG();
			return true;
		case "sub":
			return NAMJDAMCMAD.OIIEKENBAEA(CHLOOJCBMLD);
		case "/sub":
			NAMJDAMCMAD.PMBPPGMEKNL();
			return true;
		case "u":
			return NAMJDAMCMAD.CGJOLKNEMJI(CHLOOJCBMLD);
		case "/u":
			NAMJDAMCMAD.EIJCDNGOHLN();
			return true;
		case "strike":
			return NAMJDAMCMAD.MJGOFANIPEH(CHLOOJCBMLD);
		case "/strike":
			NAMJDAMCMAD.BEDODEFOINL();
			return true;
		case "group":
			return NAMJDAMCMAD.KNJCHOALEEI(CHLOOJCBMLD);
		case "/group":
			NAMJDAMCMAD.ALLJEONHKCG();
			return true;
		case "emoji":
			return FMIOAPNFEJG(CHLOOJCBMLD);
		case "dash":
			AJDPLFLFCOB(CHLOOJCBMLD);
			return true;
		case "space":
			return CACIGOGFMLE(CHLOOJCBMLD);
		case "link":
			return NAMJDAMCMAD.BCDJIFNPBAN(CHLOOJCBMLD);
		case "/link":
			NAMJDAMCMAD.GCILHBCLAJO();
			return true;
		case "tips":
			return NAMJDAMCMAD.LDCLOMHOGLN(CHLOOJCBMLD);
		case "/tips":
			NAMJDAMCMAD.GHPOLKAAGJN();
			return true;
		case "sound":
			return NAMJDAMCMAD.BBAHKEKJLFK(CHLOOJCBMLD);
		case "/sound":
			NAMJDAMCMAD.LDDECFPLHIN();
			return true;
		case "speed":
			return NAMJDAMCMAD.KKLOHIDDDEA(CHLOOJCBMLD);
		case "/speed":
			NAMJDAMCMAD.MLIBHMINKJF();
			return true;
		case "interval":
			return AMBDCELOFKE(CHLOOJCBMLD);
		case "param":
			return DBLNKDNPLBF(CHLOOJCBMLD);
		case "format":
			return NACGKNDMJGI(CHLOOJCBMLD);
		default:
			return false;
		}
	}

	protected virtual string CEBIHNCMGOI(string BBKGLKJHKAJ, string[] PFBIEEHGLFP)
	{
		if (NILONFLPBLD == null)
		{
			NGBIHEHDDGM(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.TextCallbackCalcExpression));
			return "";
		}
		List<object> list = new List<object>();
		foreach (string arg in PFBIEEHGLFP)
		{
			list.Add(NILONFLPBLD(arg));
		}
		return string.Format(BBKGLKJHKAJ, list.ToArray());
	}

	protected virtual bool FMIOAPNFEJG(string CHLOOJCBMLD)
	{
		if (string.IsNullOrEmpty(CHLOOJCBMLD))
		{
			return false;
		}
		IMLEDMPLOGD iMLEDMPLOGD = new IMLEDMPLOGD('□', NAMJDAMCMAD);
		iMLEDMPLOGD.CJLJCNEAJNB.DLNPEELJAMD = true;
		iMLEDMPLOGD.CJLJCNEAJNB.ONKMMJLJDPO = CHLOOJCBMLD;
		ILFBHBCDKCJ(iMLEDMPLOGD);
		return true;
	}

	[Obsolete("Use TextData.MakeLogText")]
	public static string NGNMENMCAKI(string EFAOABPGIJN)
	{
		return new KGDNAADPKFC(EFAOABPGIJN, AKFAKGGKIBB: true).FGPCNPPDKJA;
	}

	protected virtual bool DBLNKDNPLBF(string CHLOOJCBMLD)
	{
		string eFAOABPGIJN = MCJHGCDFJBE(CHLOOJCBMLD);
		JLECPCFCDNE(eFAOABPGIJN);
		return true;
	}

	protected virtual string MCJHGCDFJBE(string GOLBJICPKEE)
	{
		if (NILONFLPBLD == null)
		{
			NGBIHEHDDGM(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.TextCallbackCalcExpression));
			return "";
		}
		object obj = NILONFLPBLD(GOLBJICPKEE);
		if (obj == null)
		{
			NGBIHEHDDGM(NDIGGGOHOKG.CGPDPKIIMGC(HJHJOJJPODA.TextFailedCalcExpression));
			return "";
		}
		return obj.ToString();
	}

	protected virtual bool AMBDCELOFKE(string CHLOOJCBMLD)
	{
		if (KJDCCJNMJML.Count <= 0)
		{
			return false;
		}
		return KJDCCJNMJML.get_Item(MLGPJLKEGJN.Count - 1).JEGGBDCJMHF(CHLOOJCBMLD);
	}

	protected virtual void AJDPLFLFCOB(string CHLOOJCBMLD)
	{
		if (!int.TryParse(CHLOOJCBMLD, out var result))
		{
			result = 1;
		}
		IMLEDMPLOGD iMLEDMPLOGD = new IMLEDMPLOGD('—', NAMJDAMCMAD);
		iMLEDMPLOGD.CJLJCNEAJNB.ENICKGPHJGJ = true;
		iMLEDMPLOGD.CJLJCNEAJNB.KKCEMAJLCKI = result;
		ILFBHBCDKCJ(iMLEDMPLOGD);
	}

	protected virtual bool CACIGOGFMLE(string CHLOOJCBMLD)
	{
		IMLEDMPLOGD iMLEDMPLOGD = new IMLEDMPLOGD(' ', NAMJDAMCMAD);
		iMLEDMPLOGD.CJLJCNEAJNB.PJLMCHIPPAC = true;
		ILFBHBCDKCJ(iMLEDMPLOGD);
		if (int.TryParse(CHLOOJCBMLD, out var result))
		{
			iMLEDMPLOGD.CJLJCNEAJNB.CPEIEFALBMG = result;
			return true;
		}
		return false;
	}

	protected virtual bool FCGLCLGCFPL(string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		if (!(LOFOELMBDBM == "param"))
		{
			if (LOFOELMBDBM == "format")
			{
				return NACGKNDMJGI(CHLOOJCBMLD);
			}
			return false;
		}
		return DBLNKDNPLBF(CHLOOJCBMLD);
	}

	protected virtual bool NACGKNDMJGI(string CHLOOJCBMLD)
	{
		char[] separator = new char[1] { ':' };
		string[] array = CHLOOJCBMLD.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		int num = array.Length - 1;
		string[] array2 = new string[num];
		Array.Copy(array, 1, array2, 0, num);
		string eFAOABPGIJN = CEBIHNCMGOI(array[0], array2);
		JLECPCFCDNE(eFAOABPGIJN);
		return true;
	}

	protected override bool NFLFLHHJKBI(string LOFOELMBDBM, string CHLOOJCBMLD)
	{
		if (AKFAKGGKIBB)
		{
			return FCGLCLGCFPL(LOFOELMBDBM, CHLOOJCBMLD);
		}
		return HPDBFGFHLIE(LOFOELMBDBM, CHLOOJCBMLD);
	}
}
