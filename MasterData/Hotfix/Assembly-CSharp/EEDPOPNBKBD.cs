using System.Linq;
using Google.Protobuf.Collections;
using LogEngine;

public struct EEDPOPNBKBD
{
	public NODFEJPDEFA PAPJDGEPNMB;

	public uint ILPFBONJBCK;

	public uint OBABGIKACIM;

	public uint DBOHNGAAECE;

	public uint BPLPIFDAPIE;

	public uint LHIPDFJONPK;

	public uint[] PJBBFJBCHIC;

	public uint JONOLPJOCKG;

	public void DOMGFEEDPHJ()
	{
		if (!ODCOIAKIDED.OJHOOIICCAJ(ref PJBBFJBCHIC))
		{
			LoggerHelper.Error("缺乏成员编队配置");
		}
		else
		{
			LHIPDFJONPK = PJBBFJBCHIC[0];
		}
	}

	public static EEDPOPNBKBD HAIIKIPGFNO(uint JIIPEPEMJPO, uint AGKADOCAFLD, uint MBEJEOAELJK, uint AOOFCHBMFIJ)
	{
		EEDPOPNBKBD result = default;
		result.MKBBJHLPEFC();
		result.PAPJDGEPNMB = NODFEJPDEFA.DzQuest;
		result.ILPFBONJBCK = JIIPEPEMJPO;
		result.OBABGIKACIM = AGKADOCAFLD;
		result.DBOHNGAAECE = MBEJEOAELJK;
		result.BPLPIFDAPIE = AOOFCHBMFIJ;
		return result;
	}

	public void MKBBJHLPEFC()
	{
		ODCOIAKIDED.OJHOOIICCAJ(ref PJBBFJBCHIC);
		if (PJBBFJBCHIC == null || PJBBFJBCHIC.Length == 0)
		{
			LoggerHelper.Error("缺乏成员编队配置");
			return;
		}
		PJBBFJBCHIC = PJBBFJBCHIC.ToArray();
		LHIPDFJONPK = PJBBFJBCHIC[0];
	}

	public static EEDPOPNBKBD ICNBFMGLMHB(uint JIIPEPEMJPO, uint AGKADOCAFLD, uint MBEJEOAELJK)
	{
		EEDPOPNBKBD result = default;
		result.MKBBJHLPEFC();
		result.PAPJDGEPNMB = NODFEJPDEFA.DzCar;
		result.ILPFBONJBCK = JIIPEPEMJPO;
		result.OBABGIKACIM = AGKADOCAFLD;
		result.DBOHNGAAECE = MBEJEOAELJK;
		return result;
	}

	public static EEDPOPNBKBD CMKCJBCIOOK(uint OAENJCJJELG)
	{
		EEDPOPNBKBD result = default;
		result.MKBBJHLPEFC();
		result.PAPJDGEPNMB = NODFEJPDEFA.DzRogue;
		result.DBOHNGAAECE = OAENJCJJELG;
		return result;
	}

	public void FNMGAIBDILA()
	{
		ODCOIAKIDED.KBNENIPIEPK(ref PJBBFJBCHIC);
		if (PJBBFJBCHIC == null || PJBBFJBCHIC.Length == 0)
		{
			LoggerHelper.Error("缺乏成员编队配置");
			return;
		}
		PJBBFJBCHIC = PJBBFJBCHIC.ToArray();
		LHIPDFJONPK = PJBBFJBCHIC[0];
	}

	public static EEDPOPNBKBD NMOBNBDLBIO(NODFEJPDEFA PAPJDGEPNMB, uint JIIPEPEMJPO, uint AGKADOCAFLD, uint MBEJEOAELJK, uint[] DGFHNPCHKJH)
	{
		EEDPOPNBKBD result = default;
		if (DGFHNPCHKJH != null && DGFHNPCHKJH.Length != 0)
		{
			result.PJBBFJBCHIC = DGFHNPCHKJH;
			result.LHIPDFJONPK = DGFHNPCHKJH[0];
		}
		else
		{
			switch (PAPJDGEPNMB)
			{
			case NODFEJPDEFA.DzWeekly:
				result.DOMGFEEDPHJ();
				break;
			case NODFEJPDEFA.DzEthnic:
				result.FNMGAIBDILA();
				break;
			default:
				result.MKBBJHLPEFC();
				break;
			case NODFEJPDEFA.DzRogue:
				break;
			}
		}
		result.PAPJDGEPNMB = PAPJDGEPNMB;
		result.ILPFBONJBCK = JIIPEPEMJPO;
		result.OBABGIKACIM = AGKADOCAFLD;
		result.DBOHNGAAECE = MBEJEOAELJK;
		result.JONOLPJOCKG = 0u;
		return result;
	}

	public static EEDPOPNBKBD KCBJJEBJOGM(uint DHIALHLNLFH, uint JIIPEPEMJPO, uint DONIJOKCEHD, RepeatedField<uint> MJBCLIGOCKL)
	{
		EEDPOPNBKBD result = new EEDPOPNBKBD
		{
			PAPJDGEPNMB = NODFEJPDEFA.DzWeekly,
			OBABGIKACIM = DHIALHLNLFH,
			ILPFBONJBCK = JIIPEPEMJPO,
			DBOHNGAAECE = DONIJOKCEHD,
			PJBBFJBCHIC = new uint[MJBCLIGOCKL.Count]
		};
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			result.PJBBFJBCHIC[i] = MJBCLIGOCKL[i];
		}
		result.LHIPDFJONPK = MJBCLIGOCKL[0];
		return result;
	}

	public static EEDPOPNBKBD CPCOMNBCPLN()
	{
		EEDPOPNBKBD result = default;
		result.MKBBJHLPEFC();
		result.PAPJDGEPNMB = NODFEJPDEFA.DzExplore;
		return result;
	}

	public static EEDPOPNBKBD PJDMLHCJCKC(uint JIIPEPEMJPO, uint MBEJEOAELJK, RepeatedField<uint> MJBCLIGOCKL, uint JONOLPJOCKG)
	{
		EEDPOPNBKBD result = new EEDPOPNBKBD
		{
			PAPJDGEPNMB = NODFEJPDEFA.DzEthnic,
			ILPFBONJBCK = JIIPEPEMJPO,
			DBOHNGAAECE = MBEJEOAELJK,
			PJBBFJBCHIC = new uint[MJBCLIGOCKL.Count]
		};
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			result.PJBBFJBCHIC[i] = MJBCLIGOCKL[i];
		}
		result.LHIPDFJONPK = MJBCLIGOCKL[0];
		result.JONOLPJOCKG = JONOLPJOCKG;
		return result;
	}

	public static EEDPOPNBKBD JGCOHMCBLIL(uint LENAKOHOOPB, uint KKMOPEEJOCG, uint MBEJEOAELJK)
	{
		EEDPOPNBKBD result = default;
		result.MKBBJHLPEFC();
		result.PAPJDGEPNMB = NODFEJPDEFA.DzInfinity;
		result.ILPFBONJBCK = LENAKOHOOPB;
		result.OBABGIKACIM = KKMOPEEJOCG;
		result.DBOHNGAAECE = MBEJEOAELJK;
		return result;
	}
}
