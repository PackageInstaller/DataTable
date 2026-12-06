using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEPMLGDKPOF
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LMHIFIAEHPA;

	private Image CGDKCAEAMGM;

	private RectTransform LBJAMBJGDIO;

	private RectTransform GKDDENBLEGI;

	private void FPNPPHIPMGF(GameObject BPNAMLNEDMJ, bool JLDANEKNAAH)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I8, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		LMHIFIAEHPA.KJKHOEOBEPE(!JMIBAFKJDJF);
		LBJAMBJGDIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		GKDDENBLEGI.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public EEPMLGDKPOF(Transform PJIBLJBPEAO, Transform NMMILDIJDLE)
	{
		Transform iIHMKDNGOAA = Object.Instantiate(PJIBLJBPEAO, NMMILDIJDLE);
		CABFAEFNFJI(iIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LMHIFIAEHPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNone");
		CGDKCAEAMGM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LIne");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
	}

	public void HJCHHKHHIBM(bool PJNKFFFHGFO)
	{
		GKDDENBLEGI.KJKHOEOBEPE(!PJNKFFFHGFO);
		LBJAMBJGDIO.KJKHOEOBEPE(PJNKFFFHGFO);
	}

	public void GPAHFGCPCKK(Color DEMILDDLMBN)
	{
		CGDKCAEAMGM.color = DEMILDDLMBN;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
