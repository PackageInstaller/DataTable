using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class OMAMFLNNOIC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text HEKKHOILICA;

	private Text FLJIMDLIJEN;

	private Button LNBCPIMEHFM;

	private GFButton KPPPHEIFOFH;

	private GFButton NPHNJMBCIGC;

	private GFButton PJHOIOOLOBC;

	private Transform EPBDIDEAHAO;

	private ScrollListChild LNCGECFOJDD;

	private SuperGridScrollerController BFIHFJPMIKG;

	private LoopGridView CFAJMIDAGNI;

	private Transform ABDALNLHEPI;

	private Transform HFGHFMJGDEH;

	private Transform NPOAEFBIJCN;

	private COIDLJDMAJC LCPJOILOBKI;

	private List<JECAKIAOABP> DPEPHAICLOO;

	private JELENDCGHKO OPDNMIEGHNP;

	private JELENDCGHKO AJAOFHJKKHL;

	private JELENDCGHKO MCAONLGAAII;

	protected override void FAGHHFMMNLH()
	{
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Pause);
		MCAONLGAAII = null;
		KJFGJDCLECJ();
		EAIELJDFLDI();
		CIBHKKGJLFC();
	}

	private void FJIBCINGEMN(COIDLJDMAJC LCPJOILOBKI, JELENDCGHKO LCBIKJLIHFI)
	{
		if (AJAOFHJKKHL != null)
		{
			OPDNMIEGHNP = AJAOFHJKKHL;
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		AJAOFHJKKHL = LCBIKJLIHFI;
		AJAOFHJKKHL.NIALENCKBPJ.interactable = false;
		this.LCPJOILOBKI = LCPJOILOBKI;
		HEKKHOILICA.gameObject.SetActive(value: true);
		FLJIMDLIJEN.gameObject.SetActive(value: true);
		HFGHFMJGDEH.gameObject.SetActive(value: true);
		HEKKHOILICA.text = LCPJOILOBKI.EDNDKJEHOFC.EFBNCCHMFCE;
		FLJIMDLIJEN.text = LCPJOILOBKI.BFMLOLHOLPC.EFBNCCHMFCE;
	}

	private void CIBHKKGJLFC()
	{
		HEKKHOILICA.gameObject.SetActive(value: false);
		FLJIMDLIJEN.gameObject.SetActive(value: false);
		HFGHFMJGDEH.gameObject.SetActive(value: false);
		DPEPHAICLOO = SingleTon<PlayerComponents>.IMEHFOJFKKB.skills;
		BFIHFJPMIKG.FNDPOPNPFMI = KFPHNKPNIPP;
		BFIHFJPMIKG.PLPAJEHLGFB = IBKHNIKNMJB;
		BFIHFJPMIKG.NDHGHLJMJKB = DPEPHAICLOO.Count;
		BFIHFJPMIKG.FFBODONHIOJ();
		DOACLDNAAAH();
	}

	protected void KJFGJDCLECJ()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEKKHOILICA = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		FLJIMDLIJEN = componentInChildren.GMBACJEEACH<Text>("mText_Description");
		LNBCPIMEHFM = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_GrpClose");
		NPHNJMBCIGC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnLeft");
		PJHOIOOLOBC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnRight");
		EPBDIDEAHAO = componentInChildren.GMBACJEEACH<Transform>("mObj_GrpBg");
		ABDALNLHEPI = componentInChildren.GMBACJEEACH<Transform>("mTrans_Empty");
		HFGHFMJGDEH = componentInChildren.GMBACJEEACH<Transform>("mTrans_Content");
		NPOAEFBIJCN = componentInChildren.GMBACJEEACH<Transform>("mTrans_ListContent");
		LNCGECFOJDD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BFIHFJPMIKG = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpBuffList");
		CFAJMIDAGNI = componentInChildren.GMBACJEEACH<LoopGridView>("mLoopGripView");
	}

	private void DOACLDNAAAH()
	{
		if (DPEPHAICLOO.Count > 0)
		{
			LoopGridViewItem loopGridViewItem = BFIHFJPMIKG.LKJODPPBHEN(0);
			if (loopGridViewItem != null)
			{
				MCAONLGAAII = loopGridViewItem.DMLAAAJAFLL as JELENDCGHKO;
				FJIBCINGEMN(LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(DPEPHAICLOO.get_Item(0).IHCHOJFOAAJ), MCAONLGAAII);
			}
		}
		ABDALNLHEPI.KJKHOEOBEPE(DPEPHAICLOO.Count <= 0);
	}

	public OMAMFLNNOIC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
		if (3.0 > -4.181862972870792E-162)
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

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KPPPHEIFOFH).onClick = EDIBMLNCKAK;
		MHCKECCEIAH.DCCGIKDBLPO(LNBCPIMEHFM).onClick = EDIBMLNCKAK;
		MHCKECCEIAH.DCCGIKDBLPO(NPHNJMBCIGC).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(PJHOIOOLOBC).onClick = EDIBMLNCKAK;
	}

	private void EDIBMLNCKAK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIShootPauseDialog);
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(DPEPHAICLOO.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ);
		(OIAPNLFMIFI.DMLAAAJAFLL as JELENDCGHKO).PKBKGFGNFBL(dataById, FJIBCINGEMN);
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		JELENDCGHKO iMBDBDFDNLH = new JELENDCGHKO(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIShootPauseDialog);
		Singleton<IAEHKHOJJGL>.Instance.FLAHPFAKOPO(IKALDPNAOPP.AGCOJKGJIID);
	}

	protected override void FALCDMCOLAO()
	{
		if (OPDNMIEGHNP != null)
		{
			OPDNMIEGHNP.NIALENCKBPJ.interactable = true;
		}
		if (AJAOFHJKKHL != null)
		{
			AJAOFHJKKHL.NIALENCKBPJ.interactable = true;
		}
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Running);
		RectTransform component = NPOAEFBIJCN.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = Vector2.zero;
		}
	}
}
