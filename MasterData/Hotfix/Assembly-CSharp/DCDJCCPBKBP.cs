using System.Collections.Generic;
using CommonFrameWork;

public static class DCDJCCPBKBP
{
	public static FNHNMNFDBKA NNHEADHLJIP(uint LBDGPDDJFGL, ScrollListChild FPOBJFHKGJI)
	{
		FNHNMNFDBKA fNHNMNFDBKA = null;
		if (JOOFBDNBCEG(LBDGPDDJFGL, out var BAEIAAKFLBN))
		{
			fNHNMNFDBKA = new FNHNMNFDBKA(FPOBJFHKGJI.JBJILGPFMHJ());
			LDLDDKKCPLH aEMNBFLDPLA = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(BAEIAAKFLBN.EEONJILHNMF);
			fNHNMNFDBKA.EHHDIGMOFAA(aEMNBFLDPLA);
			fNHNMNFDBKA.HACMGHNIMIE(APCFNMEIDEM.JJGIPFFFDLA(BAEIAAKFLBN.JLIOINNMGFA));
			FPOBJFHKGJI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		return fNHNMNFDBKA;
	}

	private static bool DADEHIKJBBK(uint JCLIANGLPBP)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JCLIANGLPBP, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		for (int i = 0; i < dataById.AIEEGPKOEJE.Count; i++)
		{
			uint num = dataById.AIEEGPKOEJE[i];
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(num);
			if (dataById2 == null)
			{
				continue;
			}
			for (int j = 0; j < dataById2.IHGOFJFEELA.Count; j++)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(dataById2.IHGOFJFEELA[j]).BGCNNINBNOJ == 0 && Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(14u, dataById2.IHGOFJFEELA[j]) <= 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static List<IINIOMANNOH> APHPOELCJHK(uint LBDGPDDJFGL, uint EMFOILBADHK)
	{
		List<IINIOMANNOH> list = new List<IINIOMANNOH>();
		HGJCGDMMLGI dataById = LKPKEOCIFAI.BLBMACFKDIN.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				IINIOMANNOH dataById2 = LKPKEOCIFAI.LLGFHOPANAF.GetDataById(dataById.BJHIGAPDGBP[i]);
				if (dataById2 != null && dataById2.NKLOIHCAJOG == EMFOILBADHK && IDGFNOHAGFG(dataById2.ANOBDMMNHPM, dataById2.BBHADLCJJBB) && num >= dataById2.MOJBCELMCFH && (dataById2.FAGLEFNDPLG <= 0 || num < dataById2.FAGLEFNDPLG))
				{
					list.Add(dataById2);
				}
			}
		}
		return list;
	}

	private static bool JOOFBDNBCEG(uint LBDGPDDJFGL, out PCMAAENBGJJ BAEIAAKFLBN)
	{
		BAEIAAKFLBN = null;
		JNAOBLNEBGH dataById = LKPKEOCIFAI.ANEIHENDENE.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (BAEIAAKFLBN != null && BAEIAAKFLBN.IHCHOJFOAAJ < dataById.BJHIGAPDGBP[i])
			{
				continue;
			}
			PCMAAENBGJJ dataById2 = LKPKEOCIFAI.KNNCKCBECIO.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.MACDBCOMCLN <= num && dataById2.LKHOJFPFBAF >= num)
			{
				KHLHEMECDPM lIBJHDKCLGM = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById2.EEONJILHNMF).NDNLKANMBJF();
				if (Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(lIBJHDKCLGM))
				{
					BAEIAAKFLBN = dataById2;
				}
			}
		}
		return BAEIAAKFLBN != null;
	}

	private static bool IDGFNOHAGFG(uint PAPJDGEPNMB, uint KMAEHLLIODO)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(KMAEHLLIODO);
		if (lDLDDKKCPLH == null || lDLDDKKCPLH.HNBNOGKEIIL.Count <= 0)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		uint num = (uint)oIJFLKHENML.FJOHFBDLKDH[0];
		switch (PAPJDGEPNMB)
		{
		case 1u:
			return Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), num) <= 0;
		case 2u:
			return !DADEHIKJBBK(num);
		case 3u:
			if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), num) <= 0)
			{
				return !DADEHIKJBBK(num);
			}
			return false;
		default:
			return true;
		}
	}
}
