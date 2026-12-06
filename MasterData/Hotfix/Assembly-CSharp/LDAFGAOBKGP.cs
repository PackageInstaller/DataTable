using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;

public static class LDAFGAOBKGP
{
	public static Dictionary<uint, ADOBEFHJIMB> ENFEEBLDNJG(List<IJPCGKFCJDE> MGGAMAAKFEI)
	{
		if (MGGAMAAKFEI == null)
		{
			return null;
		}
		Dictionary<uint, ADOBEFHJIMB> dictionary = new Dictionary<uint, ADOBEFHJIMB>();
		foreach (IJPCGKFCJDE item in MGGAMAAKFEI)
		{
			OBJMHCODOMD dataById = LKPKEOCIFAI.AIHMEHAGDJG.GetDataById(item.DFCBGHDLFPI);
			HBNAENDIDKG hBNAENDIDKG = DMAIBPDOCDD.FKKMKCOFDMA.PAJHHCAJDON(item.AOOILNFMBNF);
			ADOBEFHJIMB value = null;
			if (!dictionary.TryGetValue(hBNAENDIDKG.BJHIGAPDGBP, out value))
			{
				value = new ADOBEFHJIMB(hBNAENDIDKG);
				dictionary.Add(hBNAENDIDKG.BJHIGAPDGBP, value);
			}
			bool flag = 1 == dataById.MPCKMCNKPOI;
			int pCBGAALPLEI = DKJAJHIHMBN.PPPFEEDEDIK((ushort)dataById.BMPKMJAHGJB[0], (ushort)dataById.BMPKMJAHGJB[2]);
			if (flag)
			{
				pCBGAALPLEI = -1;
			}
			value.ENHGKCMCIEN(pCBGAALPLEI);
		}
		return dictionary;
	}

	public static List<IJPCGKFCJDE> NKCFGDODADF(FABGEBHBMIO CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return null;
		}
		RepeatedField<IFOIECNOJOA> repeatedField = CBJNHMPKKCN.IBPMKGLKAGO;
		if (repeatedField == null)
		{
			return null;
		}
		List<IJPCGKFCJDE> list = new List<IJPCGKFCJDE>();
		foreach (IFOIECNOJOA item in repeatedField)
		{
			list.Add(new IJPCGKFCJDE
			{
				AOOILNFMBNF = item.NIGNAOPNOIE,
				DFCBGHDLFPI = item.CAPFJNDIMAF
			});
		}
		return list;
	}

	public static void EFBDFBNBCOO(List<EOICOPLMKAL> MJBCLIGOCKL, ref HashSet<string> CIPLGMAFDGJ, ref HashSet<string> GOPGHJPJDFC)
	{
		foreach (EOICOPLMKAL item4 in MJBCLIGOCKL)
		{
			HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(item4.DHHOFLAJEIH);
			HGMCBKNLAEM hGMCBKNLAEM = item4.GOOJKACKHMK.HGMCBKNLAEM;
			string item = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(hBNAENDIDKG, item4.GEHDGIPELJC);
			CIPLGMAFDGJ.Add(item);
			GOPGHJPJDFC.Add(item);
			string item2 = ONKBFMIIJCA.NAFMHKIJNHO(hGMCBKNLAEM);
			CIPLGMAFDGJ.Add(item2);
			GOPGHJPJDFC.Add(item2);
			string item3 = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(hBNAENDIDKG, hGMCBKNLAEM, HMGCGPEGJNL: false, GKBBIJKAJJF: false);
			GOPGHJPJDFC.Add(item3);
		}
	}

	public static (HashSet<string>, HashSet<string>) IEPGNCLEGAO(PGAKLIGGILP HLJEIFPNEHO, GBDDENNDLIH FOKCCMBPPMC)
	{
		HashSet<string> CIPLGMAFDGJ = new HashSet<string>();
		HashSet<string> GOPGHJPJDFC = new HashSet<string>();
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		foreach (KeyValuePair<uint, CEAEFDODDFO> item in FOKCCMBPPMC.DPFEACHMAFD.NNLNCDFHMCM)
		{
			EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.PKBKGFGNFBL(item.Value);
			list.Add(eOICOPLMKAL);
		}
		EFBDFBNBCOO(list, ref CIPLGMAFDGJ, ref GOPGHJPJDFC);
		JGBKNBMPOEK(NKCFGDODADF(HLJEIFPNEHO.DJILACNPKEM), ref CIPLGMAFDGJ, ref GOPGHJPJDFC);
		return (CIPLGMAFDGJ, GOPGHJPJDFC);
	}

	public static void JGBKNBMPOEK(List<IJPCGKFCJDE> MGGAMAAKFEI, ref HashSet<string> KMENPOEJKPO, ref HashSet<string> IFEDFMFILML)
	{
		foreach (IJPCGKFCJDE item3 in MGGAMAAKFEI)
		{
			HBNAENDIDKG hBNAENDIDKG = DMAIBPDOCDD.FKKMKCOFDMA.PAJHHCAJDON(item3.AOOILNFMBNF);
			string item = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(hBNAENDIDKG, 0u);
			if (!KMENPOEJKPO.Contains(item))
			{
				KMENPOEJKPO.Add(item);
			}
			if (!IFEDFMFILML.Contains(item))
			{
				IFEDFMFILML.Add(item);
			}
			string item2 = Singleton<JIHMNDGPNMF>.Instance.NEHMCPEMAEC(hBNAENDIDKG.EIGPALCHFJA);
			if (!IFEDFMFILML.Contains(item2))
			{
				IFEDFMFILML.Add(item2);
			}
		}
	}
}
