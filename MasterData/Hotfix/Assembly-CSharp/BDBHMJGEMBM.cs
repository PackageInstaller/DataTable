using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDBHMJGEMBM
{
	public EKJCPJOEHML JPCDKDEOKMG;

	private Action<BDBHMJGEMBM> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private RectTransform HDNOCBKKKCH;

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public BDBHMJGEMBM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void PKBKGFGNFBL(EKJCPJOEHML DMLAAAJAFLL, Action<BDBHMJGEMBM> JJKNCOLEFOO = null)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		uint num = Singleton<MHJIIPMGNOD>.Instance.CPCEONDMPAK(JPCDKDEOKMG.IHCHOJFOAAJ, out var CKOJMDAONBB);
		ALECGJNLLNK.text = $"{num}/{CKOJMDAONBB}";
		GCLAMIDCKEG.sprite = APCFNMEIDEM.CBCCOEEJCOB(DMLAAAJAFLL.MFODIOEBNCP);
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, DIMDDAKHCEB.LAFNGHLBGHN(DMLAAAJAFLL.IHCHOJFOAAJ));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void FFGIDBJOHPF()
	{
		bool flag = false;
		foreach (CMEANPILAEG item in Singleton<MHJIIPMGNOD>.Instance.PIFAFIEPHFI(JPCDKDEOKMG.IHCHOJFOAAJ))
		{
			if (Singleton<MHJIIPMGNOD>.Instance.DBOIDFOHEGI(item.IHCHOJFOAAJ))
			{
				string mDODOCLDJJO = "DarkovHandbookItem_{0}";
				if (PGCDLFJOLEL.OOCOIBFDPPE(mDODOCLDJJO, item.IHCHOJFOAAJ) != 1)
				{
					PGCDLFJOLEL.JLMFMPLFJFL(mDODOCLDJJO, 1, item.IHCHOJFOAAJ);
					flag = true;
				}
			}
		}
		if (flag)
		{
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI(DIMDDAKHCEB.LAFNGHLBGHN(JPCDKDEOKMG.IHCHOJFOAAJ));
		}
	}
}
