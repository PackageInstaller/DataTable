using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFBJECAJJFP
{
	private string EFAOABPGIJN;

	private float LMPKNNDBFFF;

	private LuaBindingNew BBMNEBPFMPL;

	private Text EGGFMCMCMOK;

	private Animator EOBHELMIIEL;

	private int JFDBEBMJNEE;

	private Action<JFBJECAJJFP> LCMDOBLNADB;

	public void AABGAEPKMDC(Action<JFBJECAJJFP> JJKNCOLEFOO)
	{
		LCMDOBLNADB = (Action<JFBJECAJJFP>)Delegate.Combine(LCMDOBLNADB, JJKNCOLEFOO);
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
	}

	public void GCOIBHGFMOC()
	{
		EFAOABPGIJN = null;
		BBMNEBPFMPL = null;
	}

	public void JFMPBAPKJHD(GameObject IIHMKDNGOAA)
	{
		BBMNEBPFMPL = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(IIHMKDNGOAA);
		BBMNEBPFMPL.DEEGNNPPAOH<Text>("mText_Content", out EGGFMCMCMOK);
		BBMNEBPFMPL.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
	}

	public JFBJECAJJFP()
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

	public void FJCKNDEFDKB()
	{
		AGAKLCLLJEN.MEGBENKDIPG(EGGFMCMCMOK, EFAOABPGIJN);
		float lMPKNNDBFFF = LMPKNNDBFFF;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(lMPKNNDBFFF, (object DMLAAAJAFLL) =>
		{
			MKMMHBMJNEE();
		});
		AGAKLCLLJEN.FPNPPHIPMGF(BBMNEBPFMPL, ECACABAAFDJ: true);
	}

	public void HCDLKCNIDHJ()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(BBMNEBPFMPL, ECACABAAFDJ: false);
		LCMDOBLNADB?.Invoke(this);
	}

	public void MKMMHBMJNEE()
	{
		float pBJNMIALFIJ = (float)AGAKLCLLJEN.JKJOPJLNFIP(EOBHELMIIEL, "FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object DMLAAAJAFLL) =>
		{
			HCDLKCNIDHJ();
		});
	}

	[CompilerGenerated]
	private void APEOEJBOFJP(object DMLAAAJAFLL)
	{
		HCDLKCNIDHJ();
	}

	public int CMHGEDJMCAC()
	{
		return JFDBEBMJNEE;
	}

	[CompilerGenerated]
	private void MOBIHCPPKND(object DMLAAAJAFLL)
	{
		MKMMHBMJNEE();
	}

	public void PKBKGFGNFBL(string EFAOABPGIJN, float LMPKNNDBFFF)
	{
		this.EFAOABPGIJN = EFAOABPGIJN;
		this.LMPKNNDBFFF = LMPKNNDBFFF;
	}
}
