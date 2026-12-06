using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class IKDBLFHJGFF : ACLOOMKNCEL, DAOMBDEIFKC, MHKMNHAKMMM, KJKCOMAABEA
{
	public DJOJAPOJINB ODILHHICAGF;

	public AOKPPIFJFIJ MOCLJKCGHGG;

	public PBFKFALPJKI IINGBEFLKOP;

	public GJDNHCMFAEK MPPNEFAECAM;

	public MNFOGIFKOMN BKKJCDBOPJP;

	public IPDHDEGMIPC BLLHJBNHJEN;

	public FPPBKMKHCGN FJODKCKJEPA;

	public NBMHLPPGPAM KEDJINKIKOB;

	public HCPMOGELLNF EANIENBEPFF;

	public OJCAPNKKNKM HMOJAGLOFOI;

	public KIKOMEADHCL ABPEAMBGDBJ;

	public DMHOIDICDMP PJIODNIEEJE;

	public KJHDHKBNIMH CCNOHIFFMGK;

	public FBGFCNGGCJK CFLLNCDLFIH;

	public IJGDCNGANCO PMPHOMFNCLM;

	public NKDJJMGAOHH ODAIDEOHNPF;

	public CHFBEHHOOLJ KCLLOFEFEBG;

	public NHAEPHIFDOO FBAPBFLANIC;

	public JNNOHDBODEI FOAKIILGHAI;

	public IPABEJHBEAO KFBBMNDIACM;

	public ILLBLHHCGGD EGKEKKJBGJJ;

	public KKMFILMNMEC FJDIDDPIMAC;

	public BKNOGGCDICF MBDGMCPECPN;

	public DENFPAAICAL NBMFAAGPFLD;

	public AKBIIFKAPLM HBBBNIIFLLA;

	public DIOACDAKBMG KMKILHIDGLA;

	public OGMCBPGPKKN FKMFDKOINEO;

	public CMNEOAKAFMC OFHDJHNAEFC;

	public BEJFBMMBNKJ AAKBGBJPPKP;

	public NNLGHKEADFJ IAMKDDFIKBI;

	public BGLBKJAADMG HBGBMHBDPGK;

	public OHANJMJDHJN IGLMKANCNGE;

	public NMHIMGJJDFL HJHGOENENMG;

	public MKPOPBHHBGH NGGEHDPCHKP;

	public CFGKJIDFFLN MNBPAODDDJG;

	[CompilerGenerated]
	private BDMBBEEBBJP GNHCMGBLKCJ__BackingField;

	protected GameObject NMNGGKPJHLD;

	private Vector3 PIFNOCONPBJ = Vector3.one;

	private float MPGKAOFAEMI = 1f;

	private Queue<JHBBJCFBLBE> DILHLAJGMPK = new Queue<JHBBJCFBLBE>(10);

	[CompilerGenerated]
	private readonly JHONOGNKKLI INHGIJMLJBO__BackingField;

	private DzEntityMono PPHCLIAOENL;

	private LODCustomGroup EGMNGJHACHK;

	public BDMBBEEBBJP MAOHHLJACDI
	{
		[CompilerGenerated]
		get
		{
			return GNHCMGBLKCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHCMGBLKCJ__BackingField = value;
		}
	}

	public JHONOGNKKLI GCKMBLNNGPO
	{
		[CompilerGenerated]
		get
		{
			return INHGIJMLJBO__BackingField;
		}
	}

	public OMBGDGCFJPF KEKHHLLMHOM => DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl);

	public HGGFJMJPJKF GDILGDJLAPC => DABMFHCKJLB<HGGFJMJPJKF>(OJBOOLFJPHN.DzRagDollComp);

	public Transform FMFKPIGFEJD
	{
		get
		{
			try
			{
				if (null == NMNGGKPJHLD)
				{
					NMNGGKPJHLD = ECFIMKGGDPN();
				}
				return NMNGGKPJHLD.transform;
			}
			catch (Exception ex)
			{
				NMNGGKPJHLD = ECFIMKGGDPN();
				ICGIBJMKKJL.HCACLDKOOCC("SafeTransform 安全获取节点失败,产生一个新的节点,该节点容易导致显示异常 name = {0} error = {}", NMNGGKPJHLD.name, ex.ToString());
				return NMNGGKPJHLD.transform;
			}
		}
	}

	public GameObject PECNJHLPLBO
	{
		get
		{
			if (null == NMNGGKPJHLD)
			{
				NMNGGKPJHLD = ECFIMKGGDPN();
			}
			return NMNGGKPJHLD;
		}
	}

	private void DFFANPOFEMI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC != GNGCBBDALLC.SetIsCovered)
		{
			return;
		}
		if (KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC))
		{
			FMACDHPGLKN(GMBCPLHBDMI.DzDecoEffectComp);
			return;
		}
		OKGMDDMBDBM oKGMDDMBDBM = MAOHHLJACDI.EECLMFDFDOC.AKFBPHIKGDJ.FBAIFJBOFDO;
		if (oKGMDDMBDBM != null)
		{
			CHFBEHHOOLJ cHFBEHHOOLJ = GCKMBLNNGPO.DGNOIAMIIEE<CHFBEHHOOLJ>(GMBCPLHBDMI.DzDecoEffectComp);
			cHFBEHHOOLJ.KLILEMFNENK(oKGMDDMBDBM);
			cHFBEHHOOLJ.GALMANNLBNI();
		}
	}

	private void DJKBHEPMEBF(KJHCBGLKHPJ EIKBPCDDPBM)
	{
		if (EIKBPCDDPBM is DJOJAPOJINB oDILHHICAGF)
		{
			ODILHHICAGF = oDILHHICAGF;
		}
		else if (EIKBPCDDPBM is AOKPPIFJFIJ mOCLJKCGHGG)
		{
			MOCLJKCGHGG = mOCLJKCGHGG;
		}
		else if (EIKBPCDDPBM is PBFKFALPJKI iINGBEFLKOP)
		{
			IINGBEFLKOP = iINGBEFLKOP;
		}
		else if (EIKBPCDDPBM is GJDNHCMFAEK mPPNEFAECAM)
		{
			MPPNEFAECAM = mPPNEFAECAM;
		}
		else if (EIKBPCDDPBM is MNFOGIFKOMN bKKJCDBOPJP)
		{
			BKKJCDBOPJP = bKKJCDBOPJP;
		}
		else if (EIKBPCDDPBM is IPDHDEGMIPC bLLHJBNHJEN)
		{
			BLLHJBNHJEN = bLLHJBNHJEN;
		}
		else if (EIKBPCDDPBM is FPPBKMKHCGN fJODKCKJEPA)
		{
			FJODKCKJEPA = fJODKCKJEPA;
		}
		else if (EIKBPCDDPBM is NBMHLPPGPAM kEDJINKIKOB)
		{
			KEDJINKIKOB = kEDJINKIKOB;
		}
		else if (EIKBPCDDPBM is HCPMOGELLNF eANIENBEPFF)
		{
			EANIENBEPFF = eANIENBEPFF;
		}
		else if (EIKBPCDDPBM is OJCAPNKKNKM hMOJAGLOFOI)
		{
			HMOJAGLOFOI = hMOJAGLOFOI;
		}
		else if (EIKBPCDDPBM is KIKOMEADHCL aBPEAMBGDBJ)
		{
			ABPEAMBGDBJ = aBPEAMBGDBJ;
		}
		else if (EIKBPCDDPBM is DMHOIDICDMP pJIODNIEEJE)
		{
			PJIODNIEEJE = pJIODNIEEJE;
		}
		else if (EIKBPCDDPBM is KJHDHKBNIMH cCNOHIFFMGK)
		{
			CCNOHIFFMGK = cCNOHIFFMGK;
		}
		else if (EIKBPCDDPBM is FBGFCNGGCJK cFLLNCDLFIH)
		{
			CFLLNCDLFIH = cFLLNCDLFIH;
		}
		else if (EIKBPCDDPBM is IJGDCNGANCO pMPHOMFNCLM)
		{
			PMPHOMFNCLM = pMPHOMFNCLM;
		}
		else if (EIKBPCDDPBM is NKDJJMGAOHH oDAIDEOHNPF)
		{
			ODAIDEOHNPF = oDAIDEOHNPF;
		}
		else if (EIKBPCDDPBM is CHFBEHHOOLJ kCLLOFEFEBG)
		{
			KCLLOFEFEBG = kCLLOFEFEBG;
		}
		else if (EIKBPCDDPBM is NHAEPHIFDOO fBAPBFLANIC)
		{
			FBAPBFLANIC = fBAPBFLANIC;
		}
		else if (EIKBPCDDPBM is JNNOHDBODEI fOAKIILGHAI)
		{
			FOAKIILGHAI = fOAKIILGHAI;
		}
		else if (EIKBPCDDPBM is IPABEJHBEAO kFBBMNDIACM)
		{
			KFBBMNDIACM = kFBBMNDIACM;
		}
		else if (EIKBPCDDPBM is ILLBLHHCGGD eGKEKKJBGJJ)
		{
			EGKEKKJBGJJ = eGKEKKJBGJJ;
		}
		else if (EIKBPCDDPBM is KKMFILMNMEC fJDIDDPIMAC)
		{
			FJDIDDPIMAC = fJDIDDPIMAC;
		}
		else if (EIKBPCDDPBM is BKNOGGCDICF mBDGMCPECPN)
		{
			MBDGMCPECPN = mBDGMCPECPN;
		}
		else if (EIKBPCDDPBM is DENFPAAICAL nBMFAAGPFLD)
		{
			NBMFAAGPFLD = nBMFAAGPFLD;
		}
		else if (EIKBPCDDPBM is AKBIIFKAPLM hBBBNIIFLLA)
		{
			HBBBNIIFLLA = hBBBNIIFLLA;
		}
		else if (EIKBPCDDPBM is DIOACDAKBMG kMKILHIDGLA)
		{
			KMKILHIDGLA = kMKILHIDGLA;
		}
		else if (EIKBPCDDPBM is OGMCBPGPKKN fKMFDKOINEO)
		{
			FKMFDKOINEO = fKMFDKOINEO;
		}
		else if (EIKBPCDDPBM is CMNEOAKAFMC oFHDJHNAEFC)
		{
			OFHDJHNAEFC = oFHDJHNAEFC;
		}
		else if (EIKBPCDDPBM is BEJFBMMBNKJ aAKBGBJPPKP)
		{
			AAKBGBJPPKP = aAKBGBJPPKP;
		}
		else if (EIKBPCDDPBM is NNLGHKEADFJ iAMKDDFIKBI)
		{
			IAMKDDFIKBI = iAMKDDFIKBI;
		}
		else if (EIKBPCDDPBM is BGLBKJAADMG hBGBMHBDPGK)
		{
			HBGBMHBDPGK = hBGBMHBDPGK;
		}
		else if (EIKBPCDDPBM is OHANJMJDHJN iGLMKANCNGE)
		{
			IGLMKANCNGE = iGLMKANCNGE;
		}
		else if (EIKBPCDDPBM is NMHIMGJJDFL hJHGOENENMG)
		{
			HJHGOENENMG = hJHGOENENMG;
		}
		else if (EIKBPCDDPBM is MKPOPBHHBGH nGGEHDPCHKP)
		{
			NGGEHDPCHKP = nGGEHDPCHKP;
		}
	}

	public T DABMFHCKJLB<T>(GMBCPLHBDMI DKAEPOJLGIC) where T : KJHCBGLKHPJ
	{
		JHONOGNKKLI jHONOGNKKLI = GCKMBLNNGPO;
		if (jHONOGNKKLI == null)
		{
			return null;
		}
		return jHONOGNKKLI.HFDJAMHIMAA<T>(DKAEPOJLGIC);
	}

	private void LMCMDHILJAH()
	{
		Transform transform = ENIBDIEHGGO.transform;
		Transform transform2 = (transform.parent = FMFKPIGFEJD.transform);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.zero;
		switch (MAOHHLJACDI.EOOGFICNNAN)
		{
		case CCPAMCMKACC.Character:
			if (MAOHHLJACDI.BINOPALHLCI)
			{
				transform2.SetAsFirstSibling();
				PDCFIGGCOMI.IMEHFOJFKKB.ANOPBEOKMPD(transform2);
			}
			transform2.parent = DarkGameRoot.Ins.PlayerRoot.transform;
			break;
		case CCPAMCMKACC.Monster:
			transform2.parent = DarkGameRoot.Ins.MonsterRoot.transform;
			break;
		case CCPAMCMKACC.Car:
			transform2.parent = DarkGameRoot.Ins.DzCarRoot.transform;
			break;
		case CCPAMCMKACC.InteractObj:
			transform2.parent = DarkGameRoot.Ins.DecoRoot.transform;
			break;
		}
		transform2.SetSiblingIndex(1);
	}

	public T OMKOFFPGBEH<T>() where T : MonoBehaviour, new()
	{
		if (!HKIAHPPIIPP)
		{
			return null;
		}
		if (PPHCLIAOENL.FAFIHCMNGNK<T>(out var EAPNOODLPDG))
		{
			return EAPNOODLPDG;
		}
		return PPHCLIAOENL.gameObject.AddComponent<T>();
	}

	public T FLJLBNNPAIP<T>(OJBOOLFJPHN PAPJDGEPNMB, bool OIEOHPEEMKO = true) where T : PHGABEONBPO, new()
	{
		if (!HKIAHPPIIPP)
		{
			return null;
		}
		if (null == PPHCLIAOENL)
		{
			if (!OIEOHPEEMKO)
			{
				LoggerHelper.Error($"entityV is NULL 可能是调用时机有问题 uid = {MAOHHLJACDI.EJNJEKKMDMC}");
			}
			return null;
		}
		return PPHCLIAOENL.FLJLBNNPAIP<T>(PAPJDGEPNMB);
	}

	public T MFHMFNGOOHD<T>(GMBCPLHBDMI DKAEPOJLGIC) where T : KJHCBGLKHPJ, new()
	{
		T val = GCKMBLNNGPO.KDKIIMDDIBM<T>(DKAEPOJLGIC);
		val.DNGOOEBKGBL(this);
		DJKBHEPMEBF(val);
		return val;
	}

	protected GameObject ECFIMKGGDPN()
	{
		NMNGGKPJHLD = DMAIBPDOCDD.MKPNHFOJINC.ECFIMKGGDPN();
		NMNGGKPJHLD.transform.name = $"VirtualPoint_s{MAOHHLJACDI.EJNJEKKMDMC}_c{MAOHHLJACDI.JIKEGFMPGMP}";
		AAKBGBJPPKP.LAJIBDAFMOA(NGFAJNGIJAP: true);
		return NMNGGKPJHLD;
	}

	[CompilerGenerated]
	private void KLKELJILEFE()
	{
		OGAJPHOPEJG();
		MOCLJKCGHGG?.OEADHDMLFNI(NGFAJNGIJAP: true);
	}

	public void NAPLFOBOJHH()
	{
		AAKBGBJPPKP.LAJIBDAFMOA(NGFAJNGIJAP: true);
	}

	public bool KABMFOHBPCK<T>(out T[] COAFHLEADCK) where T : Component
	{
		if (!HKIAHPPIIPP)
		{
			COAFHLEADCK = null;
			return false;
		}
		COAFHLEADCK = PPHCLIAOENL.gameObject.GetComponentsInChildren<T>();
		return true;
	}

	public T DABMFHCKJLB<T>() where T : KJHCBGLKHPJ
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out GMBCPLHBDMI DADOPOJBBPO))
		{
			JHONOGNKKLI jHONOGNKKLI = GCKMBLNNGPO;
			if (jHONOGNKKLI == null)
			{
				return null;
			}
			return jHONOGNKKLI.HFDJAMHIMAA<T>(DADOPOJBBPO);
		}
		return null;
	}

	protected override void MHEEICBDOEE()
	{
		PPHCLIAOENL?.Reset();
		if ((bool)ENIBDIEHGGO)
		{
			ENIBDIEHGGO.transform.localScale = Vector3.one;
			ReplaceableModel component = ENIBDIEHGGO.GetComponent<ReplaceableModel>();
			component?.GCOIBHGFMOC();
			component?.MPAKJOFPDHC();
		}
		MBDGMCPECPN?.HPMDBKKFOHO(this);
		GCKMBLNNGPO?.DJGIEFHKCNL((HJMBKBNJAML stateChange, IKDBLFHJGFF vh) =>
		{
			stateChange.LBDLCCAFBDM(vh);
		}, this);
		MAOHHLJACDI?.CJGOBGKHPBN();
	}

	public Vector3 FMCKIKEBBJJ()
	{
		if (!ENIBDIEHGGO)
		{
			return MAOHHLJACDI.COAJIAIFHLN.KJHBGFCCFCE;
		}
		return ENIBDIEHGGO.transform.forward;
	}

	public IKDBLFHJGFF(BDMBBEEBBJP MAOHHLJACDI)
	{
		MNBPAODDDJG = MAOHHLJACDI.MNBPAODDDJG;
		this.MAOHHLJACDI = MAOHHLJACDI;
		INHGIJMLJBO__BackingField = new JHONOGNKKLI(this);
		MFHMFNGOOHD<BEJFBMMBNKJ>(GMBCPLHBDMI.DzUnitMoverVHComp);
		MFHMFNGOOHD<CMNEOAKAFMC>(GMBCPLHBDMI.DzUnitMaterialVHComp);
	}

	public void HMEMJBACNBC(int JJDBINEHHEK = 1)
	{
		if (null == ENIBDIEHGGO)
		{
			return;
		}
		EGMNGJHACHK = ENIBDIEHGGO.GetComponent<LODCustomGroup>();
		if ((bool)EGMNGJHACHK)
		{
			MBDGMCPECPN?.BPCMGOPACGG(this);
			EGMNGJHACHK.FMIGCLBEFLP(JJDBINEHHEK, BOGLNCMNGGG: true, EEDDFJCHJJD: false, () =>
			{
				OGAJPHOPEJG();
				MOCLJKCGHGG?.OEADHDMLFNI(NGFAJNGIJAP: true);
			});
			EGMNGJHACHK.FOILKELLMPC(JJDBINEHHEK);
		}
	}

	public void FMACDHPGLKN(GMBCPLHBDMI DKAEPOJLGIC)
	{
		KJHCBGLKHPJ eIKBPCDDPBM = GCKMBLNNGPO.HFDJAMHIMAA(DKAEPOJLGIC);
		GCKMBLNNGPO.BBLFBNKGGFJ(DKAEPOJLGIC);
		AEJJNIADODJ(eIKBPCDDPBM);
	}

	public Vector3 EKJFIIHOJHE()
	{
		return FMFKPIGFEJD.position;
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
		if (MAOHHLJACDI.ILBCCJGNAGL)
		{
			return;
		}
		GCKMBLNNGPO?.DJGIEFHKCNL((DAOMBDEIFKC com, float _deltaTime) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}, PHLIBECGKMO);
	}

	public void MFHMFNGOOHD<T>(T EIKBPCDDPBM) where T : KJHCBGLKHPJ, new()
	{
		GCKMBLNNGPO.KDKIIMDDIBM(EIKBPCDDPBM);
	}

	public sealed override bool FPNPPHIPMGF(bool HAMJCPFIONN)
	{
		return base.FPNPPHIPMGF(HAMJCPFIONN);
	}

	public void IAOCJCILBJF(float PHLIBECGKMO)
	{
		if (!MAOHHLJACDI.ILBCCJGNAGL)
		{
			GCKMBLNNGPO?.DJGIEFHKCNL((MHKMNHAKMMM com, float _deltaTime) =>
			{
				com.IAOCJCILBJF(_deltaTime);
			}, PHLIBECGKMO);
		}
	}

	public Vector3 DACBCIOGCBL()
	{
		if (!MPLBMOBPADA(out var _))
		{
			return AAKBGBJPPKP.DAPGPDGCICH();
		}
		if (!ILMDGPGDHBI(PIMILFHPNJI.NameplateNode, out var DBJOIDADKOE))
		{
			return AAKBGBJPPKP.DAPGPDGCICH();
		}
		return DBJOIDADKOE.position;
	}

	public T DABMFHCKJLB<T>(OJBOOLFJPHN PAPJDGEPNMB) where T : PHGABEONBPO, new()
	{
		if (null == PPHCLIAOENL)
		{
			return null;
		}
		return PPHCLIAOENL.DABMFHCKJLB<T>(PAPJDGEPNMB);
	}

	public bool ILMDGPGDHBI(PIMILFHPNJI KGMKPMJLHDC, out Transform DBJOIDADKOE)
	{
		if (!PPHCLIAOENL)
		{
			DBJOIDADKOE = null;
			return false;
		}
		KKKOHFJJMHL kKKOHFJJMHL = PPHCLIAOENL.DABMFHCKJLB<KKKOHFJJMHL>(OJBOOLFJPHN.DzEntityLgpComp);
		if (kKKOHFJJMHL == null)
		{
			DBJOIDADKOE = PPHCLIAOENL.transform;
			return true;
		}
		return kKKOHFJJMHL.NKILJLHMNNJ(KGMKPMJLHDC, out DBJOIDADKOE);
	}

	public void HOABFKJIHLC(JHBBJCFBLBE IPGDKGJKDNO, bool JBKBEFKAHBC = false)
	{
		MAOHHLJACDI.IKGMFACKCPA(IPGDKGJKDNO);
	}

	public void KPMHBENFBAN(Vector3 NLEPJEHDPIN)
	{
		PIFNOCONPBJ = NLEPJEHDPIN;
		if (!(null == ENIBDIEHGGO))
		{
			ENIBDIEHGGO.transform.localScale = MPGKAOFAEMI * PIFNOCONPBJ;
		}
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (!MAOHHLJACDI.ILBCCJGNAGL)
		{
			GCKMBLNNGPO?.DJGIEFHKCNL((KJKCOMAABEA com, fix64 _deltaTime, fix64 _timeScale) =>
			{
				com.GMLIDEGFIOM(_deltaTime, _timeScale);
			}, PHLIBECGKMO, FFABEPFMOEI);
		}
	}

	public void HGFIAPNJGNE(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		NNLGHKEADFJ nNLGHKEADFJ = GCKMBLNNGPO.HFDJAMHIMAA<NNLGHKEADFJ>(GMBCPLHBDMI.DzDecoPerformLocker);
		if (nNLGHKEADFJ != null && nNLGHKEADFJ.EOILNEPGHDJ(ref IPGDKGJKDNO))
		{
			return;
		}
		if (!string.IsNullOrEmpty(BEDLNMOFOIA) && !HKIAHPPIIPP)
		{
			DILHLAJGMPK.Enqueue(IPGDKGJKDNO);
			return;
		}
		DFFANPOFEMI(ref IPGDKGJKDNO);
		GCKMBLNNGPO?.DJGIEFHKCNL((IAOOPEPOJDO receiveCommand, JHBBJCFBLBE _command) =>
		{
			receiveCommand.PMJGEMOPFGI(ref _command);
		}, IPGDKGJKDNO);
	}

	public void OGAJPHOPEJG()
	{
		if (null == ENIBDIEHGGO)
		{
			return;
		}
		if (OFHDJHNAEFC == null)
		{
			MFHMFNGOOHD<CMNEOAKAFMC>(GMBCPLHBDMI.DzUnitMaterialVHComp);
		}
		if (OFHDJHNAEFC != null)
		{
			OFHDJHNAEFC.GGMBBFPLMHH();
			OFHDJHNAEFC.MGLNPIEHINE(ENIBDIEHGGO, MAOHHLJACDI.OLGJBGFCDGK(), MAOHHLJACDI.NGNJMLIIABL());
			if (MAOHHLJACDI.BINOPALHLCI)
			{
				OFHDJHNAEFC.HKALNJECLMP(!MAOHHLJACDI.KKKBKLLKJJN.PLMDNFIBIJF(HALJAIKBOBG.StealthMode));
			}
		}
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		MAOHHLJACDI.IBIFHHAAPMB(KOIOGLNOFPH: true);
		MAOHHLJACDI.CPEILANIBLM(this);
		MAOHHLJACDI.OEGANBPHKJN(this);
		GCKMBLNNGPO.DJGIEFHKCNL((HJMBKBNJAML stateChange, IKDBLFHJGFF vh) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (ushort)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
			/*Error near IL_0004: Unknown opcode: 0xE6*/;
		}, this);
		HMEMJBACNBC();
		while (DILHLAJGMPK.Count > 0)
		{
			JHBBJCFBLBE iPGDKGJKDNO = DILHLAJGMPK.Dequeue();
			HOABFKJIHLC(iPGDKGJKDNO, JBKBEFKAHBC: true);
		}
		DBFNAPFGDDE(HBEDBKCMDME.AMOAJNLPBCK(MAOHHLJACDI.JOHAFKBDFPB.OACGCJKMEEC), EBBOKNPMCDD: true);
		DBFNAPFGDDE(HBEDBKCMDME.EOEHNBDNEHN(MNBPAODDDJG.INNDIKKINDJ.AEGDKGKFIEC() * 0.01f), EBBOKNPMCDD: true);
		DBFNAPFGDDE(HBEDBKCMDME.BMKHKCLJPMK(MAOHHLJACDI.MOMHFPHDGEO.DHJPNEAFOLG.AEGDKGKFIEC()), EBBOKNPMCDD: true);
	}

	public fixV3 BLJNCBJEJJE()
	{
		return fixV3.EPKDOJLJKKD(FMFKPIGFEJD.position.NMDAOPHMADH(), fix64.MEKONCAOKFG(100));
	}

	public override bool PCBBFPHFMNJ(bool HAMJCPFIONN)
	{
		MPGKAOFAEMI = (HAMJCPFIONN ? 1f : 0f);
		if (!HKIAHPPIIPP || null == ENIBDIEHGGO)
		{
			return false;
		}
		if (HAMJCPFIONN)
		{
			FPNPPHIPMGF(HAMJCPFIONN: true);
		}
		ENIBDIEHGGO.transform.localScale = PIFNOCONPBJ * MPGKAOFAEMI;
		return true;
	}

	private void AEJJNIADODJ(KJHCBGLKHPJ EIKBPCDDPBM)
	{
		if (EIKBPCDDPBM is DJOJAPOJINB)
		{
			ODILHHICAGF = null;
		}
		else if (EIKBPCDDPBM is AOKPPIFJFIJ)
		{
			MOCLJKCGHGG = null;
		}
		else if (EIKBPCDDPBM is PBFKFALPJKI)
		{
			IINGBEFLKOP = null;
		}
		else if (EIKBPCDDPBM is GJDNHCMFAEK)
		{
			MPPNEFAECAM = null;
		}
		else if (EIKBPCDDPBM is MNFOGIFKOMN)
		{
			BKKJCDBOPJP = null;
		}
		else if (EIKBPCDDPBM is IPDHDEGMIPC)
		{
			BLLHJBNHJEN = null;
		}
		else if (EIKBPCDDPBM is FPPBKMKHCGN)
		{
			FJODKCKJEPA = null;
		}
		else if (EIKBPCDDPBM is NBMHLPPGPAM)
		{
			KEDJINKIKOB = null;
		}
		else if (EIKBPCDDPBM is HCPMOGELLNF)
		{
			EANIENBEPFF = null;
		}
		else if (EIKBPCDDPBM is OJCAPNKKNKM)
		{
			HMOJAGLOFOI = null;
		}
		else if (EIKBPCDDPBM is KIKOMEADHCL)
		{
			ABPEAMBGDBJ = null;
		}
		else if (EIKBPCDDPBM is DMHOIDICDMP)
		{
			PJIODNIEEJE = null;
		}
		else if (EIKBPCDDPBM is KJHDHKBNIMH)
		{
			CCNOHIFFMGK = null;
		}
		else if (EIKBPCDDPBM is FBGFCNGGCJK)
		{
			CFLLNCDLFIH = null;
		}
		else if (EIKBPCDDPBM is IJGDCNGANCO)
		{
			PMPHOMFNCLM = null;
		}
		else if (EIKBPCDDPBM is NKDJJMGAOHH)
		{
			ODAIDEOHNPF = null;
		}
		else if (EIKBPCDDPBM is CHFBEHHOOLJ)
		{
			KCLLOFEFEBG = null;
		}
		else if (EIKBPCDDPBM is NHAEPHIFDOO)
		{
			FBAPBFLANIC = null;
		}
		else if (EIKBPCDDPBM is JNNOHDBODEI)
		{
			FOAKIILGHAI = null;
		}
		else if (EIKBPCDDPBM is IPABEJHBEAO)
		{
			KFBBMNDIACM = null;
		}
		else if (EIKBPCDDPBM is ILLBLHHCGGD)
		{
			EGKEKKJBGJJ = null;
		}
		else if (EIKBPCDDPBM is KKMFILMNMEC)
		{
			FJDIDDPIMAC = null;
		}
		else if (EIKBPCDDPBM is BKNOGGCDICF)
		{
			MBDGMCPECPN = null;
		}
		else if (EIKBPCDDPBM is DENFPAAICAL)
		{
			NBMFAAGPFLD = null;
		}
		else if (EIKBPCDDPBM is AKBIIFKAPLM)
		{
			HBBBNIIFLLA = null;
		}
		else if (EIKBPCDDPBM is DIOACDAKBMG)
		{
			KMKILHIDGLA = null;
		}
		else if (EIKBPCDDPBM is OGMCBPGPKKN)
		{
			FKMFDKOINEO = null;
		}
		else if (EIKBPCDDPBM is CMNEOAKAFMC)
		{
			OFHDJHNAEFC = null;
		}
		else if (EIKBPCDDPBM is BEJFBMMBNKJ)
		{
			AAKBGBJPPKP = null;
		}
		else if (EIKBPCDDPBM is NNLGHKEADFJ)
		{
			IAMKDDFIKBI = null;
		}
		else if (EIKBPCDDPBM is BGLBKJAADMG)
		{
			HBGBMHBDPGK = null;
		}
		else if (EIKBPCDDPBM is OHANJMJDHJN)
		{
			IGLMKANCNGE = null;
		}
		else if (EIKBPCDDPBM is NMHIMGJJDFL)
		{
			HJHGOENENMG = null;
		}
		else if (EIKBPCDDPBM is MKPOPBHHBGH)
		{
			NGGEHDPCHKP = null;
		}
	}

	public override void BGEOHDGJPOC()
	{
		base.BGEOHDGJPOC();
		BKGNHDEHBPE();
		GCKMBLNNGPO?.Destroy();
	}

	protected void BKGNHDEHBPE()
	{
		if ((bool)NMNGGKPJHLD)
		{
			DMAIBPDOCDD.MKPNHFOJINC.HNIBJBAELML(NMNGGKPJHLD);
		}
	}

	public void LPGHBBNLIFA()
	{
		GCKMBLNNGPO.EEOPEAFLOCC();
	}

	protected sealed override void BHIBONAEDFM(GameObject LLJMDMEOLKJ)
	{
		PPHCLIAOENL = LLJMDMEOLKJ.GGIKAPJFCNL<DzEntityMono>();
		FMFKPIGFEJD.name = MAOHHLJACDI.KDNGOJBGBPC.OIHEGFCFBPG;
		PPHCLIAOENL.PKHOAFBMKJM((MAOHHLJACDI.EJNJEKKMDMC != 0) ? MAOHHLJACDI.EJNJEKKMDMC : MAOHHLJACDI.JIKEGFMPGMP);
		PPHCLIAOENL.KEAFIJMCBLI(BEDLNMOFOIA);
		PPHCLIAOENL.ACHFFPBFLIM(HOABFKJIHLC);
		PPHCLIAOENL.MFBDLKLKIKA(CEFLAAABDFH);
		LMCMDHILJAH();
		KPMHBENFBAN(PIFNOCONPBJ);
		PCBBFPHFMNJ(HAMJCPFIONN: false);
		AAKBGBJPPKP?.LAJIBDAFMOA(NGFAJNGIJAP: true);
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (MAOHHLJACDI.ILBCCJGNAGL)
		{
			return;
		}
		GCKMBLNNGPO?.DJGIEFHKCNL((DAOMBDEIFKC com, float _deltaTime) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			_ = 524237274;
			/*Error: End of method reached without returning.*/;
		}, PHLIBECGKMO);
	}

	public void DBFNAPFGDDE(HBEDBKCMDME BLBAOLKJKLI, bool EBBOKNPMCDD = false)
	{
		if (HKIAHPPIIPP && (MAOHHLJACDI.KFBECIBMOEF == null || EBBOKNPMCDD || MAOHHLJACDI.KFBECIBMOEF.LBLJLJPFHBO.IOMFMLDBLNF()))
		{
			KEKHHLLMHOM?.DBFNAPFGDDE(in BLBAOLKJKLI);
		}
	}

	private void CEFLAAABDFH(Animator LDOKOOMOGGG)
	{
		try
		{
			FMFKPIGFEJD.position += LDOKOOMOGGG.deltaPosition;
			FMFKPIGFEJD.rotation *= LDOKOOMOGGG.deltaRotation;
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}
}
