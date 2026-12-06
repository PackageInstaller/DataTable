using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLDHENODBEC
{
	[CompilerGenerated]
	private sealed class BDECPAGBJKM
	{
		public Action<GameObject, CHCOKJOHHDB.FOHJHMANFIJ> buttonAction;

		public OLDHENODBEC _003C_003E4__this;

		internal void JGMENLLIEPM(GameObject go)
		{
			buttonAction?.Invoke(go, _003C_003E4__this.CHDMEIACIGE);
		}

		public BDECPAGBJKM()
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
	}

	private CHCOKJOHHDB.FOHJHMANFIJ CHDMEIACIGE;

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

	public GFButton KGMKBBCKJJO => LMPKOKEOFHB;

	public Animator FGDIJHACOLO => COHNPMOFCIE;

	public void LIFGEAPPCNK(bool NGADOECMJMP)
	{
		FGDIJHACOLO.SetBool("Select", NGADOECMJMP);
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

	public OLDHENODBEC(Transform IIHMKDNGOAA, CHCOKJOHHDB.FOHJHMANFIJ GPOELMKMMCB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CHDMEIACIGE = GPOELMKMMCB;
		GKGCNPEEGMM = true;
		KHBLACCDBMC();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KHBLACCDBMC()
	{
		GKGCNPEEGMM = true;
		JJNDPPCKDNI.alpha = 1f;
		CPJAACCBHAF.alpha = 1f;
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

	public void LNOLELKHBPE(Action<GameObject, CHCOKJOHHDB.FOHJHMANFIJ> MKDIJGDAPFM)
	{
		BDECPAGBJKM CS_0024_003C_003E8__locals4 = new BDECPAGBJKM();
		CS_0024_003C_003E8__locals4.buttonAction = MKDIJGDAPFM;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(LMPKOKEOFHB).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.buttonAction?.Invoke(go, CS_0024_003C_003E8__locals4._003C_003E4__this.CHDMEIACIGE);
		};
	}

	public void MHEEICBDOEE()
	{
		LIFGEAPPCNK(NGADOECMJMP: false);
		MHCKECCEIAH.DCCGIKDBLPO(LMPKOKEOFHB).onClick = null;
		GKGCNPEEGMM = true;
	}
}
