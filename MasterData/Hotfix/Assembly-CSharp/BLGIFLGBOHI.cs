using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public static class BLGIFLGBOHI
{
	public static DJLMPMPJEBI JIEKDHBDPCB(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		return JIEKDHBDPCB(AMHNIIGKHFH.MCGAGLHLLPG);
	}

	public static int EHJGHLOHAAP(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		if (AMHNIIGKHFH == null)
		{
			return 0;
		}
		return (int)(AMHNIIGKHFH.INPCDELNIBI()?.IILPPJKCLIO ?? 0);
	}

	public static HOOKCBGHHLC CMFKNPKNIGO(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		DJLMPMPJEBI dJLMPMPJEBI = AMHNIIGKHFH.BMHDJIOLBML();
		if (dJLMPMPJEBI == null)
		{
			return null;
		}
		return LKPKEOCIFAI.FHDAGNCLMFK(dJLMPMPJEBI.BOEJKPDMCBH);
	}

	public static uint JMJGDAGECHD(this CCACJCMPLPE AMHNIIGKHFH, uint KFFADGEBFCD)
	{
		if (AMHNIIGKHFH.GGHLAMLOCNK.Count >= KFFADGEBFCD)
		{
			return AMHNIIGKHFH.GGHLAMLOCNK[(int)(KFFADGEBFCD - 1)];
		}
		return 0u;
	}

	public static DJLMPMPJEBI BMHDJIOLBML(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		AKBMBPGPPOH dataById = LKPKEOCIFAI.IMHCBMNFPIM.GetDataById(AMHNIIGKHFH.MCGAGLHLLPG);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DJLMPMPJEBI dataById2 = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item);
			if (dataById2 != null && dataById2.HLDPNDHMGMO == AMHNIIGKHFH.ABNCCEFKMDP)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static DJLMPMPJEBI JIEKDHBDPCB(uint CCHKHABFNNM)
	{
		EGAJENCNBJL dataById = LKPKEOCIFAI.MEAKKLIIPJE.GetDataById(CCHKHABFNNM);
		if (dataById == null)
		{
			return null;
		}
		AKBMBPGPPOH dataById2 = LKPKEOCIFAI.IMHCBMNFPIM.GetDataById(CCHKHABFNNM);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			DJLMPMPJEBI dataById3 = LKPKEOCIFAI.BNJMKFADMKO.GetDataById(item);
			if (dataById3 != null && dataById3.HLDPNDHMGMO == dataById.BIKAHDKDGHE)
			{
				return dataById3;
			}
		}
		return null;
	}

	public static EGAJENCNBJL INPCDELNIBI(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		return LKPKEOCIFAI.MEAKKLIIPJE.GetDataById(AMHNIIGKHFH.MCGAGLHLLPG);
	}

	public static bool BBPFCDMLLKF(this GFPDJEOLCMC DMLAAAJAFLL)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IMHCBMNFPIM.GetDataById(DMLAAAJAFLL.MCGAGLHLLPG).BJHIGAPDGBP;
		if (DMLAAAJAFLL.BMHDJIOLBML().GFIJHLCFOMD < repeatedField.Count - 1)
		{
			foreach (KeyValuePair<uint, GFPDJEOLCMC> item in Singleton<CDKEAIBCBLG>.Instance.GDDOBNLKFIG)
			{
				if (DMLAAAJAFLL != item.Value && DMLAAAJAFLL.MCGAGLHLLPG == item.Value.MCGAGLHLLPG)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static Dictionary<int, bool> IPHMGNCACJJ(this NDDINPKCHDA JMLGNCIKGOG, NDDINPKCHDA IBODNOPCPAA)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (JMLGNCIKGOG == null)
		{
			JMLGNCIKGOG = new NDDINPKCHDA();
		}
		if (IBODNOPCPAA == null)
		{
			IBODNOPCPAA = new NDDINPKCHDA();
		}
		for (int i = JMLGNCIKGOG.EPFNNEOGOBN.Count; i < 2; i++)
		{
			JMLGNCIKGOG.EPFNNEOGOBN.Add(new KBCDOBMMMBL());
		}
		for (int j = IBODNOPCPAA.EPFNNEOGOBN.Count; j < 2; j++)
		{
			IBODNOPCPAA.EPFNNEOGOBN.Add(new KBCDOBMMMBL());
		}
		for (int k = 0; k < JMLGNCIKGOG.EPFNNEOGOBN.Count; k++)
		{
			if (JMLGNCIKGOG.EPFNNEOGOBN[k] == null)
			{
				JMLGNCIKGOG.EPFNNEOGOBN[k] = new KBCDOBMMMBL();
			}
		}
		for (int l = 0; l < IBODNOPCPAA.EPFNNEOGOBN.Count; l++)
		{
			if (IBODNOPCPAA.EPFNNEOGOBN[l] == null)
			{
				IBODNOPCPAA.EPFNNEOGOBN[l] = new KBCDOBMMMBL();
			}
		}
		for (int m = 0; m < 2; m++)
		{
			KBCDOBMMMBL kBCDOBMMMBL = JMLGNCIKGOG.EPFNNEOGOBN[m];
			KBCDOBMMMBL kBCDOBMMMBL2 = IBODNOPCPAA.EPFNNEOGOBN[m];
			if (kBCDOBMMMBL.FPKMLNMLAIN != kBCDOBMMMBL2.FPKMLNMLAIN)
			{
				dictionary.Add(m, value: false);
				continue;
			}
			HashSet<uint> hashSet = new HashSet<uint>();
			HashSet<uint> hashSet2 = new HashSet<uint>();
			foreach (uint item in kBCDOBMMMBL.IBMDJBHLJBM)
			{
				hashSet.Add(item);
			}
			foreach (uint item2 in kBCDOBMMMBL2.IBMDJBHLJBM)
			{
				hashSet2.Add(item2);
			}
			if (!hashSet.SetEquals(hashSet2))
			{
				dictionary.Add(m, value: false);
			}
			else
			{
				dictionary.Add(m, value: true);
			}
		}
		return dictionary;
	}

	public static OIJFLKHENML DKIABEEOKOP(this CCACJCMPLPE AMHNIIGKHFH)
	{
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AMHNIIGKHFH.MCGAGLHLLPG);
	}

	public static IHLEIOAGHII ENJBMFEMLAJ(uint KFFADGEBFCD, uint CBJNDIILHBB)
	{
		foreach (uint item in LKPKEOCIFAI.APNHMMDLGAO.GetDataById(KFFADGEBFCD).BJHIGAPDGBP)
		{
			IHLEIOAGHII dataById = LKPKEOCIFAI.PNGAGLFCDNH.GetDataById(item);
			if (dataById.KJBIJECCEMK == 1 && dataById.LHCAEBKONEA == CBJNDIILHBB)
			{
				return dataById;
			}
		}
		return null;
	}

	public static int KKDEEFDHFBM(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		return HOMJKCMHFCE.OMFPOKKFHHO(AMHNIIGKHFH.MCGAGLHLLPG)?.IILPPJKCLIO ?? 0;
	}

	public static KJJCMBGPOAE INPCDELNIBI(this CCACJCMPLPE AMHNIIGKHFH)
	{
		return LKPKEOCIFAI.COLIJCEEOLA.GetDataById(AMHNIIGKHFH.MCGAGLHLLPG);
	}

	public static int EHJGHLOHAAP(this CCACJCMPLPE AMHNIIGKHFH)
	{
		return HOMJKCMHFCE.OMFPOKKFHHO(AMHNIIGKHFH.MCGAGLHLLPG)?.IILPPJKCLIO ?? 0;
	}

	public static OIJFLKHENML DKIABEEOKOP(this GFPDJEOLCMC AMHNIIGKHFH)
	{
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AMHNIIGKHFH.MCGAGLHLLPG);
	}

	public static bool ACICCCDGLIF(this KBCDOBMMMBL AMHNIIGKHFH)
	{
		if (AMHNIIGKHFH == null)
		{
			return true;
		}
		if (AMHNIIGKHFH.IBMDJBHLJBM.Count == 0)
		{
			return AMHNIIGKHFH.FPKMLNMLAIN == 0;
		}
		return false;
	}
}
