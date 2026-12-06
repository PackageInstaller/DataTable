using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DAFEOHMFIMB
{
	public uint PELAELOMLDL;

	public int COACHGFPJNP;

	private Action<DAFEOHMFIMB> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform HCCCMKBBEIF;

	private RectTransform LEAPOPOMDDH;

	private RectTransform BKIKJJGABIC;

	private RectTransform NGAHDLCHJLE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform BLDJJFDKDJN;

	private RectTransform LKCDKLIHMMK;

	private RectTransform NDKDJMEBOGA;

	private RectTransform DLABECIBKKA;

	private Image GCLAMIDCKEG;

	private Image MFKJAPBBBAB;

	private Image OANCPODLMJM;

	private RectTransform OEJJFBBMOGN;

	private TextImgColorList NLCOJDICEGB;

	public DAFEOHMFIMB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				BBOLIGLOAOC?.Invoke(this);
			});
		}
	}

	private static Sprite JLLEHHKNKFM(uint JCLIANGLPBP)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JCLIANGLPBP, ignoreEmpty: true);
		if (dataById != null && !string.IsNullOrEmpty(dataById.HJANMMINPGN))
		{
			return APCFNMEIDEM.OMHIIHAEJCI(dataById.HJANMMINPGN);
		}
		return null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LEAPOPOMDDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoSkin");
		BKIKJJGABIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnSkin");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		LKCDKLIHMMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChoosenLine");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		OANCPODLMJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EffectIcon");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		NLCOJDICEGB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Icon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public void PKBKGFGNFBL(uint JCLIANGLPBP, int JFDBEBMJNEE, bool HDINJBJICMJ, bool OLEJBEIPMIO, bool OAONPMIMEJA, Action<DAFEOHMFIMB> JJKNCOLEFOO = null)
	{
		PELAELOMLDL = JCLIANGLPBP;
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		bool flag = JCLIANGLPBP == 0;
		bool flag2 = MHJIIPMGNOD.DMNLNFKPPFN(JCLIANGLPBP);
		LEAPOPOMDDH.KJKHOEOBEPE(flag);
		BKIKJJGABIC.KJKHOEOBEPE(!flag);
		NGAHDLCHJLE.KJKHOEOBEPE(!flag && !flag2);
		BLDJJFDKDJN.KJKHOEOBEPE(HDINJBJICMJ);
		OEJJFBBMOGN.KJKHOEOBEPE(OLEJBEIPMIO);
		LKCDKLIHMMK.KJKHOEOBEPE(HDINJBJICMJ);
		NDKDJMEBOGA.KJKHOEOBEPE(OAONPMIMEJA);
		if (FFMKONOGMHJ != null)
		{
			FFMKONOGMHJ.interactable = !OLEJBEIPMIO | OAONPMIMEJA;
		}
		if (!flag && GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.NOKAKOLECDM(JLLEHHKNKFM(JCLIANGLPBP));
		}
		int lLHOLOLDGHL = (flag ? null : LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JCLIANGLPBP, ignoreEmpty: true))?.LLHOLOLDGHL ?? 1;
		if (MFKJAPBBBAB != null)
		{
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(lLHOLOLDGHL, MFKJAPBBBAB.color.a);
		}
		bool flag3 = (flag ? null : LKPKEOCIFAI.HOPDEKKEICI.GetDataById(JCLIANGLPBP, ignoreEmpty: true))?.IICELMMHJHB ?? false;
		OANCPODLMJM.KJKHOEOBEPE(!flag);
		if (!flag && OANCPODLMJM != null)
		{
			string oICLNGFHCKK = (flag3 ? "UIRes/Sprites/GeneralUI/Icon_WeaponSkin_Effect" : "UIRes/Sprites/GeneralUI/Icon_WeaponSkin");
			OANCPODLMJM.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(oICLNGFHCKK));
			List<Color> list = ((NLCOJDICEGB != null) ? NLCOJDICEGB.ImageColor : null);
			int num = (flag3 ? 1 : 0);
			if (list != null && num < list.Count)
			{
				OANCPODLMJM.color = list.get_Item(num);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		BBOLIGLOAOC = null;
	}
}
