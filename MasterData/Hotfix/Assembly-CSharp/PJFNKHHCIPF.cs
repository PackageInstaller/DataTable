using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PJFNKHHCIPF
{
	[CompilerGenerated]
	private sealed class DHMLHPBCEIG
	{
		public Action action;

		internal void PMOCBGPEMGF()
		{
			action?.Invoke();
		}

		public DHMLHPBCEIG()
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

	private LuaBindingNew[] JFCGFNCHCGB = new LuaBindingNew[2];

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text LDIMAGLOLCN;

	private GFButton FPOPNBLDLAH;

	private RectTransform JHDCMNKNMNF;

	private RectTransform CDJGOMODJAB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform KPCKEDONDFO;

	private RectTransform ADJPNNADOCP;

	private Image DFPALKFMADL;

	private Image IACGPIFINCP;

	private TextImgColorList FDBBOPGJFGJ;

	private TextImgColorList FEJEJAOOFPN;

	private void GHOIMFHFKNO()
	{
		CDJGOMODJAB.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < 2; i++)
		{
			Transform child = JHDCMNKNMNF.transform.GetChild(i);
			JFCGFNCHCGB[i] = child.GetComponent<LuaBindingNew>();
		}
	}

	public void ACOPPHBBEJO(float EGFNLOJKJML, float KIGFCKJIJIA)
	{
		JHDCMNKNMNF.KJKHOEOBEPE(EGFNLOJKJML >= 0f || KIGFCKJIJIA >= 0f);
		KPCKEDONDFO.KJKHOEOBEPE(EGFNLOJKJML >= 0f);
		ADJPNNADOCP.KJKHOEOBEPE(KIGFCKJIJIA >= 0f);
		DFPALKFMADL.fillAmount = EGFNLOJKJML;
		bool flag = Math.Abs(EGFNLOJKJML - 1f) < 1E-07f;
		DFPALKFMADL.color = (flag ? FDBBOPGJFGJ.ImageColor.get_Item(1) : FDBBOPGJFGJ.ImageColor.get_Item(0));
		bool flag2 = Math.Abs(KIGFCKJIJIA - 1f) < 1E-07f;
		IACGPIFINCP.fillAmount = KIGFCKJIJIA;
		IACGPIFINCP.color = (flag2 ? FEJEJAOOFPN.ImageColor.get_Item(1) : FEJEJAOOFPN.ImageColor.get_Item(0));
		LIECKMJFODD(flag | flag2);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void AICNHBJDLHD(string GJIIOODDIFH, Action EKKHGACDHMG)
	{
		DHMLHPBCEIG CS_0024_003C_003E8__locals2 = new DHMLHPBCEIG();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		DCLHIBHKHKB.text = GJIIOODDIFH;
		FPOPNBLDLAH.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FPOPNBLDLAH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ControlRoomMainItem");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		KPCKEDONDFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Resource");
		ADJPNNADOCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stamina");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		IACGPIFINCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar1");
		FDBBOPGJFGJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar");
		FEJEJAOOFPN = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar1");
	}

	public PJFNKHHCIPF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GHOIMFHFKNO();
	}

	public void LIECKMJFODD(bool ECACABAAFDJ)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PHBKPPNEBAF(int INBEPFFJIJG = 0)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(400010, INBEPFFJIJG);
		LDIMAGLOLCN.text = text;
		CDJGOMODJAB.KJKHOEOBEPE(INBEPFFJIJG > 0);
	}
}
