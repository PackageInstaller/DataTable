using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IILCJBFLKPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KKIIMLABNLI
	{
		public uint BBADBPKMNDA;

		public KKIIMLABNLI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private IIMAMLOJAMM ECNFCOOPEAB;

	private List<JCHMLOHKOKB> PIHGCIGEBBH;

	private List<LFLNNICOPGB> GDFFAIPPHAJ;

	private bool AOFDOBIJOFN;

	private bool CJEMMBOFPDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton NMLEDDFACCG;

	private GFButton CLGCPGOHAND;

	private GFButton NLHEFBAELJH;

	private GFButton MKFMPMFFOLA;

	private GFButton HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HDMCHKIPDGB;

	private RectTransform LABJCGJDKKA;

	private RectTransform MGGDDAEAFHN;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (AOFDOBIJOFN)
		{
			OOBMAFNFHCM();
			AOFDOBIJOFN = false;
		}
	}

	private void KKJOFLENHNA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u) == 52)
		{
			BANLJOEJAHF();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnReceive");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HDMCHKIPDGB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTaskList");
		LABJCGJDKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveState");
		MGGDDAEAFHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherState");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	private void BBLDDGHKKBF(int JENJHNLHGFO)
	{
		CJEMMBOFPDL = false;
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(BANLJOEJAHF);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void BANLJOEJAHF()
	{
		AOFDOBIJOFN = true;
	}

	private void PEFEECLIDJG()
	{
		HDMCHKIPDGB.FNDPOPNPFMI = GCPJFCIIPHP;
		HDMCHKIPDGB.PLPAJEHLGFB = AKNLEFEGMBO;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = LHGAHAPGNIG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = NAOCAODMFEE;
		Singleton<MessageSystemEx>.Instance.AddListener(6002u, KKJOFLENHNA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, KKJOFLENHNA);
	}

	protected override void CGECMKLPJAO()
	{
		PIHGCIGEBBH.Sort(GJPECJAJFNN);
		HDMCHKIPDGB.OOBMAFNFHCM();
		HKNKBOFFPCP();
	}

	private void EFGCHKAMJEG(JCHMLOHKOKB DMLAAAJAFLL)
	{
		if (!CJEMMBOFPDL)
		{
			CJEMMBOFPDL = true;
			Singleton<NJBABNLMHMB>.Instance.HOPPAOLLMHI(DMLAAAJAFLL.BJHIGAPDGBP, BBLDDGHKKBF);
		}
	}

	private void AKNLEFEGMBO(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is LFLNNICOPGB lFLNNICOPGB)
		{
			lFLNNICOPGB.PKBKGFGNFBL(PIHGCIGEBBH.get_Item(JFDBEBMJNEE));
		}
	}

	private void ACLCFLIJLMD(JCHMLOHKOKB DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 1 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xF6*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is KKIIMLABNLI kKIIMLABNLI)
		{
			ECNFCOOPEAB = Singleton<NJBABNLMHMB>.Instance.LJEFMIOKHNP(kKIIMLABNLI.BBADBPKMNDA);
			if (ECNFCOOPEAB == null)
			{
				Singleton<NJBABNLMHMB>.Instance.FCJANODCMOJ();
				ECNFCOOPEAB = Singleton<NJBABNLMHMB>.Instance.LJEFMIOKHNP(kKIIMLABNLI.BBADBPKMNDA);
			}
		}
		PIHGCIGEBBH = ECNFCOOPEAB.KNEALPHDDAD();
		GDFFAIPPHAJ = new List<LFLNNICOPGB>(8);
		PEFEECLIDJG();
		IACEPOAHJEE dataById = LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(ECNFCOOPEAB.HADLJHNHFNC);
		if (dataById.FHEFJNDMJKF.OMLJOLDNBOE.Count > 0)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(dataById.FHEFJNDMJKF.OMLJOLDNBOE[0]);
			DCLHIBHKHKB.text = oIJFLKHENML.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		HDMCHKIPDGB.FHFAPLPACHG(PIHGCIGEBBH.Count);
		OOBMAFNFHCM();
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GCPJFCIIPHP(LoopGridViewItem OIAPNLFMIFI)
	{
		LFLNNICOPGB lFLNNICOPGB = (LFLNNICOPGB)(OIAPNLFMIFI.DMLAAAJAFLL = new LFLNNICOPGB(OIAPNLFMIFI.transform));
		lFLNNICOPGB.FGPHGDJCKEL(ACLCFLIJLMD);
		lFLNNICOPGB.CHKHPDKMKGD(EFGCHKAMJEG);
		GDFFAIPPHAJ.Add(lFLNNICOPGB);
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void NAOCAODMFEE(GameObject ILBHDFODPJI)
	{
		if (!CJEMMBOFPDL)
		{
			CJEMMBOFPDL = true;
			Singleton<NJBABNLMHMB>.Instance.NDHNIOLLOCP(ECNFCOOPEAB.HADLJHNHFNC, BBLDDGHKKBF);
		}
	}

	private void HKNKBOFFPCP()
	{
		if (ECNFCOOPEAB.KMHCGJFBKIG())
		{
			MGGDDAEAFHN.KJKHOEOBEPE(JLDANEKNAAH: true);
			BPANIINPJPH.KJKHOEOBEPE(JLDANEKNAAH: false);
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: true);
			LABJCGJDKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (ECNFCOOPEAB.BBBIBGDDHBL())
		{
			MGGDDAEAFHN.KJKHOEOBEPE(JLDANEKNAAH: false);
			LABJCGJDKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
			HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MGGDDAEAFHN.KJKHOEOBEPE(JLDANEKNAAH: true);
			BPANIINPJPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
			LABJCGJDKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void LHGAHAPGNIG(GameObject ILBHDFODPJI)
	{
		IACEPOAHJEE dataById = LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(ECNFCOOPEAB.HADLJHNHFNC);
		if (dataById.FHEFJNDMJKF.OMLJOLDNBOE.Count > 0)
		{
			NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(dataById.FHEFJNDMJKF.OMLJOLDNBOE[0]), (int)dataById.FHEFJNDMJKF.DNKINNAGKKE[0], BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		}
	}

	public IILCJBFLKPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
	}

	private int GJPECJAJFNN(JCHMLOHKOKB EPKAPFGDHLC, JCHMLOHKOKB JEOBKKJDPFE)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	private void AJADEGGCNOK()
	{
		HDMCHKIPDGB.FNDPOPNPFMI = null;
		HDMCHKIPDGB.PLPAJEHLGFB = null;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(6002u, KKJOFLENHNA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, KKJOFLENHNA);
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		for (int i = 0; i < GDFFAIPPHAJ.Count; i++)
		{
			GDFFAIPPHAJ.get_Item(i).GCOIBHGFMOC();
		}
		GDFFAIPPHAJ.Clear();
		base.FALCDMCOLAO();
	}
}
