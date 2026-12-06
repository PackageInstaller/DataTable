using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLHCBFMJNKA
{
	public int JFDBEBMJNEE;

	public FJLEPBIOPKO DMLAAAJAFLL;

	public Action<GLHCBFMJNKA> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MDPHBEDHNFI;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform NDKDJMEBOGA;

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, FJLEPBIOPKO DMLAAAJAFLL, Action<GLHCBFMJNKA> FAPMMFAGJFE)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		this.FAPMMFAGJFE = FAPMMFAGJFE;
		KNLOEPNJDIK.SetBool("Bool", value: true);
		NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MDPHBEDHNFI.text = DMLAAAJAFLL.FGEANDDHBBM.EFBNCCHMFCE;
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		FAPMMFAGJFE?.Invoke(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GLHCBFMJNKA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			FAPMMFAGJFE?.Invoke(this);
		});
	}

	public void MHEEICBDOEE()
	{
	}
}
