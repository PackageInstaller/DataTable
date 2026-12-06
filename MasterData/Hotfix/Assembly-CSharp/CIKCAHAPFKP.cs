using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIKCAHAPFKP
{
	private Action GDLFDPMPIDP;

	private uint AJOLKBDEEKI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton CFPDMAAPMMA;

	private RectTransform LBMJELGEDIE;

	private RectTransform OFCBCPLJACP;

	private Component IABAJICABJM;

	private Component AEAEMNGPIFA;

	private Component OCDFGKPANON;

	private Text DCLHIBHKHKB;

	private Animator EOBHELMIIEL;

	public bool NAOENJOIJJP()
	{
		return CFPDMAAPMMA.interactable;
	}

	public void OOBMAFNFHCM()
	{
		bool flag = Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP(AJOLKBDEEKI);
		bool flag2 = Singleton<HGEHPKLBIDM>.Instance.IAJEAFBLOHF();
		LBMJELGEDIE.KJKHOEOBEPE(flag & flag2);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		GDLFDPMPIDP?.Invoke();
	}

	public void GHFBIPNAGJM(bool LMOJOLOLOCJ)
	{
		CFPDMAAPMMA.interactable = LMOJOLOLOCJ;
	}

	public void FCHGPGONDMM(bool NECKPKCEBJM)
	{
		AGHHMENBCAK(NECKPKCEBJM);
	}

	public void JPPFKIJODAG(Action PJOEPJLIBJB)
	{
		GDLFDPMPIDP = PJOEPJLIBJB;
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CFPDMAAPMMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComBtn2ItemV2");
		LBMJELGEDIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mScrollItem_RedPoint");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		IABAJICABJM = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Training");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Time");
		OCDFGKPANON = EBPOFLJGDIC.GMBACJEEACH<Component>("mSmoothMask");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public CIKCAHAPFKP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(CFPDMAAPMMA).onClick = PHKMMPGAKNC;
	}
}
