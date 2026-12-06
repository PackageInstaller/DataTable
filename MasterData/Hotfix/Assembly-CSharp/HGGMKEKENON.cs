using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGGMKEKENON
{
	[CompilerGenerated]
	private sealed class DJLHDCHHADH
	{
		public HGGMKEKENON _003C_003E4__this;

		public Action callback;

		public DJLHDCHHADH()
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

		internal void FCDPDFEACCB(object o)
		{
			_003C_003E4__this.EHMDJBPDNHP();
			_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
			callback.OIGDDKFNLFK();
		}
	}

	private AJKNCHEJGEA DEPDHNIBCJB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text BALPIFAECBK;

	public HGGMKEKENON(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public void MHEEICBDOEE()
	{
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			DEPDHNIBCJB = null;
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void EHMDJBPDNHP()
	{
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
	}

	public void IHFGDHGIMHD(int KFHKDLHKMLC, Action JJKNCOLEFOO = null)
	{
		DJLHDCHHADH CS_0024_003C_003E8__locals5 = new DJLHDCHHADH();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		EHMDJBPDNHP();
		KNLOEPNJDIK.SetTrigger("FadeIn");
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.EHMDJBPDNHP();
			CS_0024_003C_003E8__locals5._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
			CS_0024_003C_003E8__locals5.callback.OIGDDKFNLFK();
		});
	}
}
