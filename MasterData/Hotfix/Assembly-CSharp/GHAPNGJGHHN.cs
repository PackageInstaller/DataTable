using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHAPNGJGHHN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text PEDNAMCAMIM;

	private Text PKFKHBDEMNG;

	private GFButton FOMLGNMAFPJ;

	private Button OIGMNCDGCGA;

	private ScrollListChild KAJIADBBMCL;

	private Animator KNLOEPNJDIK;

	private Image ELBGMBGONBG;

	private RectTransform IFPJDCLBLOE;

	private RectTransform NDKDJMEBOGA;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void ALOHINJCNFG()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(OIGMNCDGCGA).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(FOMLGNMAFPJ).onClick = FBFDCCKDONP;
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(530051);
		PKFKHBDEMNG.text = HOMJKCMHFCE.OEFJKLGKDEC(530058);
		GBBFEFKBNKJ.NCHCMKFKMBF.AGIGCLBHAHL aGIGCLBHAHL = Singleton<GAIMAAJAEGN>.Instance.GILKPHKEFKK(MotorcycleGameManager.levelId);
		uint num = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.GEMICOJLODN()?.CFPDINLKEEA ?? 0;
		if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.gameModel == IIFPPDIEINH.Normal)
		{
			float curGameTime = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
			TimeSpan timeSpan = TimeSpan.FromSeconds(curGameTime);
			string mHKHBCPDICK = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			new KNKMAFPHLNN(KAJIADBBMCL.GHHMGPGKEBD()).PKBKGFGNFBL(OAONPMIMEJA: aGIGCLBHAHL != null && curGameTime > 0f && (aGIGCLBHAHL.FHGFCABIMMN == 0 || curGameTime < (float)aGIGCLBHAHL.FHGFCABIMMN), JFDBEBMJNEE: 0, LOFOELMBDBM: HOMJKCMHFCE.OEFJKLGKDEC(530052), MHKHBCPDICK: mHKHBCPDICK, LINEIJKJIEC: num.ToString(), PPLJJKBFGDO: "Img_Motorcycle_Time");
		}
		else
		{
			KNKMAFPHLNN kNKMAFPHLNN = new KNKMAFPHLNN(KAJIADBBMCL.GHHMGPGKEBD());
			float num2 = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.GPDEHJNMBHH();
			kNKMAFPHLNN.PKBKGFGNFBL(OAONPMIMEJA: aGIGCLBHAHL != null && num2 > (float)aGIGCLBHAHL.LFBGOBBCKDE, JFDBEBMJNEE: 0, LOFOELMBDBM: HOMJKCMHFCE.OEFJKLGKDEC(530062), MHKHBCPDICK: HOMJKCMHFCE.OEFJKLGKDEC(530030, MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.JMFGPJIIGAC(num2)), LINEIJKJIEC: num.ToString(), PPLJJKBFGDO: "Img_Motorcycle_Distance");
		}
		KNKMAFPHLNN kNKMAFPHLNN2 = new KNKMAFPHLNN(KAJIADBBMCL.GHHMGPGKEBD());
		uint killEnemyNum = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.killEnemyNum;
		kNKMAFPHLNN2.PKBKGFGNFBL(OAONPMIMEJA: aGIGCLBHAHL != null && killEnemyNum > aGIGCLBHAHL.CBIMAIIILPB, JFDBEBMJNEE: 1, LOFOELMBDBM: HOMJKCMHFCE.OEFJKLGKDEC(530053), MHKHBCPDICK: killEnemyNum.ToString(), LINEIJKJIEC: MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.killEnemyScore.ToString(), PPLJJKBFGDO: "Img_Motorcycle_Enemy");
		KNKMAFPHLNN kNKMAFPHLNN3 = new KNKMAFPHLNN(KAJIADBBMCL.GHHMGPGKEBD());
		uint collectedTokenNum = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.collectedTokenNum;
		kNKMAFPHLNN3.PKBKGFGNFBL(OAONPMIMEJA: aGIGCLBHAHL != null && collectedTokenNum > aGIGCLBHAHL.CHFHKLJOIHI, JFDBEBMJNEE: 2, LOFOELMBDBM: HOMJKCMHFCE.OEFJKLGKDEC(530054), MHKHBCPDICK: MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.collectedTokenNum.ToString(), LINEIJKJIEC: MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.collectedTokenScore.ToString(), PPLJJKBFGDO: "Img_Motorcycle_Collect");
		uint num3 = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.MICECJKMNDO();
		PEDNAMCAMIM.text = num3.ToString();
		int num4 = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.FLJKMNDIFFJ(num3);
		IFPJDCLBLOE.KJKHOEOBEPE(num4 >= 0 && num4 <= 2);
		if (num4 >= 0 && num4 <= 2)
		{
			ELBGMBGONBG.sprite = PDAMNNPCIGP.CBCCOEEJCOB($"UIRes/Atlas/ActivityMiniGame/Motorcycle/Img_MotorcycleLevelInfo_Target{num4 + 1}");
		}
		NDKDJMEBOGA.KJKHOEOBEPE(aGIGCLBHAHL != null && num3 > aGIGCLBHAHL.JPHBINHCMEL);
		MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.GPNEALMCAMH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PEDNAMCAMIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumScore");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Restart");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList ");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ELBGMBGONBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Target");
		IFPJDCLBLOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDecoR");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and Obj
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0009: Stack underflow*/ == ((object[])/*Error near IL_0004: Stack underflow*/)[7])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000e: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
	}

	[CompilerGenerated]
	private void DIOLLJKDLLK(int JENJHNLHGFO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}
	}

	public GHAPNGJGHHN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KNLOEPNJDIK.SetTrigger("FadeIn_02");
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		MotorcycleGameManager.HBGHGKJEBNF(checked((int JENJHNLHGFO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC9*/;
		}));
	}
}
