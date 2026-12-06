using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BKKGACKOHHE
{
	[CompilerGenerated]
	private sealed class MAIFBELDJCJ
	{
		public Action<EOICOPLMKAL> callback;

		public EOICOPLMKAL gunCmdData;

		public MAIFBELDJCJ()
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

		internal void IFFCOFKOEBA()
		{
			callback?.Invoke(gunCmdData);
		}
	}

	private HEGCPBKNPCI HLBOGPEBPFM;

	private EOICOPLMKAL BHADJBBLBDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	private Image JLAOPHIJGLJ;

	private GFButton EIIGOGEMOOD;

	private Animator HADIONIHGDO;

	private RectTransform JHDCMNKNMNF;

	private RectTransform DFOHAOMJPJG;

	private RectTransform HMOBGFEKGDA;

	private RectTransform MEPDEHFKNLD;

	private Text AMFPGGLMNAH;

	private ScrollListChild ALNGOPFLMAD;

	private Image GCLAMIDCKEG;

	public void OFDJOIFNJJO(string EFAOABPGIJN)
	{
		JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
		DFOHAOMJPJG.KJKHOEOBEPE(JLDANEKNAAH: true);
		HMOBGFEKGDA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MEPDEHFKNLD.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		AMFPGGLMNAH.text = EFAOABPGIJN;
	}

	public void NHICBKADMAO(EOICOPLMKAL HFFBNOLPGEK, Action<EOICOPLMKAL> JJKNCOLEFOO)
	{
		MAIFBELDJCJ CS_0024_003C_003E8__locals12 = new MAIFBELDJCJ();
		CS_0024_003C_003E8__locals12.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals12.gunCmdData = HFFBNOLPGEK;
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		ALNGOPFLMAD.KJKHOEOBEPE(!CS_0024_003C_003E8__locals12.gunCmdData.AFJBHENALFN && CS_0024_003C_003E8__locals12.gunCmdData.GNJKHHNHNDO != null);
		JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BHADJBBLBDL = CS_0024_003C_003E8__locals12.gunCmdData;
		if (CS_0024_003C_003E8__locals12.gunCmdData.AFJBHENALFN)
		{
			CLHFHGJABNF cLHFHGJABNF = CS_0024_003C_003E8__locals12.gunCmdData.FFHKAFDGNAD;
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", cLHFHGJABNF.EIKDDGKKAMG);
			DCLHIBHKHKB.text = cLHFHGJABNF.LOFOELMBDBM.EFBNCCHMFCE;
			DFOHAOMJPJG.KJKHOEOBEPE(JLDANEKNAAH: false);
			HMOBGFEKGDA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MEPDEHFKNLD.KJKHOEOBEPE(JLDANEKNAAH: false);
			JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", CS_0024_003C_003E8__locals12.gunCmdData.FFHKAFDGNAD.EIKDDGKKAMG);
			DCLHIBHKHKB.text = CS_0024_003C_003E8__locals12.gunCmdData.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE;
			HADIONIHGDO.SetBool("Bool", value: false);
			HLBOGPEBPFM.PKBKGFGNFBL(CS_0024_003C_003E8__locals12.gunCmdData);
		}
		EIIGOGEMOOD.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals12.callback?.Invoke(CS_0024_003C_003E8__locals12.gunCmdData);
		});
	}

	public void ECDCGNFDDGF(Sprite IFECOKPIPNB)
	{
		GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
	}

	public void PAPOKOHEKNB(FBMAHOJBHKD.NAHPBEBEEFN FHGKJFOLBHK)
	{
		if (BHADJBBLBDL == null || !BHADJBBLBDL.AFJBHENALFN)
		{
			JHDCMNKNMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
			DFOHAOMJPJG.KJKHOEOBEPE(JLDANEKNAAH: false);
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HMOBGFEKGDA.KJKHOEOBEPE(FHGKJFOLBHK == FBMAHOJBHKD.NAHPBEBEEFN.Assessing);
			MEPDEHFKNLD.KJKHOEOBEPE(FHGKJFOLBHK == FBMAHOJBHKD.NAHPBEBEEFN.Assessed);
		}
	}

	public void LIECKMJFODD()
	{
		if (BHADJBBLBDL.AFJBHENALFN)
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<uint, EOICOPLMKAL.KEMLMCIDHHN.BNFBENOEGHM> item in BHADJBBLBDL.ELDEJPJCNJA.PBIIDPDPKDC)
		{
			if (item.Value.BMPNJPBGDOI == EOICOPLMKAL.KEMLMCIDHHN.KCBJJCNFAHO.Completed)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = BHADJBBLBDL.ELDEJPJCNJA.GGJLNEFJKAD >= BHADJBBLBDL.ELDEJPJCNJA.CCHPDBMHBCK && !BHADJBBLBDL.ELDEJPJCNJA.EDLALKJILIH;
		HDNOCBKKKCH.KJKHOEOBEPE(flag2 | flag);
	}

	public BKKGACKOHHE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HLBOGPEBPFM = new HEGCPBKNPCI((ALNGOPFLMAD.transform.childCount <= 0) ? ALNGOPFLMAD.GHHMGPGKEBD() : ALNGOPFLMAD.transform.GetChild(0));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		EIIGOGEMOOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterChrItemV2");
		HADIONIHGDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterChrItemV2");
		JHDCMNKNMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_State");
		DFOHAOMJPJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Progress");
		HMOBGFEKGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assessing");
		MEPDEHFKNLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assessed");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ALNGOPFLMAD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Love");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void PMIBPHFKOAG(bool DOPNDNCHIAB)
	{
		EIIGOGEMOOD.enabled = DOPNDNCHIAB;
	}
}
