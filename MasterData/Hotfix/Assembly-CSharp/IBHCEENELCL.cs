using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBHCEENELCL
{
	public IDAHHPMGNIM JFBEOLMEIHD;

	private Action<IDAHHPMGNIM> BBOLIGLOAOC;

	private bool GKGCNPEEGMM = true;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton LMPKOKEOFHB;

	private Image FBPFHJJKHJC;

	private Image LDGBOPJEGKN;

	private Animator COHNPMOFCIE;

	private CanvasGroup JJNDPPCKDNI;

	private CanvasGroup CPJAACCBHAF;

	public void LIFGEAPPCNK(bool NGADOECMJMP)
	{
		COHNPMOFCIE.SetBool("Select", NGADOECMJMP);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(JFBEOLMEIHD);
	}

	public void KHBLACCDBMC()
	{
		GKGCNPEEGMM = true;
		JJNDPPCKDNI.alpha = 1f;
		CPJAACCBHAF.alpha = 1f;
	}

	public IBHCEENELCL(Transform IIHMKDNGOAA, IDAHHPMGNIM PAPJDGEPNMB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		COHNPMOFCIE.keepAnimatorControllerStateOnDisable = true;
		JFBEOLMEIHD = PAPJDGEPNMB;
		KHBLACCDBMC();
		LMPKOKEOFHB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(JFBEOLMEIHD);
		});
	}

	public void JIJMCNJCLGC()
	{
		if (GKGCNPEEGMM)
		{
			JJNDPPCKDNI.alpha = 0.3f;
			CPJAACCBHAF.alpha = 1f;
			GKGCNPEEGMM = false;
		}
		else
		{
			float alpha = JJNDPPCKDNI.alpha;
			float alpha2 = CPJAACCBHAF.alpha;
			JJNDPPCKDNI.alpha = alpha2;
			CPJAACCBHAF.alpha = alpha;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LMPKOKEOFHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SettlementStatisticsTabItem");
		FBPFHJJKHJC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgArrow1");
		LDGBOPJEGKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgArrow2");
		COHNPMOFCIE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_SettlementStatisticsTabItem");
		JJNDPPCKDNI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgArrow1");
		CPJAACCBHAF = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgArrow2");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		LIFGEAPPCNK(NGADOECMJMP: false);
		MHCKECCEIAH.DCCGIKDBLPO(LMPKOKEOFHB).onClick = null;
		GKGCNPEEGMM = true;
	}

	public void LNOLELKHBPE(Action<IDAHHPMGNIM> JJKNCOLEFOO)
	{
		BBOLIGLOAOC = JJKNCOLEFOO;
	}
}
