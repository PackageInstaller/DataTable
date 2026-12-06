using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using MiniGames.Bicycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MONILFKMADE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private bool FFNNACCHJBI;

	private Character KNKKOKLLMCC;

	private bool MDDJAPODFIJ;

	private bool PPCKIBGNEOO;

	private List<Animator> POPDPBKOMNG = new List<Animator>();

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GFKMDBDGOPE;

	private GFButton AGIAPGMFJEC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button COKPFJPKFHJ;

	private Button LINOGFFNPEE;

	private Button DADOAIOEEEP;

	private ScrollListChild BIJEGFPKCGO;

	private Animator KNLOEPNJDIK;

	private RectTransform KEKFBHDBEBD;

	private RectTransform BPHFDKHMCAP;

	private Animator ALDDCMCNMGB;

	private Animator PPCMKCIHJLE;

	private Animator IKNJONCEIAL;

	private Slider OONEBGHJFBO;

	private AVG3DUguiTextFadeTMP CLENLAFABIP;

	private RectTransform NPPMBHAFBPG;

	[CompilerGenerated]
	private void ILFBINFNOEJ(object BPHHALPPCME)
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ACCGGGPIHAM) =>
		{
			FFNNACCHJBI = false;
			MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.JNGEEGEOFCI();
		});
	}

	private void KLBGHIDKIME(GameObject PJIBLJBPEAO)
	{
		if (!(MonoSingleton<BicycleGameManager>.IMEHFOJFKKB == null) && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.Playing && !(KNKKOKLLMCC == null))
		{
			PPCKIBGNEOO = true;
			KNKKOKLLMCC.KLBGHIDKIME();
		}
	}

	private void MHACEBMKICM()
	{
		if (!(KNKKOKLLMCC == null))
		{
			float num = KNKKOKLLMCC.LKMLHPECNHI / (float)KNKKOKLLMCC.JMOKAAAJJIJ;
			KEKFBHDBEBD.sizeDelta = new Vector2(12f + 508f * num, 0f);
			OONEBGHJFBO.value = num;
		}
	}

	private void PNGPFHFMHKP()
	{
		if (!(MonoSingleton<BicycleGameManager>.IMEHFOJFKKB == null) && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.Playing && !(KNKKOKLLMCC == null))
		{
			if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
			{
				GIOFEMKEEGL(null);
			}
			if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow))
			{
				JIIPBJEOFAL(null);
			}
			if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
			{
				KLBGHIDKIME(null);
			}
			if (Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow))
			{
				PJAOFEDGCPH(null);
			}
			if (Input.GetKeyUp(KeyCode.Escape))
			{
				DMDFHBHOFCL();
			}
		}
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		DMDFHBHOFCL();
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

	public void KFKHFGKGNPC()
	{
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("Num");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.ResetTrigger("Tips");
			KNLOEPNJDIK.ResetTrigger("Completed");
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(GFKMDBDGOPE).onDown = GIOFEMKEEGL;
		ButtonEventTriggerListener.GMBACJEEACH(GFKMDBDGOPE).onUp = JIIPBJEOFAL;
		ButtonEventTriggerListener.GMBACJEEACH(GFKMDBDGOPE).onExit = JIIPBJEOFAL;
		ButtonEventTriggerListener.GMBACJEEACH(AGIAPGMFJEC).onDown = KLBGHIDKIME;
		ButtonEventTriggerListener.GMBACJEEACH(AGIAPGMFJEC).onUp = PJAOFEDGCPH;
		ButtonEventTriggerListener.GMBACJEEACH(AGIAPGMFJEC).onExit = PJAOFEDGCPH;
		MLMKNPCIAIB(NEHBPCKMPDB.OnShowAlertText, EPJEDKEEHEH);
		MLMKNPCIAIB(NEHBPCKMPDB.OnHideAlertText, CGCNLKFNGDF);
		MKFMPMFFOLA.KJKHOEOBEPE(JLDANEKNAAH: false);
		NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		POPDPBKOMNG.Add(ALDDCMCNMGB);
		POPDPBKOMNG.Add(PPCMKCIHJLE);
		POPDPBKOMNG.Add(IKNJONCEIAL);
		new PAJHHBEOKAA(COKPFJPKFHJ.transform).NHAONKJBFNO("ESC");
		new PAJHHBEOKAA(LINOGFFNPEE.transform).NHAONKJBFNO("A");
		new PAJHHBEOKAA(DADOAIOEEEP.transform).NHAONKJBFNO("D");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		NEGBLIGFFDE();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NEGBLIGFFDE();
	}

	private void EPJEDKEEHEH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is string eFAOABPGIJN)
		{
			NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: true);
			CLENLAFABIP.ACFNDJNNABB(eFAOABPGIJN);
			CLENLAFABIP.HBBBCLOIDPP();
		}
	}

	private void PJAOFEDGCPH(GameObject PJIBLJBPEAO)
	{
		if (PPCKIBGNEOO && !(KNKKOKLLMCC == null))
		{
			PPCKIBGNEOO = false;
			KNKKOKLLMCC.PJAOFEDGCPH();
		}
	}

	private void CGCNLKFNGDF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		PNGPFHFMHKP();
		MHACEBMKICM();
	}

	private void JIIPBJEOFAL(GameObject PJIBLJBPEAO)
	{
		if (MDDJAPODFIJ && !(KNKKOKLLMCC == null))
		{
			MDDJAPODFIJ = false;
			KNKKOKLLMCC.JIIPBJEOFAL();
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

	private void DMDFHBHOFCL()
	{
		if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB == null || MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState != MHNONBBOFDG.Playing || FFNNACCHJBI)
		{
			return;
		}
		FFNNACCHJBI = true;
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.HEAHGBMBIPL();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(800126);
		MessageBox.DAMHDGAOLMP(fGEANDDHBBM, fCMKJABEDAA, null, (object o) =>
		{
			Singleton<FBMILMFLJFI>.Instance?.JAAAAOADMHP(KLPOLAPCBLG: false);
		}, (object BPHHALPPCME) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ACCGGGPIHAM) =>
			{
				FFNNACCHJBI = false;
				MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.JNGEEGEOFCI();
			});
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GFKMDBDGOPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DirectionL");
		AGIAPGMFJEC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DirectionR");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		COKPFJPKFHJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PC");
		LINOGFFNPEE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PC_1");
		DADOAIOEEEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PC_2");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KEKFBHDBEBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bar");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		ALDDCMCNMGB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpStarItem1");
		PPCMKCIHJLE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpStarItem2");
		IKNJONCEIAL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpStarItem3");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		CLENLAFABIP = EBPOFLJGDIC.GMBACJEEACH<AVG3DUguiTextFadeTMP>("mAVG3DUguiTextFadeTMP_Details");
		NPPMBHAFBPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDes");
	}

	public void OLHCDFKNBOD()
	{
		KFKHFGKGNPC();
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	public void PABPHDPKCHB()
	{
		KFKHFGKGNPC();
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("Tips");
		}
	}

	private void FMJJPGDBEAN(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void GIOFEMKEEGL(GameObject PJIBLJBPEAO)
	{
		if (!(MonoSingleton<BicycleGameManager>.IMEHFOJFKKB == null) && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.Playing && !(KNKKOKLLMCC == null))
		{
			MDDJAPODFIJ = true;
			KNKKOKLLMCC.GIOFEMKEEGL();
		}
	}

	private void NEGBLIGFFDE()
	{
		if (KNKKOKLLMCC != null)
		{
			if (MDDJAPODFIJ)
			{
				KNKKOKLLMCC.JIIPBJEOFAL();
			}
			if (PPCKIBGNEOO)
			{
				KNKKOKLLMCC.PJAOFEDGCPH();
			}
		}
		MDDJAPODFIJ = false;
		PPCKIBGNEOO = false;
	}

	public void FDKIFBOMNDA()
	{
		KNKKOKLLMCC = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.character;
	}

	public void EOAFDENDKHL()
	{
		if (KNKKOKLLMCC == null)
		{
			return;
		}
		int num = KNKKOKLLMCC.OBLPPKBGFHH;
		for (int i = 0; i < POPDPBKOMNG.Count; i++)
		{
			if (i < num)
			{
				POPDPBKOMNG.get_Item(i).SetBool("StarGray", value: false);
			}
			else
			{
				POPDPBKOMNG.get_Item(i).SetBool("StarGray", value: true);
			}
		}
	}

	public MONILFKMADE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private void EDEDBLGHOBG(object ACCGGGPIHAM)
	{
		FFNNACCHJBI = false;
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.JNGEEGEOFCI();
	}

	public void FEHNKNEHFIB()
	{
		KFKHFGKGNPC();
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("Num");
		}
	}

	public void GFHOLDCPBLB()
	{
		KFKHFGKGNPC();
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("Completed");
		}
	}
}
