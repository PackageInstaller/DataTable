using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKOLHMNHFPO
{
	[CompilerGenerated]
	private sealed class JILBPGPDALE
	{
		public Action<RectTransform, HGMFEIEDOKA> showMiniPanel;

		public HGMFEIEDOKA targetData;

		internal void AHJGIHDPLNG(LMGPNLCNOJI item)
		{
			showMiniPanel?.Invoke(item.EACCADBFHOD, targetData);
		}

		public JILBPGPDALE()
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

	public LMGPNLCNOJI PHGKCJAAFJF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private ScrollListChild KAJIADBBMCL;

	private Animator KPAJFJPBDLG;

	private Image FIEILNIJNOI;

	private ScrollListChild HACCCNOCALC;

	public void PKBKGFGNFBL(HGMFEIEDOKA CGPKBOLDIDH, Action<RectTransform, HGMFEIEDOKA> FCJGHJOAAEE, Action<LMGPNLCNOJI> OFGMFIFCAIF)
	{
		JILBPGPDALE CS_0024_003C_003E8__locals14 = new JILBPGPDALE();
		CS_0024_003C_003E8__locals14.showMiniPanel = FCJGHJOAAEE;
		CS_0024_003C_003E8__locals14.targetData = CGPKBOLDIDH;
		bool value = CS_0024_003C_003E8__locals14.targetData.ANCLLGMIGPE();
		KPAJFJPBDLG.SetBool("Bool", value);
		KAJIADBBMCL.PNIJEOPHBEE();
		if (CS_0024_003C_003E8__locals14.targetData.HNOBDDMAMNP.PBIPMMHIDBI == 1)
		{
			HACCCNOCALC.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (HACCCNOCALC.transform.childCount <= 0)
			{
				HACCCNOCALC.GHHMGPGKEBD().GetComponentInChildren<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(2007015);
			}
		}
		else
		{
			HACCCNOCALC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (CS_0024_003C_003E8__locals14.targetData.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemGet || CS_0024_003C_003E8__locals14.targetData.NLCEOGLCJCH == MKHGICGKFKH.EsTargetItemSubmit)
		{
			FIEILNIJNOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			KAJIADBBMCL.KJKHOEOBEPE(JLDANEKNAAH: true);
			IOJBJAMMPDH.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals14.targetData.HNOBDDMAMNP.NJMEEHFJBDF);
			PHGKCJAAFJF = new LMGPNLCNOJI(KAJIADBBMCL.JBJILGPFMHJ());
			PHGKCJAAFJF.PKBKGFGNFBL(CS_0024_003C_003E8__locals14.targetData);
			PHGKCJAAFJF.KGAHJENOMPF = (LMGPNLCNOJI item) =>
			{
				NJEDNGHNLKB iCEEOKIEEPA = new NJEDNGHNLKB
				{
					LPPNHNIELOA = (uint)item.POHLCIGMKKL.AAPHKFHNEPB.BGHNGDJOPPC[0],
					PLOJGEPEHHL = item.POHLCIGMKKL.AAPHKFHNEPB.CCFNJIAIHMB
				};
				ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
				{
					NGIAFEBEBLH = item.CAGNPOKILJJ.transform,
					ICEEOKIEEPA = iCEEOKIEEPA
				});
			};
			PHGKCJAAFJF.DFNNCLPCMLC = (LMGPNLCNOJI item) =>
			{
				CS_0024_003C_003E8__locals14.showMiniPanel?.Invoke(item.EACCADBFHOD, CS_0024_003C_003E8__locals14.targetData);
			};
			PHGKCJAAFJF.BIFKILDHBHC = OFGMFIFCAIF;
		}
		else
		{
			FIEILNIJNOI.KJKHOEOBEPE(JLDANEKNAAH: false);
			KAJIADBBMCL.KJKHOEOBEPE(JLDANEKNAAH: false);
			int num = ((CS_0024_003C_003E8__locals14.targetData.NAEJIDJEDKH >= 0) ? CS_0024_003C_003E8__locals14.targetData.NAEJIDJEDKH : 0);
			IOJBJAMMPDH.text = $"{CS_0024_003C_003E8__locals14.targetData.HNOBDDMAMNP.NJMEEHFJBDF.EFBNCCHMFCE}({num}/{CS_0024_003C_003E8__locals14.targetData.AAPHKFHNEPB.CCFNJIAIHMB})";
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		KPAJFJPBDLG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESQuestInfoListItem");
		FIEILNIJNOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLine");
		HACCCNOCALC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpExtraNum");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NKOLHMNHFPO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
