using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOIHLBOAJCK
{
	public uint FPFOLIDNJCA;

	public int COACHGFPJNP;

	private Action<AOIHLBOAJCK> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform MBMCIEDOFJP;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HDNOCBKKKCH;

	private Text ALECGJNLLNK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public AOIHLBOAJCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (!(FFMKONOGMHJ != null))
		{
			return;
		}
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (FPFOLIDNJCA != 0)
			{
				BBOLIGLOAOC?.Invoke(this);
			}
		});
	}

	public static void MJFIFKDFKAK(uint GLMHFKJLMDP, out int DCOALNEHDLD, out int CKOJMDAONBB)
	{
		DCOALNEHDLD = 0;
		CKOJMDAONBB = 0;
		IEDPEDKKNKN dataById = LKPKEOCIFAI.OMGIPFGHBNP.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[i];
			if (LKPKEOCIFAI.MGADKEJCHOL.GetDataById(num, ignoreEmpty: true) != null)
			{
				CKOJMDAONBB++;
				if (MHJIIPMGNOD.DMNLNFKPPFN(num))
				{
					DCOALNEHDLD++;
				}
			}
		}
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		if (FPFOLIDNJCA != 0)
		{
			BBOLIGLOAOC?.Invoke(this);
		}
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, int JFDBEBMJNEE, Action<AOIHLBOAJCK> JJKNCOLEFOO = null)
	{
		FPFOLIDNJCA = GLMHFKJLMDP;
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		bool flag = GLMHFKJLMDP == 0;
		OBOEPKHJEBJ.KJKHOEOBEPE(flag);
		MBMCIEDOFJP.KJKHOEOBEPE(!flag);
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.interactable = !flag;
		}
		HDNOCBKKKCH.KJKHOEOBEPE(!flag && MHJIIPMGNOD.OLMEPMHNHED(GLMHFKJLMDP));
		if (!flag)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = ((dataById != null && dataById.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
			}
			if (GCLAMIDCKEG != null && dataById != null)
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.LLABCDOFIJG("Avatar", dataById.CLPIBAHMDDP));
			}
			if (ALECGJNLLNK != null)
			{
				MJFIFKDFKAK(GLMHFKJLMDP, out var DCOALNEHDLD, out var CKOJMDAONBB);
				ALECGJNLLNK.text = $"{DCOALNEHDLD}/{CKOJMDAONBB}";
			}
		}
	}

	public void MHEEICBDOEE()
	{
		BBOLIGLOAOC = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
