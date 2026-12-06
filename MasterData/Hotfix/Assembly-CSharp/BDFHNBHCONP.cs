using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

public class BDFHNBHCONP : Singleton<BDFHNBHCONP>
{
	private uint BBADBPKMNDA = 9001u;

	private DALANANJKPD ECHMEODICMO;

	private uint JCCHOFCBFAN = 1u;

	private DANBANMBJHL DPOJDKCOLCA;

	private MapField<uint, CAGJJEPHEDN> ADDFOGBELDL = new MapField<uint, CAGJJEPHEDN>();

	private RepeatedField<uint> FGJIMDMJBCA = new RepeatedField<uint>();

	private uint MJCFLFLAOCG;

	private MapField<uint, uint> BOFNGIOMHLH = new MapField<uint, uint>();

	private bool EAINKKNMLJL;

	private FIIHKPPPKLA LLKBPDMLDIB;

	private uint GHHENHGJGGO;

	private bool KFAKHCCMJAB;

	public MFNFLIEADHP MBANGKMBHKJ;

	[CompilerGenerated]
	private uint LOMHCKBLDOP__BackingField;

	[CompilerGenerated]
	private uint JBPNOHGPIIF__BackingField;

	[CompilerGenerated]
	private uint BLIKAICOLOE__BackingField;

	public Dictionary<DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH, RepeatedField<DEPHOBFOHLE>> HDMOJMJNJHN = new Dictionary<DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH, RepeatedField<DEPHOBFOHLE>>();

	public uint OPKJDJOOIFJ
	{
		get
		{
			return GHHENHGJGGO;
		}
		set
		{
			GHHENHGJGGO = value;
		}
	}

	public FIIHKPPPKLA PFAOIOFDNDI
	{
		get
		{
			return LLKBPDMLDIB;
		}
		set
		{
			LLKBPDMLDIB = value;
		}
	}

	public uint HADLJHNHFNC
	{
		get
		{
			return BBADBPKMNDA;
		}
		set
		{
			BBADBPKMNDA = value;
			ECHMEODICMO = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(BBADBPKMNDA);
		}
	}

	public uint HALKIJFLACK
	{
		get
		{
			return JCCHOFCBFAN;
		}
		set
		{
			JCCHOFCBFAN = value;
			DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(HALKIJFLACK);
		}
	}

	public DANBANMBJHL DFDPHAEAPJB
	{
		get
		{
			if (DPOJDKCOLCA == null)
			{
				DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(HALKIJFLACK);
			}
			return DPOJDKCOLCA;
		}
	}

	public MapField<uint, CAGJJEPHEDN> OCBPJDFGEAP => ADDFOGBELDL;

	public RepeatedField<uint> DNDNKIGPCDN
	{
		get
		{
			return FGJIMDMJBCA;
		}
		set
		{
			FGJIMDMJBCA = value;
		}
	}

	public uint LPCLHAAFECG
	{
		get
		{
			return MJCFLFLAOCG;
		}
		set
		{
			MJCFLFLAOCG = value;
		}
	}

	public uint DFEOIGMPEBP
	{
		[CompilerGenerated]
		get
		{
			return LOMHCKBLDOP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LOMHCKBLDOP__BackingField = value;
		}
	}

	public uint JPHBINHCMEL
	{
		[CompilerGenerated]
		get
		{
			return JBPNOHGPIIF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JBPNOHGPIIF__BackingField = value;
		}
	}

	public uint DHJGDEJOFCP
	{
		[CompilerGenerated]
		get
		{
			return BLIKAICOLOE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BLIKAICOLOE__BackingField = value;
		}
	}

	public void KPIGBAPLNDO(uint PJJHLCENELN, uint GLMHFKJLMDP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEBJCBDCANJ aEBJCBDCANJ = new AEBJCBDCANJ();
		aEBJCBDCANJ.FHIJJKLFAHG = DFEOIGMPEBP;
		aEBJCBDCANJ.MJHJPAEOLMP = PJJHLCENELN;
		aEBJCBDCANJ.OMPKIALFHKL = GLMHFKJLMDP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aEBJCBDCANJ, JJKNCOLEFOO);
	}

	public void HLEGMMOJDCO(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			if (ECHMEODICMO == null)
			{
				LoggerHelper.Error("ActivityUIHint异常 没有获取到当前活动信息");
			}
			else
			{
				CPCHHGOFGPK.ALFGLFCAOLK(IIHMKDNGOAA, BBADBPKMNDA, 2u, 21004u, OMMJIBKJKGE.JFMLFHLKDEC);
			}
		}
	}

	public int FLFDGNKELFI(int LMOJOLOLOCJ)
	{
		int num = LMOJOLOLOCJ / OMMJIBKJKGE.KFAFGCNMCFG;
		if (num % 2 != 0)
		{
			return (num + 1) * OMMJIBKJKGE.KFAFGCNMCFG - 1 - LMOJOLOLOCJ % 4;
		}
		return LMOJOLOLOCJ;
	}

	private void NBIIBHNFFKH(FDHMBKNADLP BPNAMLNEDMJ)
	{
		ADDFOGBELDL.Clear();
		foreach (KeyValuePair<uint, CAGJJEPHEDN> item in BPNAMLNEDMJ.MHAAEOLCGCK)
		{
			CAGJJEPHEDN cAGJJEPHEDN = new CAGJJEPHEDN();
			cAGJJEPHEDN.DEKFDKHELHK = item.Value.DEKFDKHELHK;
			cAGJJEPHEDN.JPHBINHCMEL = item.Value.JPHBINHCMEL;
			cAGJJEPHEDN.IDHNKHMOEHN = item.Value.IDHNKHMOEHN;
			cAGJJEPHEDN.KBNHJKAEMIE = item.Value.KBNHJKAEMIE;
			cAGJJEPHEDN.DHJGDEJOFCP = item.Value.DHJGDEJOFCP;
			ADDFOGBELDL.Add(item.Key, cAGJJEPHEDN);
		}
		FGJIMDMJBCA = BPNAMLNEDMJ.DNDNKIGPCDN;
		MJCFLFLAOCG = BPNAMLNEDMJ.LPCLHAAFECG;
		BOFNGIOMHLH = BPNAMLNEDMJ.OJFBPEDLJJL;
	}

	public int BMFNMPIDAIE()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_newUnlockDifficulty", 0);
	}

	public bool POBHCHIHGAI()
	{
		if (DPOJDKCOLCA == null)
		{
			return false;
		}
		int aFAIAHOHDHJ = Singleton<BDFHNBHCONP>.Instance.PMGMDEBIKAH();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(DPOJDKCOLCA.LHNKFCFEPCO).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int index = i;
			uint num = repeatedField[index];
			bool flag = Singleton<BDFHNBHCONP>.Instance.JHDKHAFLIGB(num);
			bool flag2 = OOGIBBBBGMB(aFAIAHOHDHJ, i);
			GDDMMOAOICO dataById = LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(num);
			JIAPEFBIJAC dataById2 = LKPKEOCIFAI.DHMHCFGCPHE.GetDataById(dataById.LGIBKMJCLAD.OMLJOLDNBOE[0]);
			if (dataById2 != null)
			{
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)dataById2.NKFCJKEFDIC, 0L);
				uint num3 = dataById.LGIBKMJCLAD.DNKINNAGKKE[0];
				if (num2 >= num3 && !flag && !flag2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool KCNIJFGPIBM()
	{
		if (DFDPHAEAPJB == null)
		{
			return false;
		}
		GAOIJNLAHEE dataById = LKPKEOCIFAI.GOPLMIHAJNJ.GetDataById(DFDPHAEAPJB.ACHCCCDNPPM);
		if (dataById == null)
		{
			return false;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Shootspace, repeatedField[i]) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FDHMBKNADLP>(AFKDMDMGOAJ.MsgScShootspaceInfo, NBIIBHNFFKH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PNMGNPLOMNB>(AFKDMDMGOAJ.MsgScShootspaceStart, HKEHGGLEONO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AEFGFHKAMFO>(AFKDMDMGOAJ.MsgScShootspaceFinish, JFDLKCDMBCC);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<INFAHKLHLPC>(AFKDMDMGOAJ.MsgScShootspaceGetTalent, LFPNMHDOPBL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DHIDHKENBKA>(AFKDMDMGOAJ.MsgScThemeMiniGameRank, IENDFEJCKAD);
	}

	private void JFDLKCDMBCC(AEFGFHKAMFO BPNAMLNEDMJ)
	{
		GHHENHGJGGO = BPNAMLNEDMJ.CBNAOOBEJIA;
		HCLPMONNGHN((int)GHHENHGJGGO);
		DHJGDEJOFCP = BPNAMLNEDMJ.DHJGDEJOFCP;
		JPHBINHCMEL = BPNAMLNEDMJ.JPHBINHCMEL;
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL = 0;
		ADDFOGBELDL.TryGetValue(BPNAMLNEDMJ.MJHJPAEOLMP, out var value);
		DBDGJFMOLEF(BPNAMLNEDMJ.OOPCDMFNNIE == BPNAMLNEDMJ.JPHBINHCMEL && BPNAMLNEDMJ.OOPCDMFNNIE != 0 && value.JPHBINHCMEL != JPHBINHCMEL);
		if (value != null)
		{
			value.JPHBINHCMEL = JPHBINHCMEL;
			return;
		}
		value = new CAGJJEPHEDN();
		value.JPHBINHCMEL = JPHBINHCMEL;
		ADDFOGBELDL.Add(BPNAMLNEDMJ.MJHJPAEOLMP, value);
	}

	public void KBMFJCFLHJM(uint EBJPGAIJMPF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MIEKIEMJBNI mIEKIEMJBNI = new MIEKIEMJBNI();
		mIEKIEMJBNI.FHIJJKLFAHG = DFEOIGMPEBP;
		mIEKIEMJBNI.FFEKGHBPMJC = EBJPGAIJMPF;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mIEKIEMJBNI, JJKNCOLEFOO);
	}

	public CAGJJEPHEDN HAMLDOFDENP(uint GPOJNFLOMPO)
	{
		ADDFOGBELDL.TryGetValue(GPOJNFLOMPO, out var value);
		return value;
	}

	public bool NEEDLCDBOKB()
	{
		for (int i = 0; i < FGJIMDMJBCA.Count; i++)
		{
			if (LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(FGJIMDMJBCA[i]).OGMGGKHICJH != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void HCLPMONNGHN(int GHHENHGJGGO)
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_newUnlockDifficulty", GHHENHGJGGO);
	}

	public void BGCAEAAMFGH(uint KDABBICNPDJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HGNIPBPBAGO hGNIPBPBAGO = new HGNIPBPBAGO();
		hGNIPBPBAGO.FHIJJKLFAHG = KDABBICNPDJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hGNIPBPBAGO, JJKNCOLEFOO);
	}

	public void NMDEOFIAHDL(uint PJJHLCENELN, uint MKLGCENPBKL, uint CFPDINLKEEA, Dictionary<uint, uint> OIIGOAIIDGL, Dictionary<uint, int> NINMCBNFDFH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (!KFAKHCCMJAB)
		{
			return;
		}
		KFAKHCCMJAB = false;
		LGNAPJJOONK lGNAPJJOONK = new LGNAPJJOONK();
		lGNAPJJOONK.FHIJJKLFAHG = DFEOIGMPEBP;
		lGNAPJJOONK.MJHJPAEOLMP = PJJHLCENELN;
		if (MKLGCENPBKL == 0)
		{
			MKLGCENPBKL = 1u;
		}
		lGNAPJJOONK.FHGFCABIMMN = MKLGCENPBKL;
		lGNAPJJOONK.OOPCDMFNNIE = CFPDINLKEEA;
		foreach (KeyValuePair<uint, uint> item in OIIGOAIIDGL)
		{
			lGNAPJJOONK.OJBEPKNKBBD.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<uint, int> item2 in NINMCBNFDFH)
		{
			lGNAPJJOONK.CBIMAIIILPB.Add(item2.Key, (uint)item2.Value);
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lGNAPJJOONK, JJKNCOLEFOO);
	}

	public CAGJJEPHEDN PJLPKNLMIEL(uint CNIAKPFKFJF)
	{
		OCBPJDFGEAP.TryGetValue(CNIAKPFKFJF, out var value);
		return value;
	}

	private void IENDFEJCKAD(DHIDHKENBKA LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL.FHIJJKLFAHG == DFEOIGMPEBP && LLHOLOLDGHL.HGECGHMPGJA == 21004)
		{
			HDMOJMJNJHN.set_Item(LLHOLOLDGHL.AHLAFIEFBED, LLHOLOLDGHL.NGBCLNIBILH);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FDHMBKNADLP>(AFKDMDMGOAJ.MsgScShootspaceInfo, NBIIBHNFFKH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PNMGNPLOMNB>(AFKDMDMGOAJ.MsgScShootspaceStart, HKEHGGLEONO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AEFGFHKAMFO>(AFKDMDMGOAJ.MsgScShootspaceFinish, JFDLKCDMBCC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<INFAHKLHLPC>(AFKDMDMGOAJ.MsgScShootspaceGetTalent, LFPNMHDOPBL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DHIDHKENBKA>(AFKDMDMGOAJ.MsgScThemeMiniGameRank, IENDFEJCKAD);
	}

	private void LFPNMHDOPBL(INFAHKLHLPC BPNAMLNEDMJ)
	{
		FGJIMDMJBCA = BPNAMLNEDMJ.DNDNKIGPCDN;
		BOFNGIOMHLH = BPNAMLNEDMJ.OJFBPEDLJJL;
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL++;
	}

	public void IMEGHNEPCDK(PMFHCFENMKK.DKCFJJKBLNO.KHGNPCLMOCH OIALAHJEHLH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PMFHCFENMKK pMFHCFENMKK = new PMFHCFENMKK();
		pMFHCFENMKK.FHIJJKLFAHG = DFEOIGMPEBP;
		pMFHCFENMKK.HGECGHMPGJA = 21004u;
		pMFHCFENMKK.AHLAFIEFBED = OIALAHJEHLH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pMFHCFENMKK, JJKNCOLEFOO);
	}

	private bool OOGIBBBBGMB(int AFAIAHOHDHJ, int LMOJOLOLOCJ)
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private void HKEHGGLEONO(PNMGNPLOMNB BPNAMLNEDMJ)
	{
		KFAKHCCMJAB = true;
	}

	public void HIEEPMPIBJD()
	{
		Singleton<LLDABKLNGOM>.Instance.GLLJGALMNPL = 0;
		HDMOJMJNJHN.Clear();
	}

	public bool CEDMPEGLDOL()
	{
		return EAINKKNMLJL;
	}

	public bool IOBLFHPEKND(uint GPOJNFLOMPO)
	{
		CAGJJEPHEDN value;
		return ADDFOGBELDL.TryGetValue(GPOJNFLOMPO, out value);
	}

	public int PMGMDEBIKAH()
	{
		MKBBJLLPMEG dataById = LKPKEOCIFAI.AGLDECIDLJE.GetDataById(DFDPHAEAPJB.LHNKFCFEPCO);
		if (dataById == null)
		{
			return 0;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (!JHDKHAFLIGB(repeatedField[i]))
			{
				return i;
			}
		}
		return repeatedField.Count - 1;
	}

	public bool JHDKHAFLIGB(uint EGKGCKCLHHJ)
	{
		return FGJIMDMJBCA.Contains(EGKGCKCLHHJ);
	}

	public uint LHMGHKEBGDK()
	{
		uint num = 0u;
		for (int i = 0; i < DPOJDKCOLCA.MMDABBJGEAC.Count; i++)
		{
			CAGJJEPHEDN cAGJJEPHEDN = HAMLDOFDENP(DPOJDKCOLCA.MMDABBJGEAC[i]);
			if (cAGJJEPHEDN != null)
			{
				num = ((num > cAGJJEPHEDN.JPHBINHCMEL) ? num : cAGJJEPHEDN.JPHBINHCMEL);
			}
		}
		return num;
	}

	public void DBDGJFMOLEF(bool COANFGPBGMC)
	{
		EAINKKNMLJL = COANFGPBGMC;
	}
}
