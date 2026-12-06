using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDOICJMCELA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<GCEOPLFHINO> BDLDOJLBEJO = new List<GCEOPLFHINO>();

	private DGDGFNIGIFK BMDJENLACDL;

	protected LuaBindingNew EBPOFLJGDIC;

	protected Text DCLHIBHKHKB;

	protected Text JNIFLDMOINM;

	protected Button GDAFPBPJKPG;

	protected Button MDOKDHOMPNJ;

	protected Button KOAFIKLDLFD;

	protected Button OIGMNCDGCGA;

	protected RectTransform INDJIGPILHB;

	protected ScrollListChild FAALMOIFKAC;

	protected SuperGridScrollerController AMOFIIMHOAE;

	protected RectTransform ABDALNLHEPI;

	protected RectTransform HFGHFMJGDEH;

	protected RectTransform NPOAEFBIJCN;

	protected Button ELEBEDJDPFN;

	protected Button CODHDDNGIOD;

	protected RectTransform OGFONMIDCEB;

	protected RectTransform CFNJEFCEEDL;

	protected LoopListView2ForChat BKDJPFPLJKK;

	protected RectTransform CCGFLCNBNEL;

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (BMDJENLACDL.HFEFEINFMKI.Count <= 0)
		{
			BDLDOJLBEJO.get_Item(1).FJCKNDEFDKB(PHHFOKDCGDA: false);
		}
		else
		{
			BDLDOJLBEJO.get_Item(0).FJCKNDEFDKB(PHHFOKDCGDA: false);
		}
	}

	private void EDIBMLNCKAK(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UILobbyStspShootBuffSelDialog))
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
		}
		OBBAHOMKLNP();
	}

	public BDOICJMCELA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
	}

	private void JJPDDPECAFM(GameObject PJIBLJBPEAO)
	{
		BDLDOJLBEJO.get_Item(0).FJCKNDEFDKB();
	}

	protected override void JGJOPCJFIDH()
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UILobbyStspShootBuffSelDialog))
		{
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
		}
		base.JGJOPCJFIDH();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = EDIBMLNCKAK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = EDIBMLNCKAK;
		MHCKECCEIAH.DCCGIKDBLPO(KOAFIKLDLFD).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(OIGMNCDGCGA).onClick = EDIBMLNCKAK;
		MHCKECCEIAH.DCCGIKDBLPO(ELEBEDJDPFN).onClick = JJPDDPECAFM;
		MHCKECCEIAH.DCCGIKDBLPO(CODHDDNGIOD).onClick = EBGOKJCLJPF;
	}

	private void EBGOKJCLJPF(GameObject PJIBLJBPEAO)
	{
		BDLDOJLBEJO.get_Item(1).FJCKNDEFDKB();
	}

	protected override void FALCDMCOLAO()
	{
		for (int i = 0; i < BDLDOJLBEJO.Count; i++)
		{
			BDLDOJLBEJO.get_Item(i).FALCDMCOLAO();
		}
		RectTransform component = NPOAEFBIJCN.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = Vector2.zero;
		}
	}

	protected void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KOAFIKLDLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeft");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AMOFIIMHOAE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpBuffList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NPOAEFBIJCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ListContent");
		ELEBEDJDPFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnTab1");
		CODHDDNGIOD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnTab2");
		OGFONMIDCEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkill0");
		CFNJEFCEEDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkill1");
		BKDJPFPLJKK = EBPOFLJGDIC.GMBACJEEACH<LoopListView2ForChat>("mSuperChat_Buff");
		CCGFLCNBNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BuffSkill");
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Invalid comparison between Unknown and F8
		if ((double)/*Error near IL_0004: Stack underflow*/ <= ((double[])/*Error near IL_0002: Stack underflow*/)[5])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0xF6*/;
	}

	private void CIBHKKGJLFC()
	{
		BDLDOJLBEJO.Clear();
		BMDJENLACDL = new DGDGFNIGIFK();
		BDLDOJLBEJO.Add(BMDJENLACDL);
		BDLDOJLBEJO.Add(new EMMNAEBLEKN());
		for (int i = 0; i < 2; i++)
		{
			BDLDOJLBEJO.get_Item(i).LPGHBBNLIFA(MLLNNPOCEDM.transform);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
		CABFAEFNFJI(MLLNNPOCEDM.transform);
		EAIELJDFLDI();
		CIBHKKGJLFC();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyStspShootPauseDialog);
		Singleton<LLDABKLNGOM>.Instance.FLAHPFAKOPO(IKALDPNAOPP.NHFFPEKEGLN);
	}
}
