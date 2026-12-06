using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHHIHIICCFP
{
	public uint IHPKLGJAFHC;

	private Action<GHHIHIICCFP> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FHCANGHENJI;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private RectTransform CKPDCAKFEMG;

	private Text ALECGJNLLNK;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IKFDAONOKLM, uint IEODMEENLLC, Action<GHHIHIICCFP> JJKNCOLEFOO = null)
	{
		IHPKLGJAFHC = IKFDAONOKLM;
		BBOLIGLOAOC = JJKNCOLEFOO;
		FDAIFEJKFKN dataById = LKPKEOCIFAI.ICBIMCMNNAP.GetDataById(IKFDAONOKLM);
		ALECGJNLLNK.text = dataById.IFBNBJDBGCH.ToString();
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<MHJIIPMGNOD>.Instance.HKHOPHKBBJC(IKFDAONOKLM);
		CKPDCAKFEMG.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		switch (pNJFNFMIEAA)
		{
		case PNJFNFMIEAA.CanReceive:
			KNLOEPNJDIK.SetInteger("Switch", 1);
			break;
		case PNJFNFMIEAA.Received:
			KNLOEPNJDIK.SetInteger("Switch", 2);
			break;
		default:
			KNLOEPNJDIK.SetInteger("Switch", 0);
			break;
		}
		float width = IIOABMACGMK.parent.AJCPPGBMDJO().rect.width;
		FDAIFEJKFKN dataById2 = LKPKEOCIFAI.ICBIMCMNNAP.GetDataById(IEODMEENLLC);
		float x = (float)dataById.IFBNBJDBGCH / (float)dataById2.IFBNBJDBGCH * width;
		IIOABMACGMK.AJCPPGBMDJO().anchoredPosition = new Vector2(x, 0f);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FHCANGHENJI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Reward");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CKPDCAKFEMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGet");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public GHHIHIICCFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}
}
