using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.MiniGame.Butt;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOOEGGAHCCJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KCMGMDFBHNK
	{
		public HOOEGGAHCCJ _003C_003E4__this;

		public Action callback;

		public KCMGMDFBHNK()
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

		internal void NAOAEDKLLDC(object a)
		{
			_003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			_003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (_003C_003E4__this.FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Countdown)
			{
				_003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
			}
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class BBLJBNDMCMH
	{
		public HOOEGGAHCCJ _003C_003E4__this;

		public Animator animator;

		public BBLJBNDMCMH()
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

		internal void AHKDNPPILNG(object a)
		{
			if (_003C_003E4__this.CFBKIDADOAD == null || !_003C_003E4__this.CFBKIDADOAD.isKillState)
			{
				animator?.SetTrigger("Normal");
			}
		}
	}

	private float KLDBIJLMANH;

	private AJKNCHEJGEA OAEENCIHHJD;

	private AJKNCHEJGEA IOPJCDMJDKI;

	private bool GCKGLPIFKOJ;

	private Image IFDBPEJFMPA;

	private Image KEACJGCHIEC;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton HOCFEBPOJPG;

	private GFButton CJDOMOGMLJN;

	private GFButton PNBNBKHILKF;

	private GFButton CCDHNPMGENC;

	private Button ENAKONMMKFN;

	private Button PFKGIMADLFD;

	private Button NOPFFKHNHIF;

	private SmoothMask JIOGBBNINNP;

	private SmoothMask AMKFPJFJEFP;

	private RectTransform GFBONDOPCBL;

	private RectTransform EINPDHMMHNO;

	private RectTransform HEJJMLHGJHM;

	private RectTransform NCCFHJOPKDB;

	private RectTransform NGAHPFDKDBB;

	private RectTransform MANEJMOICKM;

	private RectTransform AOIFAJFFMMC;

	private RectTransform GBOCAMAICFM;

	private Image DPJBKDDKKMJ;

	private Image FNGFCDLLPDF;

	private SmoothMask NFBMJDMGBBG;

	private RectTransform BHPOIHDOKMB;

	private RectTransform BPHFDKHMCAP;

	private RectTransform FJEIHNKJHGF;

	private RectTransform BOCADKBCNAL;

	private SmoothMask HHLMHDHOENE;

	private SmoothMask EIJEINGACII;

	private RectTransform AHCCDNOHIBF;

	private RectTransform BIPLPDHHGHE;

	private RectTransform BBFNFHLDKCF;

	private Image NKLPOIGLNND;

	private Image FJNCAPBMEEM;

	private RectTransform APCFHMHAEKL;

	private RectTransform OGMAMEIPADH;

	private RectTransform AHOANAEOMJL;

	private RectTransform OHKMBHIGNEL;

	private RectTransform GFCEDPFFOOO;

	private RectTransform NKPLKEBPCCL;

	private RectTransform FBALFFAEKEN;

	private Animator HOFMJOIKCKO;

	private Animator KHKKKMJHMNA;

	private Animator DIJCCHGKDNH;

	private RectTransform BPEBLCAEELJ;

	private RectTransform IKFGBBOIPCE;

	private RectTransform EKHJOJFAOBN;

	private GFButton BODMBBMLOMK;

	private GFButton DJAOIGNEAOC;

	private GFButton HGOIIIBLDJD;

	private SmoothMask FNGLFMMBMDD;

	private RectTransform ALKLEMEHFKH;

	private RectTransform NOKDHKLIANA;

	private RectTransform DALLJFHHAFO;

	private Text MOBIIGJPMNG;

	private Text HEEEDECIMOM;

	private PCKeyComponent BGAHBEODJDA;

	private Animator BDJABNDHHEF;

	private Animator PIDBEKOIBDO;

	private unsafe DFMLKOMDEMF FKIHIKCOBCO
	{
		get
		{
			if (*(byte*)3 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Invalid branch target*/;
		}
	}

	private Character PEDFIIILEGO => FKIHIKCOBCO.PEDFIIILEGO;

	private Character CFBKIDADOAD => FKIHIKCOBCO.CFBKIDADOAD;

	private void PADNMBELDLI(float NBKNJLCPBGH)
	{
		NCCFHJOPKDB.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		NGAHPFDKDBB.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		MANEJMOICKM.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
	}

	private void ABPGKOEFPMB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GFCEDPFFOOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GFCEDPFFOOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (IOPJCDMJDKI != null)
		{
			IOPJCDMJDKI.OFCHJEBIIKP();
		}
		IOPJCDMJDKI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object ACCGGGPIHAM) =>
		{
			GFCEDPFFOOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	private bool DBMMOLCEMEG()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.pressPosition = GFInput.mousePosition;
		pointerEventData.position = GFInput.mousePosition;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(pointerEventData, list);
		if (list.Count > 0)
		{
			Transform transform = list.get_Item(0).gameObject.transform;
			while (transform != null)
			{
				if (transform == PNBNBKHILKF.transform || transform == CCDHNPMGENC.transform || transform == DJAOIGNEAOC.transform || transform == HGOIIIBLDJD.transform)
				{
					return true;
				}
				transform = transform.parent;
			}
		}
		return false;
	}

	private void EAKPKFFGCOH(float NBKNJLCPBGH)
	{
		GFBONDOPCBL.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		EINPDHMMHNO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
		HEJJMLHGJHM.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NBKNJLCPBGH);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void HHDCMEGGCPN()
	{
		OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GBOCAMAICFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		KLDBIJLMANH = 0f;
		NKPLKEBPCCL.KJKHOEOBEPE(JLDANEKNAAH: false);
		FBALFFAEKEN.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHCCDNOHIBF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BOCADKBCNAL.KJKHOEOBEPE(JLDANEKNAAH: false);
		EKHJOJFAOBN.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHPOIHDOKMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BBFNFHLDKCF.KJKHOEOBEPE(JLDANEKNAAH: false);
		DALLJFHHAFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PNBNBKHILKF.interactable = false;
		DJAOIGNEAOC.interactable = false;
		CCDHNPMGENC.interactable = false;
		HGOIIIBLDJD.interactable = false;
	}

	private void GGIGOAPLFED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.PGLIFEADPLM as Character) is Player)
		{
			AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
			ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
			NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KLDBIJLMANH = 1f;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(HOCFEBPOJPG).onClick = ANMKCGKAPGF;
		ButtonEventTriggerListener.GMBACJEEACH(PNBNBKHILKF).onDown = EMFFJABKDFK;
		ButtonEventTriggerListener.GMBACJEEACH(CCDHNPMGENC).onDown = KFNBAAHENAJ;
		ButtonEventTriggerListener.GMBACJEEACH(CJDOMOGMLJN).onDown = IGEKINCGBDI;
		MLMKNPCIAIB(DFAADKCLGBC.SwitchPanelShowHide, MOCHJKMDCOO);
		MLMKNPCIAIB(DFAADKCLGBC.OnRestartGame, BNBHFBPAMNB);
		MLMKNPCIAIB(DFAADKCLGBC.BeginCountdown, FDNBDGOEMLN);
		MLMKNPCIAIB(DFAADKCLGBC.OnHitDodgeHpChange, DJOBBIKCMNB);
		MLMKNPCIAIB(DFAADKCLGBC.OnCharacterDie, JKOFKHOMMCH);
		MLMKNPCIAIB(DFAADKCLGBC.OnFerverNumAdd, ABPGKOEFPMB);
		MLMKNPCIAIB(DFAADKCLGBC.OnAttackDodgeSuccess, BGEMJKKKBEC);
		MLMKNPCIAIB(DFAADKCLGBC.OnAttackDodgeFail, GGIGOAPLFED);
		BPHFDKHMCAP.anchoredPosition = new Vector3((0f - (float)PEDFIIILEGO.kill_line) / (float)PEDFIIILEGO.maxHp * 350f, 0f, 0f);
		FJEIHNKJHGF.anchoredPosition = new Vector3((float)CFBKIDADOAD.kill_line / (float)CFBKIDADOAD.maxHp * 350f, 0f, 0f);
		if (FKIHIKCOBCO.HILHLEEGLGN)
		{
			uint num = LKPKEOCIFAI.IKNEOCPCACH.JMGCBELJIHE;
			if (LKPKEOCIFAI.MINKPNHIEAA.GetDataById(num) != null)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
				{
					NKLPOIGLNND.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_Male03UP");
				}
				else
				{
					NKLPOIGLNND.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_Player_Female03UP");
				}
			}
		}
		else
		{
			FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(FKIHIKCOBCO.LHFBMDKIEFB.CEIHHNFIKJP);
			if (dataById != null)
			{
				NKLPOIGLNND.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/Avatar/Avatar_Head_" + dataById.KDOFGHLOOCC);
			}
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FKIHIKCOBCO.BFEPKIKLONG.NFNNCOGKONI);
		if (dataById2 != null)
		{
			FJNCAPBMEEM.sprite = APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP + "UP");
		}
		new JLAOALIBKFD(BGAHBEODJDA.GPJCOMGOKNB().transform).MHCBHMHCEJC("ESC");
		new PAJHHBEOKAA(DJAOIGNEAOC.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC").transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse1"));
		new PAJHHBEOKAA(HGOIIIBLDJD.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC").transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse2"));
		new PAJHHBEOKAA(BODMBBMLOMK.GetComponent<LuaBindingNew>().GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC").transform).NHAONKJBFNO("Space");
		IFDBPEJFMPA = PNBNBKHILKF.GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_ImgBar");
		KEACJGCHIEC = DJAOIGNEAOC.GetComponent<LuaBindingNew>().GMBACJEEACH<Image>("mImg_ImgBar");
		HHDCMEGGCPN();
	}

	private void KFNBAAHENAJ(GameObject PJIBLJBPEAO)
	{
		if (PEDFIIILEGO is Player player)
		{
			player.KFNBAAHENAJ();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
		}
		if (IOPJCDMJDKI != null)
		{
			IOPJCDMJDKI.OFCHJEBIIKP();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HOCFEBPOJPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Settings");
		CJDOMOGMLJN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBigMove");
		PNBNBKHILKF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAttack");
		CCDHNPMGENC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDodge");
		ENAKONMMKFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC");
		PFKGIMADLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_1");
		NOPFFKHNHIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_InputKeyIcon_PC_2");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		AMKFPJFJEFP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_1");
		GFBONDOPCBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar");
		EINPDHMMHNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar2");
		HEJJMLHGJHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar3");
		NCCFHJOPKDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar_1");
		NGAHPFDKDBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar2_1");
		MANEJMOICKM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar3_1");
		AOIFAJFFMMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess");
		GBOCAMAICFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCombo");
		DPJBKDDKKMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum1");
		FNGFCDLLPDF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum2");
		NFBMJDMGBBG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_FeverTime_GrpBar");
		BHPOIHDOKMB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FeverTime");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		FJEIHNKJHGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot_1");
		BOCADKBCNAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBigMove");
		HHLMHDHOENE = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_BarMask");
		EIJEINGACII = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar_2");
		AHCCDNOHIBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpKillTime");
		BIPLPDHHGHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot_2");
		BBFNFHLDKCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_light");
		NKLPOIGLNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss");
		FJNCAPBMEEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss_1");
		APCFHMHAEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTimeText");
		OGMAMEIPADH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTop");
		AHOANAEOMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopInfo");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		GFCEDPFFOOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_light_1");
		NKPLKEBPCCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg2");
		FBALFFAEKEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg2_1");
		HOFMJOIKCKO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCombo");
		KHKKKMJHMNA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressL");
		DIJCCHGKDNH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressR");
		BPEBLCAEELJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnAction");
		IKFGBBOIPCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnActionPC");
		EKHJOJFAOBN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBigMove_1");
		BODMBBMLOMK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnBigMove_1");
		DJAOIGNEAOC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAttack_1");
		HGOIIIBLDJD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDodge_1");
		FNGLFMMBMDD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_BarMask_1");
		ALKLEMEHFKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSuccess01");
		NOKDHKLIANA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMiss");
		DALLJFHHAFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScreenFx");
		MOBIIGJPMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumL");
		HEEEDECIMOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumR");
		BGAHBEODJDA = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_Btn_InputKeyIcon_PC");
		BDJABNDHHEF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar");
		PIDBEKOIBDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpProgressBar_1");
	}

	private void JKOFKHOMMCH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.NGKDJOAJPGD as Character).isLeft)
		{
			BDJABNDHHEF.SetTrigger("Broken");
		}
		else
		{
			PIDBEKOIBDO.SetTrigger("Broken");
		}
	}

	private void FDNBDGOEMLN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KCMGMDFBHNK CS_0024_003C_003E8__locals8 = new KCMGMDFBHNK();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.callback = DKMPBDOFJNA.NGKDJOAJPGD as Action;
		APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (OAEENCIHHJD != null)
		{
			OAEENCIHHJD.OFCHJEBIIKP();
		}
		OAEENCIHHJD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object a) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.APCFHMHAEKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals8._003C_003E4__this.OGMAMEIPADH.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals8._003C_003E4__this.AHOANAEOMJL.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (CS_0024_003C_003E8__locals8._003C_003E4__this.FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Countdown)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.KNLOEPNJDIK.Play("FadeIn", 0, 0f);
			}
			CS_0024_003C_003E8__locals8.callback?.Invoke();
		});
	}

	private void IGEKINCGBDI(GameObject PJIBLJBPEAO)
	{
		if (PEDFIIILEGO is Player player)
		{
			player.EGBHODKGIJL();
		}
	}

	private void CDEJGCPOECK(bool PBGNLEHEPMN)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			Animator animator = PNBNBKHILKF.GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Root");
			if (PBGNLEHEPMN)
			{
				animator.SetTrigger("FadeIn");
			}
			else
			{
				animator.SetTrigger("FadeOut");
			}
		}
		else
		{
			Animator animator2 = DJAOIGNEAOC.GetComponent<LuaBindingNew>().GMBACJEEACH<Animator>("mAnimator_Root");
			if (PBGNLEHEPMN)
			{
				animator2.SetTrigger("FadeIn");
			}
			else
			{
				animator2.SetTrigger("FadeOut");
			}
		}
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

	private void MOCHJKMDCOO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ >= (int)checked((sbyte)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ == (ushort)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3u <= 4294967192u)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0014: Read out of bounds.*/;
	}

	private void JBJCDODKHOA(GFButton IGFOELMFLOP)
	{
		BBLJBNDMCMH CS_0024_003C_003E8__locals6 = new BBLJBNDMCMH();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.animator = IGFOELMFLOP.GetComponent<Animator>();
		CS_0024_003C_003E8__locals6.animator?.SetTrigger("Pressed");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.25f, (object a) =>
		{
			if (CS_0024_003C_003E8__locals6._003C_003E4__this.CFBKIDADOAD == null || !CS_0024_003C_003E8__locals6._003C_003E4__this.CFBKIDADOAD.isKillState)
			{
				CS_0024_003C_003E8__locals6.animator?.SetTrigger("Normal");
			}
		});
	}

	private bool CFBFGMADCFG()
	{
		if (GFInput.touchSupported)
		{
			return GFInput.touchCount > 0;
		}
		return false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile;
		BPEBLCAEELJ.KJKHOEOBEPE(flag);
		IKFGBBOIPCE.KJKHOEOBEPE(!flag);
		BGAHBEODJDA.KJKHOEOBEPE(!flag);
		if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Initing)
		{
			return;
		}
		bool flag2 = (PEDFIIILEGO != null && PEDFIIILEGO.isKillState) || (CFBKIDADOAD != null && CFBKIDADOAD.isKillState);
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
			{
				if (!flag2 && Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<HFBLAAFLAGO>(LODPNJFOIBN.UILobbyButtGamePauseDialog) == null)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGamePauseDialog);
				}
			}
			else if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Pause)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JOLEDCPEHGK();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyButtGamePauseDialog);
			}
		}
		if (FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing)
		{
			bool flag3 = PEDFIIILEGO != null;
			bool flag4 = PEDFIIILEGO != null && CFBKIDADOAD != null && CFBKIDADOAD.isKillState;
			if (flag3 && !flag4 && GFInput.GetMouseButtonDown(0) && !CFBFGMADCFG() && !DBMMOLCEMEG())
			{
				EMFFJABKDFK(null);
				JBJCDODKHOA(flag ? PNBNBKHILKF : DJAOIGNEAOC);
			}
			if (flag3 && !flag4 && GFInput.GetMouseButtonDown(1) && !CFBFGMADCFG())
			{
				KFNBAAHENAJ(null);
				JBJCDODKHOA(flag ? CCDHNPMGENC : HGOIIIBLDJD);
			}
			if ((flag3 & flag4) && Input.GetKeyDown(KeyCode.Space))
			{
				IGEKINCGBDI(null);
				JBJCDODKHOA(flag ? CJDOMOGMLJN : BODMBBMLOMK);
			}
		}
		MOBIIGJPMNG.text = PEDFIIILEGO.hp.ToString();
		HEEEDECIMOM.text = CFBKIDADOAD.hp.ToString();
		JIOGBBNINNP.enabled = false;
		AMKFPJFJEFP.enabled = false;
		float num = (float)PEDFIIILEGO.hp / (float)PEDFIIILEGO.maxHp;
		float num2 = (float)CFBKIDADOAD.hp / (float)CFBKIDADOAD.maxHp;
		EAKPKFFGCOH(348f * num + 24f);
		PADNMBELDLI(348f * num2 + 24f);
		if ((float)PEDFIIILEGO.hp > (float)PEDFIIILEGO.maxHp * 0.5f)
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: true);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (PEDFIIILEGO.hp > PEDFIIILEGO.kill_line)
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			GFBONDOPCBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EINPDHMMHNO.KJKHOEOBEPE(JLDANEKNAAH: false);
			HEJJMLHGJHM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if ((float)CFBKIDADOAD.hp > (float)CFBKIDADOAD.maxHp * 0.5f)
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (CFBKIDADOAD.hp > CFBKIDADOAD.kill_line)
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NCCFHJOPKDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			NGAHPFDKDBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			MANEJMOICKM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (KLDBIJLMANH > 0f)
		{
			KLDBIJLMANH -= Time.deltaTime;
			if (KLDBIJLMANH <= 0f)
			{
				AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
				ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
				NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
				KLDBIJLMANH = 0f;
			}
		}
		if (PEDFIIILEGO is Player player)
		{
			bool flag5 = PEDFIIILEGO != null;
			BHPOIHDOKMB.KJKHOEOBEPE(flag5 && player.isFerverState);
			BBFNFHLDKCF.KJKHOEOBEPE(flag5 && player.isFerverState);
			DALLJFHHAFO.KJKHOEOBEPE(flag5 && player.isFerverState);
			if (flag5)
			{
				if (player.isFerverState)
				{
					NFBMJDMGBBG.FillAmount = player.KDMFAMCPLMC();
				}
				else
				{
					NFBMJDMGBBG.FillAmount = player.IGLCOMKCHOF();
				}
				BBFNFHLDKCF.localScale = new Vector3(NFBMJDMGBBG.FillAmount, 1f, 1f);
				GFCEDPFFOOO.localScale = new Vector3(NFBMJDMGBBG.FillAmount, 1f, 1f);
			}
			float fillAmount = ((PEDFIIILEGO != null) ? player.MENCMCPEEEA() : 0f);
			HHLMHDHOENE.FillAmount = fillAmount;
			FNGLFMMBMDD.FillAmount = fillAmount;
		}
		bool flag6 = PEDFIIILEGO != null && CFBKIDADOAD != null && CFBKIDADOAD.isKillState;
		BOCADKBCNAL.KJKHOEOBEPE(flag6);
		EKHJOJFAOBN.KJKHOEOBEPE(flag6);
		AHCCDNOHIBF.KJKHOEOBEPE(flag6);
		if (flag6)
		{
			float num3 = CFBKIDADOAD.ILKOGAECJLP();
			EIJEINGACII.FillAmount = num3;
			float num4 = 0f;
			float num5 = 235f;
			float value = num4 + num3 * (num5 - num4);
			value = Mathf.Clamp(value, 15f, 215f);
			BIPLPDHHGHE.anchoredPosition = new Vector3(value, 0f, 0f);
		}
		PNBNBKHILKF.interactable = !flag6 && FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing;
		DJAOIGNEAOC.interactable = !flag6 && FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing;
		CCDHNPMGENC.interactable = !flag6 && FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing;
		HGOIIIBLDJD.interactable = !flag6 && FKIHIKCOBCO.BPLKEPJDKHM == FGHGOHFDFDO.Playing;
		PNBNBKHILKF.enabled = flag;
		DJAOIGNEAOC.enabled = flag;
		CCDHNPMGENC.enabled = flag;
		HGOIIIBLDJD.enabled = flag;
		if (!PEDFIIILEGO.KGEJCEIPAIJ())
		{
			GBOCAMAICFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		bool attackFailState = CFBKIDADOAD.attackFailState;
		if (attackFailState != GCKGLPIFKOJ)
		{
			CDEJGCPOECK(attackFailState);
		}
		GCKGLPIFKOJ = attackFailState;
		float fillAmount2 = CFBKIDADOAD.FMEBCIDCDIA();
		IFDBPEJFMPA.fillAmount = fillAmount2;
		KEACJGCHIEC.fillAmount = fillAmount2;
	}

	private void EMFFJABKDFK(GameObject PJIBLJBPEAO)
	{
		if (PEDFIIILEGO is Player player)
		{
			player.EMFFJABKDFK();
		}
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

	[CompilerGenerated]
	private void CGPBFOPCCBJ(object ACCGGGPIHAM)
	{
		GFCEDPFFOOO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void BNBHFBPAMNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HHDCMEGGCPN();
	}

	private void BGEMJKKKBEC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Character character = DKMPBDOFJNA.PGLIFEADPLM as Character;
		if (!(character is Player))
		{
			return;
		}
		bool flag = (bool)DKMPBDOFJNA.NGKDJOAJPGD;
		AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NOKDHKLIANA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag)
		{
			AOIFAJFFMMC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			ALKLEMEHFKH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		KLDBIJLMANH = 1f;
		if (character.KGEJCEIPAIJ())
		{
			if (GBOCAMAICFM.gameObject.activeSelf)
			{
				HOFMJOIKCKO.SetTrigger("Switch");
			}
			else
			{
				GBOCAMAICFM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			int num = character.CHEOKAHJEPF();
			if (num < 10)
			{
				DPJBKDDKKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				FNGFCDLLPDF.KJKHOEOBEPE(JLDANEKNAAH: false);
				DPJBKDDKKMJ.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num}");
			}
			else
			{
				DPJBKDDKKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				FNGFCDLLPDF.KJKHOEOBEPE(JLDANEKNAAH: true);
				DPJBKDDKKMJ.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num / 10}");
				FNGFCDLLPDF.sprite = APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/ButtGame/Img_LobbyButtGameMain_Num{num % 10}");
			}
		}
	}

	public HOOEGGAHCCJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ <= ((long[])/*Error near IL_0007: Stack underflow*/)[32])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ > /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
	}

	private void ANMKCGKAPGF(GameObject PJIBLJBPEAO)
	{
		if ((!(PEDFIIILEGO != null) || !PEDFIIILEGO.isKillState) && (!(CFBKIDADOAD != null) || !CFBKIDADOAD.isKillState))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyButtGamePauseDialog);
		}
	}

	private void DJOBBIKCMNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((DKMPBDOFJNA.NGKDJOAJPGD as Character).isLeft)
		{
			NKPLKEBPCCL.KJKHOEOBEPE(JLDANEKNAAH: false);
			NKPLKEBPCCL.KJKHOEOBEPE(JLDANEKNAAH: true);
			KHKKKMJHMNA.SetTrigger("Shake");
		}
		else
		{
			FBALFFAEKEN.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBALFFAEKEN.KJKHOEOBEPE(JLDANEKNAAH: true);
			DIJCCHGKDNH.SetTrigger("Shake");
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
