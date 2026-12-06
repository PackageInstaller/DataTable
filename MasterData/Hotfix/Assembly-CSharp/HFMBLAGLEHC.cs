using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFMBLAGLEHC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MLKDHFOFLBM DMLAAAJAFLL;

	private Action JJKNCOLEFOO;

	private DBAKBFIAOEF AFIJILDNLML;

	private bool HAHNJGOEIAN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private HorizontalLayoutGroup LKDDAEIHCLD;

	private Image GCLAMIDCKEG;

	private Text BHLKDEBBJAB;

	private Text ACHMCPDFFNM;

	private Text LAKMFLNPHIH;

	private Animator EOBHELMIIEL;

	public HFMBLAGLEHC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is CLKFGDABJLB cLKFGDABJLB)
		{
			DMLAAAJAFLL = cLKFGDABJLB.DMLAAAJAFLL;
			JJKNCOLEFOO = cLKFGDABJLB.JJKNCOLEFOO;
			AFIJILDNLML = cLKFGDABJLB.AFIJILDNLML;
		}
	}

	private void LBCCEJJHPBL()
	{
		if (DMLAAAJAFLL != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.EIDICMGOFBF(DMLAAAJAFLL.HJANMMINPGN);
			ACHMCPDFFNM.text = DMLAAAJAFLL.GKCAAAOKOLC.EFBNCCHMFCE;
			LAKMFLNPHIH.text = HOMJKCMHFCE.OEFJKLGKDEC(901024);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (AFIJILDNLML != null)
		{
			AFIJILDNLML.BLHNJHGKCPH = true;
		}
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(GDAFPBPJKPG))
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
			{
				ENGADFKMDHK();
			};
		}
		else
		{
			ENGADFKMDHK();
		}
	}

	[CompilerGenerated]
	private void GLKAPKAFOEO(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<AccountNetCmdHandler>.Instance.EIHKBNCHOHM = false;
		LBCCEJJHPBL();
	}

	private void ENGADFKMDHK()
	{
		if (!HAHNJGOEIAN && !KPCIBNFPOPH())
		{
			HAHNJGOEIAN = true;
			Singleton<AccountNetCmdHandler>.Instance.EFNDLLGAHCI(DMLAAAJAFLL.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComNewFunctionUnlockPanelV2);
				JJKNCOLEFOO?.Invoke();
				_ = DMLAAAJAFLL;
			});
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (Singleton<AccountNetCmdHandler>.Instance.HNLNBLPJINH() && AFIJILDNLML != null)
		{
			AFIJILDNLML.BLHNJHGKCPH = false;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LKDDAEIHCLD = EBPOFLJGDIC.GMBACJEEACH<HorizontalLayoutGroup>("mContent_");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BHLKDEBBJAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Next");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		LAKMFLNPHIH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Unlock");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void DEKKPIGIABP(int FBALCCPOKGO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComNewFunctionUnlockPanelV2);
		JJKNCOLEFOO?.Invoke();
		_ = DMLAAAJAFLL;
	}

	private bool KPCIBNFPOPH()
	{
		if (EOBHELMIIEL == null)
		{
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("FadeIn") && currentAnimatorStateInfo.normalizedTime < 1f)
		{
			return true;
		}
		return false;
	}
}
