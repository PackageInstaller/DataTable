using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONCOKMIIGEG
{
	[CompilerGenerated]
	private sealed class FEPLBGDGBCD
	{
		public Action<int, ONCOKMIIGEG> callBack;

		public ONCOKMIIGEG _003C_003E4__this;

		public FEPLBGDGBCD()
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

		internal void ENHHJPOGFOG(GameObject go)
		{
			if (callBack != null)
			{
				callBack.OIGDDKFNLFK(_003C_003E4__this.LEBLNKIAIOG, _003C_003E4__this);
			}
		}
	}

	public uint DGFOFDJFBIJ;

	private AJKNCHEJGEA DEPDHNIBCJB;

	private AJKNCHEJGEA HNLHHAHFCCO;

	private int LEBLNKIAIOG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton FFMKONOGMHJ;

	private RectTransform KNLFKMJKAFM;

	private Image LMOJAIEHJMC;

	private RectTransform MAKIMJGJMPP;

	private CanvasGroup KAFPIFMJAPG;

	private Image DHAIJNHGOKM;

	public void MHEEICBDOEE()
	{
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			DEPDHNIBCJB = null;
		}
		if (HNLHHAHFCCO != null)
		{
			HNLHHAHFCCO.OFCHJEBIIKP();
			HNLHHAHFCCO = null;
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void LIFGEAPPCNK(bool NMBFAHLNFFF)
	{
		FFMKONOGMHJ.interactable = NMBFAHLNFFF;
	}

	public void ICEGILBLCNF(float LDFDKFBCNIF)
	{
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
		}
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, (object BPHHALPPCME) =>
		{
			EHMDJBPDNHP();
			KNLOEPNJDIK.SetTrigger("FlipDone");
		});
	}

	public void GCIGLEJIGJG(uint LAKMBNMDEAB)
	{
		DGFOFDJFBIJ = LAKMBNMDEAB;
		EJMPIEMBIFP dataById = LKPKEOCIFAI.DABJGLNLOIL.GetDataById(LAKMBNMDEAB);
		LMOJAIEHJMC.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById.KOEOHACHIOF);
		DHAIJNHGOKM.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById.IOHOKFDEBHD);
		LIFGEAPPCNK(NMBFAHLNFFF: false);
		EHMDJBPDNHP();
		KNLOEPNJDIK.SetTrigger("Flip");
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFlipCardEnd, LEBLNKIAIOG, null);
		});
	}

	private void EHMDJBPDNHP()
	{
		KNLOEPNJDIK.ResetTrigger("Flip");
		KNLOEPNJDIK.ResetTrigger("FlipDone");
	}

	public void HMNPJGGCJKO()
	{
		if (HNLHHAHFCCO != null)
		{
			HNLHHAHFCCO.OFCHJEBIIKP();
		}
		KAFPIFMJAPG.alpha = 0f;
	}

	public void PDPNHMKHHCN()
	{
		KNLOEPNJDIK.ResetTrigger("Tip_FadeIn");
		KNLOEPNJDIK.ResetTrigger("Tip_FadeOut");
		KNLOEPNJDIK.SetTrigger("Tip_FadeOut");
	}

	[CompilerGenerated]
	private void OCNDAEPCBLO(object BPHHALPPCME)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFlipCardEnd, LEBLNKIAIOG, null);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLFKMJKAFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ClickRemind");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		MAKIMJGJMPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFliped");
		KAFPIFMJAPG = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ClickRemind");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
	}

	public void LJCOPBIBGJG(int JFDBEBMJNEE, Action<int, ONCOKMIIGEG> LBMGENDDBAI)
	{
		FEPLBGDGBCD CS_0024_003C_003E8__locals6 = new FEPLBGDGBCD();
		CS_0024_003C_003E8__locals6.callBack = LBMGENDDBAI;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		LEBLNKIAIOG = JFDBEBMJNEE;
		KAFPIFMJAPG.alpha = 0f;
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals6.callBack != null)
			{
				CS_0024_003C_003E8__locals6.callBack.OIGDDKFNLFK(CS_0024_003C_003E8__locals6._003C_003E4__this.LEBLNKIAIOG, CS_0024_003C_003E8__locals6._003C_003E4__this);
			}
		});
	}

	public void CPCHGLNICCL()
	{
		KNLOEPNJDIK.ResetTrigger("Tip_FadeIn");
		KNLOEPNJDIK.ResetTrigger("Tip_FadeOut");
		KNLOEPNJDIK.SetTrigger("Tip_FadeIn");
		if (HNLHHAHFCCO != null)
		{
			HNLHHAHFCCO.OFCHJEBIIKP();
		}
		HNLHHAHFCCO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFlipTipsChange, null, null);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void JDHHPBAJLFL(object BPHHALPPCME)
	{
		EHMDJBPDNHP();
		KNLOEPNJDIK.SetTrigger("FlipDone");
	}

	public ONCOKMIIGEG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
