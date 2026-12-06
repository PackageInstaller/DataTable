using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CCNMALMDCNO
{
	public RectTransform ENOCCJNCOLM;

	public RectTransform LEBBIHCGBFA;

	public Animator FLGHHEENHNC;

	public UIAutoChangeLayout PLHIBHEOMOB;

	public CanvasGroup HNLFLKDHILM;

	public RectTransform BCDKLNKHDFI;

	public Text IOJBJAMMPDH;

	public UIAniEventReceive IOGDKHGNBCJ;

	private AJKNCHEJGEA GCOFJOPMKIG;

	private AJKNCHEJGEA POMJAFHMFNI;

	private const string AMGLJHOLDIH = "Switch";

	private bool FIGGPHFBGGE;

	public bool PKAEFIGJJHL;

	private bool KKCIJDDDLLI;

	public CCNMALMDCNO()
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

	private void DPBNBCHCJHM(object BPNAMLNEDMJ = null)
	{
		IEADKNKDOKI(EKEODFALBLB.FadeOut);
		KKCIJDDDLLI = false;
		PKAEFIGJJHL = true;
		GCOFJOPMKIG?.OFCHJEBIIKP();
		GCOFJOPMKIG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, BAFLHDKCBMD);
	}

	public void JEAFOALLLIO()
	{
		GCOFJOPMKIG?.OFCHJEBIIKP();
		PKAEFIGJJHL = false;
	}

	public void OBBAHOMKLNP(bool APPJJMJAIAG)
	{
		KKCIJDDDLLI = true;
		POMJAFHMFNI?.OFCHJEBIIKP();
		if (APPJJMJAIAG)
		{
			DPBNBCHCJHM();
		}
		else
		{
			POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, DPBNBCHCJHM);
		}
	}

	public void KPNJIJCLFOD()
	{
		float height = BCDKLNKHDFI.rect.height;
		PLHIBHEOMOB.mVerticalMaxValue = height;
	}

	public void GCOIBHGFMOC()
	{
		GCOFJOPMKIG?.OFCHJEBIIKP();
		POMJAFHMFNI?.OFCHJEBIIKP();
		FIGGPHFBGGE = false;
		PKAEFIGJJHL = false;
		KKCIJDDDLLI = false;
	}

	public void GDCNKNLNPAN(LuaBindingNew NFOHEPHCHGM)
	{
		AGAKLCLLJEN.DEEGNNPPAOH<RectTransform>(NFOHEPHCHGM, "mTrans_Dot", out ENOCCJNCOLM);
		AGAKLCLLJEN.DEEGNNPPAOH<Animator>(NFOHEPHCHGM, "mAnimator_Extra", out FLGHHEENHNC);
		AGAKLCLLJEN.DEEGNNPPAOH<UIAutoChangeLayout>(NFOHEPHCHGM, "mUIAutoChangeLayout_Layout", out PLHIBHEOMOB);
		AGAKLCLLJEN.DEEGNNPPAOH<CanvasGroup>(NFOHEPHCHGM, "mCanvasGroup_Layout", out HNLFLKDHILM);
		AGAKLCLLJEN.DEEGNNPPAOH<RectTransform>(NFOHEPHCHGM, "mTrans_UIRoot", out BCDKLNKHDFI);
		AGAKLCLLJEN.DEEGNNPPAOH<RectTransform>(NFOHEPHCHGM, "mTrans_DotIfo", out LEBBIHCGBFA);
		AGAKLCLLJEN.DEEGNNPPAOH<Text>(NFOHEPHCHGM, "mText_Target", out IOJBJAMMPDH);
		IOGDKHGNBCJ = FLGHHEENHNC.gameObject.GetComponent<UIAniEventReceive>();
		BECGLGNGOJH();
	}

	public bool AHJBKGDNEHJ()
	{
		if (PKAEFIGJJHL)
		{
			return FIGGPHFBGGE;
		}
		return false;
	}

	public void OMNGOOFBPOM(GKCAJHOMOPH JBMFNALODFH)
	{
		if (!KKCIJDDDLLI)
		{
			HNLFLKDHILM.alpha = 1f;
			AGAKLCLLJEN.FPNPPHIPMGF(BCDKLNKHDFI, ECACABAAFDJ: true);
		}
	}

	private void BECGLGNGOJH()
	{
		FLGHHEENHNC.keepAnimatorControllerStateOnDisable = true;
		PLHIBHEOMOB.startAction = OHIGCCJJOAF;
		PLHIBHEOMOB.finishAction = FPCBIAPPOAD;
		HNLFLKDHILM.alpha = 1f;
		HNLFLKDHILM.blocksRaycasts = false;
		FIGGPHFBGGE = false;
	}

	public void BAFLHDKCBMD(object BPNAMLNEDMJ)
	{
		PLHIBHEOMOB.BAFLHDKCBMD();
	}

	public void DPGJMFKNHJC()
	{
		POMJAFHMFNI?.OFCHJEBIIKP();
		KKCIJDDDLLI = false;
	}

	public bool IEADKNKDOKI(EKEODFALBLB NLIOFANCMLP)
	{
		if (NLIOFANCMLP < EKEODFALBLB.FadeIn)
		{
			return false;
		}
		if (FLGHHEENHNC.GetInteger("Switch") == (int)NLIOFANCMLP)
		{
			return false;
		}
		FLGHHEENHNC.SetInteger("Switch", (int)NLIOFANCMLP);
		return true;
	}

	public void OHIGCCJJOAF()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(BCDKLNKHDFI, ECACABAAFDJ: true);
		PKAEFIGJJHL = false;
		FIGGPHFBGGE = false;
	}

	public void FPCBIAPPOAD()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(BCDKLNKHDFI, ECACABAAFDJ: false);
		PKAEFIGJJHL = false;
		FIGGPHFBGGE = true;
	}

	public void BFELELLJBPF(string EFAOABPGIJN)
	{
		IOJBJAMMPDH.text = EFAOABPGIJN;
	}
}
