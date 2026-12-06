using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEPANPMDMCK
{
	private EOICOPLMKAL HFFBNOLPGEK;

	private Action<uint, JEPANPMDMCK> JJKNCOLEFOO;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JDHONFBEKIM;

	private GFButton MHOMOFAJEME;

	private Image JLAOPHIJGLJ;

	private Image GBPKIOJKBPO;

	private Image GNFGNIFLLDD;

	private RectTransform BDGMAJFHHKD;

	private RectTransform ABDALNLHEPI;

	private Image JLJOHOMBBEP;

	private RectTransform CIFCNDFMJOM;

	private RectTransform FFLLDOKLDCF;

	private RectTransform CJKOPDBGCLH;

	private RectTransform MLJHELHIKJF;

	private RectTransform PMGIGMFDFMD;

	private RectTransform GPODBHLHPDP;

	private void HCMKIKPHAKM(GameObject PJIBLJBPEAO)
	{
		if (JJKNCOLEFOO != null)
		{
			JJKNCOLEFOO(HFFBNOLPGEK.KHPNDKKKENF.BJHIGAPDGBP, this);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		MHOMOFAJEME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PVPChrAvatarRankItem");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		BDGMAJFHHKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerInfo");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		JLJOHOMBBEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Duty");
		CIFCNDFMJOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LevelRoot");
		FFLLDOKLDCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QualityRoot");
		CJKOPDBGCLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIconRoot");
		MLJHELHIKJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotSelected");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
	}

	public JEPANPMDMCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public unsafe void IALLNHNLPLJ(bool ECACABAAFDJ)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected I, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (IntPtr)(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000d: Stack underflow*/);
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(EOICOPLMKAL DMLAAAJAFLL)
	{
		HFFBNOLPGEK = DMLAAAJAFLL;
		JAIJAOGNCNJ(HFFBNOLPGEK.KHPNDKKKENF);
		JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), DMLAAAJAFLL.CBLHHMLLKCE);
		OJEBPCEDGBL();
	}

	public void HKLJHEHMBNB(bool PPPEAFMFOCE)
	{
		MLJHELHIKJF.gameObject.SetActive(!PPPEAFMFOCE);
	}

	private void JAIJAOGNCNJ(PCODPEIDJAH DMLAAAJAFLL)
	{
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Head", DMLAAAJAFLL.IHCHOJFOAAJ, DMLAAAJAFLL.OKKOOLHAJIJ);
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(DMLAAAJAFLL.LLHOLOLDGHL);
		GNFGNIFLLDD.color = color;
		JLJOHOMBBEP.sprite = APCFNMEIDEM.CKOFPPACCAC(DMLAAAJAFLL.NLICOIEBJDC);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		PMGIGMFDFMD.gameObject.SetActive(AEGBDPPNNHC);
	}

	public uint LDIAODDCMCN()
	{
		if (HFFBNOLPGEK == null)
		{
			return 0u;
		}
		return HFFBNOLPGEK.GOPBIHCCKAD.IHCHOJFOAAJ;
	}

	public void PKBKGFGNFBL(PCODPEIDJAH DMLAAAJAFLL)
	{
		JAIJAOGNCNJ(DMLAAAJAFLL);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MHOMOFAJEME).onClick = HCMKIKPHAKM;
	}

	public void NMPKFNJHIIE(bool NMBFAHLNFFF)
	{
		MHOMOFAJEME.enabled = NMBFAHLNFFF;
	}

	public void GAMHCHLKMLK(bool IDJOLHPECMD)
	{
		CJKOPDBGCLH.gameObject.SetActive(IDJOLHPECMD);
	}

	public unsafe void COGMGLANOMN(bool IDJOLHPECMD)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected I, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = (IntPtr)(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000d: Stack underflow*/);
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ < /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void HGPHDADPPGC(bool IDJOLHPECMD)
	{
		GPODBHLHPDP.gameObject.SetActive(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void BIAOPJMJOEO(Action<uint, JEPANPMDMCK> EKKHGACDHMG)
	{
		JJKNCOLEFOO = EKKHGACDHMG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
