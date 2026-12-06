using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DFGDMIDDLJN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NGGEOADLPOL
	{
		public uint BBADBPKMNDA;

		public NGGEOADLPOL()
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

	private HashSet<MLNAIHLKCID> GDFFAIPPHAJ;

	private bool AOFDOBIJOFN;

	private bool CJEMMBOFPDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Component DCLHIBHKHKB;

	private GFButton NMLEDDFACCG;

	private Component CLGCPGOHAND;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HDMCHKIPDGB;

	private RectTransform LABJCGJDKKA;

	private GFButton BBCNONCFHNM;

	private GFButton APLBBBKLHGL;

	private GFButton GDOPAGIJKEB;

	private Text OFCMIEHHHLF;

	private Text JPOLMCGGHGH;

	private Text AAHDOCPCFHA;

	private RectTransform CKCEIFHMGOE;

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		foreach (MLNAIHLKCID item in GDFFAIPPHAJ)
		{
			item.GCOIBHGFMOC();
		}
		GDFFAIPPHAJ.Clear();
		base.FALCDMCOLAO();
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
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(BBCNONCFHNM).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(APLBBBKLHGL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDOPAGIJKEB).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(6002u, KKJOFLENHNA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, KKJOFLENHNA);
	}

	private void OEEMBIPIBFF(GameObject ILBHDFODPJI)
	{
		LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(69993L).ENKHLACFLGD.Keys.ToArray();
		DIFNFNIGBOO(2211303u, 1);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is NGGEOADLPOL nGGEOADLPOL)
		{
			ECNFCOOPEAB = Singleton<NJBABNLMHMB>.Instance.LJEFMIOKHNP(nGGEOADLPOL.BBADBPKMNDA);
			if (ECNFCOOPEAB == null)
			{
				Singleton<NJBABNLMHMB>.Instance.FCJANODCMOJ();
				ECNFCOOPEAB = Singleton<NJBABNLMHMB>.Instance.LJEFMIOKHNP(nGGEOADLPOL.BBADBPKMNDA);
			}
		}
		PIHGCIGEBBH = ECNFCOOPEAB.KNEALPHDDAD();
		GDFFAIPPHAJ = new HashSet<MLNAIHLKCID>();
		PEFEECLIDJG();
		FMLOJIJGJJI();
	}

	private void GCPJFCIIPHP(LoopGridViewItem OIAPNLFMIFI)
	{
		MLNAIHLKCID mLNAIHLKCID = (MLNAIHLKCID)(OIAPNLFMIFI.DMLAAAJAFLL = new MLNAIHLKCID(OIAPNLFMIFI.transform));
		mLNAIHLKCID.FGPHGDJCKEL(ACLCFLIJLMD);
		mLNAIHLKCID.CHKHPDKMKGD(EFGCHKAMJEG);
		GDFFAIPPHAJ.Add(mLNAIHLKCID);
	}

	private void AKNLEFEGMBO(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MLNAIHLKCID mLNAIHLKCID)
		{
			mLNAIHLKCID.PKBKGFGNFBL(PIHGCIGEBBH.get_Item(JFDBEBMJNEE));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (AOFDOBIJOFN)
		{
			OOBMAFNFHCM();
			AOFDOBIJOFN = false;
		}
	}

	private void BBLDDGHKKBF(int JENJHNLHGFO)
	{
		CJEMMBOFPDL = false;
		BANLJOEJAHF();
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(BANLJOEJAHF);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void DIFNFNIGBOO(uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		NLMJDPDDGON.JLKLAKGIIAK(HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ), INBEPFFJIJG, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
	}

	private void NAOCAODMFEE(GameObject ILBHDFODPJI)
	{
		if (CJEMMBOFPDL)
		{
			return;
		}
		CJEMMBOFPDL = true;
		List<uint> list = new List<uint>();
		foreach (JCHMLOHKOKB item in PIHGCIGEBBH)
		{
			if (item.DKDFJMPGGEJ)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		Singleton<NJBABNLMHMB>.Instance.HOPPAOLLMHI(list.ToArray(), BBLDDGHKKBF);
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

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BANLJOEJAHF()
	{
		AOFDOBIJOFN = true;
	}

	private void NGGINBCOCFA(GameObject ILBHDFODPJI)
	{
		LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(69993L).ENKHLACFLGD.Keys.ToArray();
		DIFNFNIGBOO(2000201u, 1);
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

	private void EFGCHKAMJEG(JCHMLOHKOKB DMLAAAJAFLL)
	{
		if (!CJEMMBOFPDL)
		{
			CJEMMBOFPDL = true;
			Singleton<NJBABNLMHMB>.Instance.HOPPAOLLMHI(DMLAAAJAFLL.BJHIGAPDGBP, BBLDDGHKKBF);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Name");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnReceive");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Detail");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HDMCHKIPDGB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTaskList");
		LABJCGJDKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveState");
		BBCNONCFHNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail1");
		APLBBBKLHGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail2");
		GDOPAGIJKEB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail3");
		OFCMIEHHHLF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail1");
		JPOLMCGGHGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail2");
		AAHDOCPCFHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail3");
		CKCEIFHMGOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReceiveRoot");
	}

	private void KKJOFLENHNA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u) == 52)
		{
			BANLJOEJAHF();
		}
	}

	private void PEFEECLIDJG()
	{
		HDMCHKIPDGB.FNDPOPNPFMI = GCPJFCIIPHP;
		HDMCHKIPDGB.PLPAJEHLGFB = AKNLEFEGMBO;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = NAOCAODMFEE;
		MHCKECCEIAH.DCCGIKDBLPO(BBCNONCFHNM).onClick = NGGINBCOCFA;
		MHCKECCEIAH.DCCGIKDBLPO(APLBBBKLHGL).onClick = KGIEDEOIFBH;
		MHCKECCEIAH.DCCGIKDBLPO(GDOPAGIJKEB).onClick = OEEMBIPIBFF;
		MapField<uint, uint> mapField = LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(69993L).ENKHLACFLGD;
		OFCMIEHHHLF.text = HOMJKCMHFCE.OEFJKLGKDEC((int)mapField[2000201u]);
		JPOLMCGGHGH.text = HOMJKCMHFCE.OEFJKLGKDEC((int)mapField[2000202u]);
		AAHDOCPCFHA.text = HOMJKCMHFCE.OEFJKLGKDEC((int)mapField[2211303u]);
		Singleton<MessageSystemEx>.Instance.AddListener(6002u, KKJOFLENHNA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, KKJOFLENHNA);
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		PIHGCIGEBBH.Sort(GJPECJAJFNN);
		HDMCHKIPDGB.OOBMAFNFHCM();
		GEGAOBODHOE();
	}

	public DFGDMIDDLJN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181865092658723E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void KGIEDEOIFBH(GameObject ILBHDFODPJI)
	{
		LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(69993L).ENKHLACFLGD.Keys.ToArray();
		DIFNFNIGBOO(2000202u, 1);
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void GEGAOBODHOE()
	{
		bool jLDANEKNAAH = ECNFCOOPEAB.JNDMKGADLOC();
		CKCEIFHMGOE.KJKHOEOBEPE(jLDANEKNAAH);
		LABJCGJDKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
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

	private void FMLOJIJGJJI()
	{
		IACEPOAHJEE dataById = LKPKEOCIFAI.DHAPIKFLMAH.GetDataById(ECNFCOOPEAB.HADLJHNHFNC);
		if (dataById.FHEFJNDMJKF != null && dataById.FHEFJNDMJKF.OMLJOLDNBOE.Count > 0)
		{
			HOMJKCMHFCE.OMFPOKKFHHO(dataById.FHEFJNDMJKF.OMLJOLDNBOE[0]);
		}
		HDMCHKIPDGB.FHFAPLPACHG(PIHGCIGEBBH.Count);
		HDMCHKIPDGB.OOBMAFNFHCM();
		OOBMAFNFHCM();
	}
}
