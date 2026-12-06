using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MKEFCPKJJKB
{
	public GGKNNFIEMNN JPCDKDEOKMG;

	private Action<MKEFCPKJJKB, bool> BBOLIGLOAOC;

	[CompilerGenerated]
	private bool BLKDKJLGANC__BackingField;

	private string FHKKBBIECBO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	public bool FNLGCMJABCJ
	{
		[CompilerGenerated]
		get
		{
			return BLKDKJLGANC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLKDKJLGANC__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(GGKNNFIEMNN KGKDMPAAENL, Action<MKEFCPKJJKB, bool> JJKNCOLEFOO = null)
	{
		JPCDKDEOKMG = KGKDMPAAENL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(KGKDMPAAENL.AKLDKDNDKIP);
		DCLHIBHKHKB.text = ((dataById != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : "");
		GJAAJCJAKJJ(Singleton<MHJIIPMGNOD>.Instance.JJMPEJPHEAC(KGKDMPAAENL.AKLDKDNDKIP));
		uint num = Singleton<MHJIIPMGNOD>.Instance.IJFIOIGKJII(KGKDMPAAENL.AKLDKDNDKIP);
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.AEJFFPJNPCN(KGKDMPAAENL.AKLDKDNDKIP, Singleton<MHJIIPMGNOD>.Instance.HFNKKMCJFON);
		ALECGJNLLNK.text = $"{num}/{num2}";
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, DIMDDAKHCEB.ENPFPEFDJMK(KGKDMPAAENL.AKLDKDNDKIP));
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void GJAAJCJAKJJ(bool MLAEJJNBIAI)
	{
		FNLGCMJABCJ = MLAEJJNBIAI;
		FHKKBBIECBO = HOMJKCMHFCE.OEFJKLGKDEC(2014018);
		KNLOEPNJDIK.SetBool("Unlocked", MLAEJJNBIAI);
	}

	public MKEFCPKJJKB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (!FNLGCMJABCJ)
			{
				PDOCNHDPILG.DLPJCGHFIBL(FHKKBBIECBO);
			}
			else
			{
				BBOLIGLOAOC?.Invoke(this, arg2: true);
			}
		});
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		if (!FNLGCMJABCJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(FHKKBBIECBO);
		}
		else
		{
			BBOLIGLOAOC?.Invoke(this, arg2: true);
		}
	}
}
