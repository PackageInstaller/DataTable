using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class JALCBCMCHPM : global::IDMLPJNFGGC<JALCBCMCHPM>
{
	private AEGONGOMJNM LPBNBIILDDB = new AEGONGOMJNM();

	public AEGONGOMJNM PBOAIIHLMIN => LPBNBIILDDB;

	public override void FCJANODCMOJ()
	{
		CPJNPGFKAED();
	}

	public void CPJNPGFKAED(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MEKHKHGCLDC();
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DDCJMFIEEPL>(AFKDMDMGOAJ.MsgScGetCollectionInfo, EDFKACDBGEB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJDHDAIAINE>(AFKDMDMGOAJ.MsgScCollectionGetReward, LLHDHOKLMDE);
	}

	public int NABEHHPFFFP(uint MKIOJFEGEHK)
	{
		if (PBOAIIHLMIN == null)
		{
			return 0;
		}
		int num = NNKKCNMLMEG(MKIOJFEGEHK);
		int num2 = 0;
		for (int i = 0; i < PBOAIIHLMIN.OAEKDPPHBAH.Count; i++)
		{
			NAOONIFAMML nAOONIFAMML = PBOAIIHLMIN.OAEKDPPHBAH[i];
			if (nAOONIFAMML.BJHIGAPDGBP == MKIOJFEGEHK)
			{
				num2 += (int)nAOONIFAMML.DLNMMODBIIJ;
			}
		}
		return Mathf.Max(0, num - num2);
	}

	public override void PDMONGPIPCG()
	{
	}

	public void LMBBGMGLPDF(uint IHCHOJFOAAJ, bool LFAFCNAEHPO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DDCJMFIEEPL>(AFKDMDMGOAJ.MsgScGetCollectionInfo, EDFKACDBGEB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NJDHDAIAINE>(AFKDMDMGOAJ.MsgScCollectionGetReward, LLHDHOKLMDE);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void ECKABJCINOJ(uint FJGOPDGHPHJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityCollection, FJGOPDGHPHJ, JJKNCOLEFOO);
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (LPBNBIILDDB != null)
		{
			uint num = 0u;
			uint num2 = 0u;
			uint fJGOPDGHPHJ = 0u;
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.POPKPODBAOF.GetDataById(BBADBPKMNDA).BJHIGAPDGBP;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				NPJHNPIMKKL dataById = LKPKEOCIFAI.KFCAOCIAGDM.GetDataById(repeatedField[i]);
				foreach (KeyValuePair<uint, uint> item in dataById.AGIAEBKPEIM)
				{
					num2 += item.Value;
				}
				if (dataById.OFFCOJPKHLJ.Count > 0)
				{
					fJGOPDGHPHJ = dataById.IHCHOJFOAAJ;
				}
			}
			foreach (NAOONIFAMML item2 in LPBNBIILDDB.OAEKDPPHBAH)
			{
				num += item2.DLNMMODBIIJ;
			}
			if (num < num2)
			{
				return false;
			}
			if (!GIPDHKEGCFN(fJGOPDGHPHJ))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void MEKHKHGCLDC(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GLCBHAAKLPB dKMPBDOFJNA = new GLCBHAAKLPB();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private int NNKKCNMLMEG(uint MKIOJFEGEHK)
	{
		if (PBOAIIHLMIN == null)
		{
			return 0;
		}
		List<NPJHNPIMKKL> list = HOMGMFHMLJD();
		if (list.Count == 0)
		{
			return 0;
		}
		uint num = Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(35u, list.get_Item(0).IHCHOJFOAAJ);
		int num2 = 0;
		foreach (NPJHNPIMKKL item in list)
		{
			foreach (KeyValuePair<uint, uint> item2 in item.AGIAEBKPEIM)
			{
				if (item2.Key == MKIOJFEGEHK && num >= item.HBKAGACFDJP)
				{
					num2 += (int)item2.Value;
				}
			}
		}
		return num2;
	}

	private void LLHDHOKLMDE(NJDHDAIAINE FJIJPJEHALB)
	{
		LPBNBIILDDB.OAEKDPPHBAH.Add(FJIJPJEHALB.OAEKDPPHBAH);
		LPMJBJNIIGE();
	}

	public bool KKGJAJEOALE(uint IHCHOJFOAAJ)
	{
		return NABEHHPFFFP(IHCHOJFOAAJ) > 0;
	}

	private void EDFKACDBGEB(DDCJMFIEEPL FJIJPJEHALB)
	{
		LPBNBIILDDB = FJIJPJEHALB.PBOAIIHLMIN;
	}

	public override void PLHFJANIKPL()
	{
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Store";
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (LPBNBIILDDB == null || LPBNBIILDDB.LPMEMDJCHND == 0)
		{
			MEKHKHGCLDC();
			return 0u;
		}
		List<NPJHNPIMKKL> list = HOMGMFHMLJD();
		if (list.Count == 0)
		{
			return 0u;
		}
		uint num = Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(35u, list.get_Item(0).IHCHOJFOAAJ);
		uint num2 = 0u;
		uint num3 = 0u;
		foreach (NPJHNPIMKKL item in list)
		{
			if (item.NHPBKDNBKGD.Count > 0)
			{
				num3 = item.IHCHOJFOAAJ;
				num2 = item.HBKAGACFDJP;
				break;
			}
		}
		if (num3 != 0 && num >= num2 && !GIPDHKEGCFN(num3))
		{
			return 1u;
		}
		if (KKGJAJEOALE(1001u))
		{
			return 1u;
		}
		if (KKGJAJEOALE(1002u))
		{
			return 1u;
		}
		return 0u;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(9009u, DALHNINLBPI);
	}

	public List<NAOONIFAMML> EGDBACDNIIO()
	{
		List<NAOONIFAMML> list = new List<NAOONIFAMML>();
		foreach (NAOONIFAMML item in PBOAIIHLMIN.OAEKDPPHBAH.OrderBy((NAOONIFAMML s) => s.KBBCGIOKGBM).ToList())
		{
			if (item.DLNMMODBIIJ != 0)
			{
				for (int num = 0; num < item.DLNMMODBIIJ; num++)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void ALIPAHPONCA(uint MKIOJFEGEHK, uint EKPOIBLAHKO, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LIEGDHCCDFA lIEGDHCCDFA = new LIEGDHCCDFA();
		lIEGDHCCDFA.JJPOJJOMBMD = MKIOJFEGEHK;
		lIEGDHCCDFA.MOMJPJODJGC = EKPOIBLAHKO;
		lIEGDHCCDFA.DLNMMODBIIJ = INBEPFFJIJG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lIEGDHCCDFA, JJKNCOLEFOO);
	}

	public List<NPJHNPIMKKL> HOMGMFHMLJD()
	{
		List<NPJHNPIMKKL> list = new List<NPJHNPIMKKL>();
		if (LPBNBIILDDB == null)
		{
			return list;
		}
		PDBOHKHEHBN dataById = LKPKEOCIFAI.POPKPODBAOF.GetDataById(LPBNBIILDDB.LPMEMDJCHND);
		if (dataById != null && dataById.BJHIGAPDGBP != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				list.Add(LKPKEOCIFAI.KFCAOCIAGDM.GetDataById(item));
			}
			list.Sort((NPJHNPIMKKL x, NPJHNPIMKKL y) => x.IHCHOJFOAAJ.CompareTo(y.IHCHOJFOAAJ));
		}
		return list;
	}

	private void DALHNINLBPI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.JOOBFFIAAOM(BBADBPKMNDA))
		{
			LMBBGMGLPDF(BBADBPKMNDA, LFAFCNAEHPO: true);
		}
		return false;
	}

	public bool GIPDHKEGCFN(uint FJGOPDGHPHJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(27u, FJGOPDGHPHJ);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(9009u, DALHNINLBPI);
	}
}
