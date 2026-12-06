using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDNMAOHGAJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint DONIJOKCEHD;

	private uint FPFGDLHHJLN;

	private MOHIIAGNJIK JGIKKMMFKMI;

	private RepeatedField<uint> FDGENNGNHCJ;

	private List<PGGFHNHAMHO> HCEOIFHBOCK;

	private List<uint> KMABDEECGHJ;

	private uint BOGELKDOFFE;

	private uint HEMBBKNPKOL;

	private PGGFHNHAMHO LFFOMINMJGC;

	private uint FHHLIBDOPCI;

	private List<AAMIONOAJFP> AICMGMFABMP;

	private List<MJHJCPICCOD> PAFOKIMEEOJ;

	private List<MJHJCPICCOD> LCFACLMJEDA;

	private uint ADGMPAMMJDH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LBEMKLOAPCD;

	private Text EJJKMFHPLEM;

	private Text KEIOHJEGDII;

	private Button GFKJCDIECBK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GGBAFAMJLIA;

	private TextFit OFCCBGCLMID;

	private Image PGKEADLMAEN;

	private RectTransform ICBMJKLPLII;

	private RectTransform KLDCLHCFNKC;

	private RectTransform BKEHLEKNBEJ;

	private Image JJKHNMONPCI;

	private Animator EOBHELMIIEL;

	private ScrollListChild MFFCNBHHFEH;

	private ScrollListChild EJBAFIEOODL;

	private Text NCNLOPFGEMM;

	private RectTransform CNEFFDBGHGP;

	private Text CHGEMFBHKCC;

	private Text CKLNKHJEKAD;

	private Image BPJJPBPALBC;

	private ScrollRect LODAJMEKMIC;

	private ScrollRect CKLAJKBAJCB;

	private Animation ADHAJPCGNNK;

	private RectTransform JKKGKOBPJIL;

	private ScrollListChild ICJIKHEHBDH;

	private void EDBGBNHHLFB(bool OLNJLCGMCGL, uint ANFAPADNNHF)
	{
		if (OLNJLCGMCGL)
		{
			JKKGKOBPJIL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			return;
		}
		bool eCACABAAFDJ = Singleton<HNKJJLDNLFI>.Instance.GGJPGDPDKMI(FPFGDLHHJLN, HEMBBKNPKOL, ANFAPADNNHF);
		JKKGKOBPJIL.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
	}

	private PGGFHNHAMHO FOBDIINPOMC()
	{
		uint num = IGDMBBHBHBE();
		PGGFHNHAMHO pGGFHNHAMHO = HCEOIFHBOCK.get_Item((int)(num - 1));
		uint eGFHHKANAJM = pGGFHNHAMHO.HJAFIBKLGHB();
		uint num2 = Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(FPFGDLHHJLN, eGFHHKANAJM);
		if (FNCOAHGDLBB.BIGNPJFNKAP >= 0 && num2 != 1)
		{
			pGGFHNHAMHO = HCEOIFHBOCK.get_Item((int)FNCOAHGDLBB.BIGNPJFNKAP);
		}
		return pGGFHNHAMHO;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		HNCJCJHNOML();
		Singleton<LMKIDGKIIJK>.Instance.CDBMFLNGDCK(1);
	}

	private void GOGOCDPLPFB()
	{
		if (Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN < 0)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimCombatMythicDifficultySelectionPanel);
			return;
		}
		MOHIIAGNJIK dataById = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(Singleton<HNKJJLDNLFI>.Instance.AHMKPEHKCBN);
		FPFGDLHHJLN = dataById.BJHIGAPDGBP;
		FNCOAHGDLBB.BIGNPJFNKAP = 0u;
		MPCNKJNKGOL(KNFHBMKMKGJ: true);
		ABHNPMLLOKN();
		PAJMOAMBHPK();
		MPDCJFHDLGO();
		LBCCEJJHPBL();
	}

	public HDNMAOHGAJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		DONIJOKCEHD = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void AOAFPAIKKFI()
	{
	}

	private void LGCCOMGEAOF()
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(FPFGDLHHJLN, HEMBBKNPKOL);
		bool cEBFNMDHFAA = num == 3 || num == 2;
		HFIMOAAKHJO dataById = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(BOGELKDOFFE);
		int num2 = 0;
		foreach (KeyValuePair<uint, uint> item in dataById.JLMBMBFEDOJ)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (LCFACLMJEDA.Count <= num2)
			{
				mJHJCPICCOD = new MJHJCPICCOD(ICJIKHEHBDH.GHHMGPGKEBD());
				LCFACLMJEDA.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = LCFACLMJEDA.get_Item(num2);
			}
			num2++;
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			mJHJCPICCOD.OEHACFHOMIH(cEBFNMDHFAA);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < HCEOIFHBOCK.Count; i++)
		{
			HCEOIFHBOCK.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < PAFOKIMEEOJ.Count; j++)
		{
			PAFOKIMEEOJ.get_Item(j).MHEEICBDOEE();
		}
		for (int k = 0; k < LCFACLMJEDA.Count; k++)
		{
			LCFACLMJEDA.get_Item(k).MHEEICBDOEE();
		}
		for (int l = 0; l < AICMGMFABMP.Count; l++)
		{
			AICMGMFABMP.get_Item(l).MHEEICBDOEE();
		}
		HCEOIFHBOCK.Clear();
		PAFOKIMEEOJ.Clear();
		LCFACLMJEDA.Clear();
		AICMGMFABMP.Clear();
		MODICEEOPPK();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.AddListener(1855u, JDLAMDPEGPP);
	}

	private void DJPDBBFCGCE(uint FHKKMEDHLEG)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(FHKKMEDHLEG);
		HHJMIOFNAOC dataById2 = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById.DABMILPHGHA);
		int count = dataById2.CJMNKOPNMGO.Count;
		if (count < AICMGMFABMP.Count)
		{
			for (int i = count; i < AICMGMFABMP.Count; i++)
			{
				AICMGMFABMP.get_Item(i).FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
		for (int j = 0; j < count; j++)
		{
			AAMIONOAJFP aAMIONOAJFP;
			if (AICMGMFABMP.Count <= j)
			{
				aAMIONOAJFP = new AAMIONOAJFP(MFFCNBHHFEH.GHHMGPGKEBD());
				AICMGMFABMP.Add(aAMIONOAJFP);
			}
			else
			{
				aAMIONOAJFP = AICMGMFABMP.get_Item(j);
			}
			aAMIONOAJFP.FPNPPHIPMGF(JLDANEKNAAH: true);
			KIGIFPPMDJM cLPIBAHMDDP = HOMJKCMHFCE.BCAMEMFLENF(dataById2.CJMNKOPNMGO[j]);
			aAMIONOAJFP.PKBKGFGNFBL(cLPIBAHMDDP, (int)dataById.BDJMJJMOJBK);
			aAMIONOAJFP.ONLKCBEJPPC(NMBFAHLNFFF: true);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1855u, JDLAMDPEGPP);
	}

	private void MBODBHLPKHN(uint DCNCKLOKFJM)
	{
	}

	private void FKIOBPLACNE(uint FHKKMEDHLEG)
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(FPFGDLHHJLN, HEMBBKNPKOL);
		bool flag = num == 3 || num == 2;
		JHCFGJPMEPJ jHCFGJPMEPJ = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(FHKKMEDHLEG).AGIAEBKPEIM;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (PAFOKIMEEOJ.Count <= i)
			{
				mJHJCPICCOD = new MJHJCPICCOD(EJBAFIEOODL.GHHMGPGKEBD());
				PAFOKIMEEOJ.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = PAFOKIMEEOJ.get_Item(i);
			}
			mJHJCPICCOD.OEFDOBHINHI(jHCFGJPMEPJ.OMLJOLDNBOE[i], (int)jHCFGJPMEPJ.DNKINNAGKKE[i], 0L);
			mJHJCPICCOD.OEHACFHOMIH(flag);
			mJHJCPICCOD.EJPEDHAFEKI(!flag);
		}
	}

	private void BMJDNIMFELC()
	{
		HFIMOAAKHJO dataById = LKPKEOCIFAI.CPLALEFHEIF.GetDataById(BOGELKDOFFE);
		OFCCBGCLMID.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BABDIEADNJA);
		LBEMKLOAPCD.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103113), dataById.OHKODDDLIOA);
		PGKEADLMAEN.sprite = APCFNMEIDEM.AFDBCCAENOM(dataById.IBODHPENJCF);
		List<uint> list = new List<uint>();
		uint item = dataById.PNNKFFJELIA;
		list.Add(item);
		uint num = 0u;
		uint num2 = list.get_Item((int)num);
		CHJMLOONCMJ dataById2 = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(num2);
		NCNLOPFGEMM.text = dataById2.MOBGCLOEIOB.EFBNCCHMFCE;
		FHHLIBDOPCI = num2;
		ADGMPAMMJDH = num;
		bool oLNJLCGMCGL = Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(FPFGDLHHJLN, HEMBBKNPKOL) == 0;
		DJPDBBFCGCE(num2);
		FKIOBPLACNE(num2);
		LGCCOMGEAOF();
		EDBGBNHHLFB(oLNJLCGMCGL, num);
		LOKHGPJDBPM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PAJMOAMBHPK()
	{
		for (int i = 0; i < FDGENNGNHCJ.Length; i++)
		{
			PGGFHNHAMHO pGGFHNHAMHO;
			if (HCEOIFHBOCK.Count <= i)
			{
				pGGFHNHAMHO = new PGGFHNHAMHO(GGBAFAMJLIA.GHHMGPGKEBD());
				pGGFHNHAMHO.FKMOPLFDHKC(PCOFIMAKGLP);
				HCEOIFHBOCK.Add(pGGFHNHAMHO);
			}
			else
			{
				pGGFHNHAMHO = HCEOIFHBOCK.get_Item(i);
			}
			pGGFHNHAMHO.PKBKGFGNFBL(FPFGDLHHJLN, FDGENNGNHCJ[i], i + 1);
		}
		GGBAFAMJLIA.transform.GetComponent<MonoScrollerFadeManager>().enabled = false;
		GGBAFAMJLIA.transform.GetComponent<MonoScrollerFadeManager>().enabled = true;
	}

	private uint IGDMBBHBHBE()
	{
		return Singleton<HNKJJLDNLFI>.Instance.IGDMBBHBHBE(FPFGDLHHJLN);
	}

	private void PCOFIMAKGLP(PGGFHNHAMHO OIAPNLFMIFI)
	{
		FNCOAHGDLBB.DAEFBPOGEKN = 0u;
		JMFONGPFNCO(OIAPNLFMIFI);
	}

	private void MPDCJFHDLGO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = (GameObject BPNAMLNEDMJ) =>
		{
			Singleton<FBMILMFLJFI>.Instance.NDIDHPIEHDH(FPFGDLHHJLN, HEMBBKNPKOL, ADGMPAMMJDH, FHHLIBDOPCI);
			Singleton<HNKJJLDNLFI>.Instance.JCLICCINMHO(FPFGDLHHJLN, HEMBBKNPKOL, ADGMPAMMJDH);
		};
	}

	private void PLKLLJFJABI()
	{
	}

	private void ABHNPMLLOKN()
	{
		EJJKMFHPLEM.text = JGIKKMMFKMI.KLBBPLLAAOO.EFBNCCHMFCE;
		KEIOHJEGDII.text = JGIKKMMFKMI.EAOFEBCIPEO.EFBNCCHMFCE;
		JJKHNMONPCI.sprite = APCFNMEIDEM.IPFGCIILFIL(JGIKKMMFKMI.NAIFMGHBAOK + "_Detail");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FPFGDLHHJLN = DONIJOKCEHD;
		MPCNKJNKGOL();
		GKFPBEPBIEJ();
		ABHNPMLLOKN();
		PAJMOAMBHPK();
		MPDCJFHDLGO();
		LBCCEJJHPBL();
		BKLNOBHICGJ();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LBEMKLOAPCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RecommendLv");
		EJJKMFHPLEM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopTitle");
		KEIOHJEGDII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TopContent");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GGBAFAMJLIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLeftList");
		OFCCBGCLMID = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_StageLevelContent");
		PGKEADLMAEN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_EnemyIcon");
		ICBMJKLPLII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_State");
		KLDCLHCFNKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_StateLock");
		BKEHLEKNBEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_StateFinish");
		JJKHNMONPCI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_TopBg");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		MFFCNBHHFEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Enemy");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		NCNLOPFGEMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskDesc");
		CNEFFDBGHGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TaskTitle");
		CHGEMFBHKCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageLevelType");
		CKLNKHJEKAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageLevelTypeDesc");
		BPJJPBPALBC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_StageLevelTypeBg");
		LODAJMEKMIC = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Enemy");
		CKLAJKBAJCB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Reward");
		ADHAJPCGNNK = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Info");
		JKKGKOBPJIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_TaskNewMark");
		ICJIKHEHBDH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mExtra_Content");
	}

	private void JDLAMDPEGPP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JGIKKMMFKMI.MOCPBJJIDNB == 1)
		{
			FPJNOAIKHCC();
		}
	}

	[CompilerGenerated]
	private void OPEBCJFBMBH(GameObject BPNAMLNEDMJ)
	{
		Singleton<FBMILMFLJFI>.Instance.NDIDHPIEHDH(FPFGDLHHJLN, HEMBBKNPKOL, ADGMPAMMJDH, FHHLIBDOPCI);
		Singleton<HNKJJLDNLFI>.Instance.JCLICCINMHO(FPFGDLHHJLN, HEMBBKNPKOL, ADGMPAMMJDH);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void JMFONGPFNCO(PGGFHNHAMHO OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			if (LFFOMINMJGC != null)
			{
				LFFOMINMJGC.OCJHPGDFPFE(NECKPKCEBJM: false);
			}
			OIAPNLFMIFI.OCJHPGDFPFE(NECKPKCEBJM: true);
			EOBHELMIIEL.SetTrigger("Tab_FadeIn");
			LFFOMINMJGC = OIAPNLFMIFI;
			BOGELKDOFFE = OIAPNLFMIFI.IBMACPLMEMD();
			HEMBBKNPKOL = OIAPNLFMIFI.HJAFIBKLGHB();
			FNCOAHGDLBB.BIGNPJFNKAP = OIAPNLFMIFI.HJAFIBKLGHB() - 1;
			BMJDNIMFELC();
		}
	}

	private void GLMMIMPMELF()
	{
	}

	[CompilerGenerated]
	private void ENDBLPCNAGG(object BLBAOLKJKLI)
	{
		GOGOCDPLPFB();
	}

	private void FPJNOAIKHCC()
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(103192), null, null, (object BLBAOLKJKLI) =>
		{
			GOGOCDPLPFB();
		});
	}

	private void GKFPBEPBIEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UISimCombatMythicDifficultySelectionPanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = (GameObject obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	private void MPCNKJNKGOL(bool KNFHBMKMKGJ = false)
	{
		uint num = Singleton<HNKJJLDNLFI>.Instance.IDIGOAEHHMK(DONIJOKCEHD);
		PKIOLEODKOH dataById = LKPKEOCIFAI.JLAIALLPIJH.GetDataById(num);
		JGIKKMMFKMI = LKPKEOCIFAI.DIIIDJKAMAD.GetDataById(DONIJOKCEHD);
		FDGENNGNHCJ = dataById.FGFDEEDIBAO;
		BOGELKDOFFE = 0u;
		HEMBBKNPKOL = 0u;
		LFFOMINMJGC = null;
		FHHLIBDOPCI = 0u;
		if (!KNFHBMKMKGJ)
		{
			HCEOIFHBOCK = new List<PGGFHNHAMHO>();
			KMABDEECGHJ = new List<uint>();
			AICMGMFABMP = new List<AAMIONOAJFP>();
			PAFOKIMEEOJ = new List<MJHJCPICCOD>();
			LCFACLMJEDA = new List<MJHJCPICCOD>();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LBCCEJJHPBL()
	{
		PGGFHNHAMHO pGGFHNHAMHO = FOBDIINPOMC();
		if (pGGFHNHAMHO != null)
		{
			JMFONGPFNCO(pGGFHNHAMHO);
		}
	}

	private void JFDGDBJLMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AOAFPAIKKFI();
	}

	private void LOKHGPJDBPM()
	{
		if (Singleton<HNKJJLDNLFI>.Instance.OCOIMFNOPNJ(FPFGDLHHJLN, HEMBBKNPKOL) == 0)
		{
			ICBMJKLPLII.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			KLDCLHCFNKC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BKEHLEKNBEJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			HNPDKPBBNJF.EJIOKCJNFOL(GFKJCDIECBK, JLDANEKNAAH: false);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(GFKJCDIECBK, JLDANEKNAAH: true);
			ICBMJKLPLII.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
	}

	private void HNCJCJHNOML()
	{
		int num = Singleton<HNKJJLDNLFI>.Instance.DCIMJCHPEIG();
		if (num != 0 && num != 3)
		{
			string lCHDHKPOFMB = Singleton<HNKJJLDNLFI>.Instance.PNBBLGNOHGC();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicUnLockDialog, lCHDHKPOFMB);
			Singleton<HNKJJLDNLFI>.Instance.OIFKIDKIFMF();
		}
	}
}
