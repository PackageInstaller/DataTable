using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLGGABCPDAC
{
	public Animator FLGHHEENHNC;

	public Text IOJBJAMMPDH;

	public RectTransform OCJJGAOBAFC;

	public UIAniEventReceive IOGDKHGNBCJ;

	public RectTransform FMPFMMFMOHP;

	private AJKNCHEJGEA GCOFJOPMKIG;

	private AJKNCHEJGEA POMJAFHMFNI;

	private const string AMGLJHOLDIH = "Switch";

	private bool FIGGPHFBGGE;

	public void BFELELLJBPF(string EFAOABPGIJN)
	{
		IOJBJAMMPDH.text = EFAOABPGIJN;
	}

	public void GCOIBHGFMOC()
	{
		GCOFJOPMKIG?.OFCHJEBIIKP();
		POMJAFHMFNI?.OFCHJEBIIKP();
		FIGGPHFBGGE = false;
	}

	public DLGGABCPDAC()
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

	public void BAFLHDKCBMD(object BPNAMLNEDMJ)
	{
		OCJJGAOBAFC.gameObject.SetActive(value: false);
	}

	private void DPBNBCHCJHM(object BPNAMLNEDMJ = null)
	{
		IEADKNKDOKI(MFAELAJKJFA.FadeOut);
		GCOFJOPMKIG?.OFCHJEBIIKP();
		GCOFJOPMKIG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, BAFLHDKCBMD);
	}

	private void BECGLGNGOJH()
	{
		FLGHHEENHNC.keepAnimatorControllerStateOnDisable = true;
		FIGGPHFBGGE = false;
	}

	public void JEAFOALLLIO()
	{
		GCOFJOPMKIG?.OFCHJEBIIKP();
	}

	public bool IEADKNKDOKI(MFAELAJKJFA NLIOFANCMLP)
	{
		if (NLIOFANCMLP < MFAELAJKJFA.FadeIn)
		{
			return false;
		}
		if (FLGHHEENHNC.GetInteger("Switch") == (int)NLIOFANCMLP)
		{
			return false;
		}
		OCJJGAOBAFC.gameObject.SetActive(value: true);
		if (null != FMPFMMFMOHP)
		{
			FMPFMMFMOHP.gameObject.SetActive(NLIOFANCMLP != MFAELAJKJFA.FadeOut);
		}
		FLGHHEENHNC.SetInteger("Switch", (int)NLIOFANCMLP);
		return true;
	}

	public void DPGJMFKNHJC()
	{
		POMJAFHMFNI?.OFCHJEBIIKP();
	}

	public void HMKPMJGLNIC(Transform OFMMBJAKPIN)
	{
		FMPFMMFMOHP = OFMMBJAKPIN as RectTransform;
	}

	public void GDCNKNLNPAN(LuaBindingNew NFOHEPHCHGM)
	{
		AGAKLCLLJEN.DEEGNNPPAOH<Animator>(NFOHEPHCHGM, "mAnimator_Self", out FLGHHEENHNC);
		AGAKLCLLJEN.DEEGNNPPAOH<Text>(NFOHEPHCHGM, "mText_Target", out IOJBJAMMPDH);
		AGAKLCLLJEN.DEEGNNPPAOH<RectTransform>(NFOHEPHCHGM, "mRoot", out OCJJGAOBAFC);
		IOGDKHGNBCJ = FLGHHEENHNC.gameObject.GetComponent<UIAniEventReceive>();
		BECGLGNGOJH();
	}

	public void OBBAHOMKLNP(bool APPJJMJAIAG)
	{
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
}
