using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EALKINBFCBH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Action GABHIJJKEOE;

	private AJKNCHEJGEA POMJAFHMFNI;

	private AJKNCHEJGEA CKKJLOJBDEM;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image DHAIJNHGOKM;

	protected override void FALCDMCOLAO()
	{
		CKKJLOJBDEM?.OFCHJEBIIKP();
		POMJAFHMFNI?.OFCHJEBIIKP();
		GABHIJJKEOE?.Invoke();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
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

	public EALKINBFCBH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is JKPHNDMHIMP jKPHNDMHIMP)
		{
			GABHIJJKEOE = jKPHNDMHIMP.GABHIJJKEOE;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (DHAIJNHGOKM != null)
		{
			DHAIJNHGOKM.raycastTarget = true;
		}
		float num = 0f;
		AnimationClip[] animationClips = KNLOEPNJDIK.runtimeAnimatorController.animationClips;
		if (animationClips != null)
		{
			AnimationClip[] array = animationClips;
			foreach (AnimationClip animationClip in array)
			{
				if (animationClip.name.Contains("FadeIn"))
				{
					num = animationClip.length;
				}
			}
		}
		if (num == 0f)
		{
			num = 1f;
		}
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAnniversaryGlobal1stRewardDialog);
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
