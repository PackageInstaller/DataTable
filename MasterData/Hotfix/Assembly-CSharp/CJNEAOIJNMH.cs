using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJNEAOIJNMH
{
	[CompilerGenerated]
	private sealed class EHEFDOBCELB
	{
		public Action<CJNEAOIJNMH, OPGEFOJDONL> callback;

		public CJNEAOIJNMH _003C_003E4__this;

		public OPGEFOJDONL parentItem;

		public EHEFDOBCELB()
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

		internal void PKNAHEPAIAM()
		{
			callback?.Invoke(_003C_003E4__this, parentItem);
		}
	}

	public EOICOPLMKAL EOICOPLMKAL;

	private HEGCPBKNPCI NPCCBAOBGJA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image FJMABGKAJHO;

	private GFButton BHMBNPHKLKN;

	private RectTransform JLGDKALFCCE;

	private RectTransform OKDDFIBONLK;

	private RectTransform DLKGNKNFGEA;

	private RectTransform ABDALNLHEPI;

	private RectTransform NAAPMHGNHLN;

	private ScrollListChild HKDMMOINGKK;

	private RectTransform GJHMBLDOFJB;

	private Image CAIMPMMKIPC;

	private RectTransform LHGOOCCGENF;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void NACCCMIFNFH()
	{
		bool jLDANEKNAAH = false;
		foreach (uint item in Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(EOICOPLMKAL.OMPKIALFHKL))
		{
			if (Singleton<ELCLECKEIGP>.Instance.LMHDMIIJAPK(item, out var _) != 0)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		LHGOOCCGENF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FJMABGKAJHO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Acatar");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		JLGDKALFCCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Check");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		NAAPMHGNHLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlayerAvatar");
		HKDMMOINGKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		GJHMBLDOFJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Starred");
		CAIMPMMKIPC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DormAvatar");
		LHGOOCCGENF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStory");
	}

	public void KEDOHMBGGNA(EOICOPLMKAL HFFBNOLPGEK, OPGEFOJDONL NLOLBPOBECB, Action<CJNEAOIJNMH, OPGEFOJDONL> JJKNCOLEFOO)
	{
		EHEFDOBCELB CS_0024_003C_003E8__locals6 = new EHEFDOBCELB();
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.parentItem = NLOLBPOBECB;
		EOICOPLMKAL = HFFBNOLPGEK;
		BHMBNPHKLKN.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals6.callback?.Invoke(CS_0024_003C_003E8__locals6._003C_003E4__this, CS_0024_003C_003E8__locals6.parentItem);
		});
		CAIMPMMKIPC.sprite = APCFNMEIDEM.BFPDFLJOIIE(HFFBNOLPGEK.DDPHOIPCKLG);
		IIOABMACGMK.gameObject.SetActive(value: true);
		PBAPOINLKED(AEGBDPPNNHC: false);
		CNDIAJBCCCM(Singleton<ELCLECKEIGP>.Instance.NKHPANDHAGB(HFFBNOLPGEK.OMPKIALFHKL));
		NACCCMIFNFH();
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			if (NPCCBAOBGJA == null)
			{
				NPCCBAOBGJA = new HEGCPBKNPCI(HKDMMOINGKK.GHHMGPGKEBD());
			}
			NPCCBAOBGJA.PKBKGFGNFBL(HFFBNOLPGEK);
			HKDMMOINGKK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			HKDMMOINGKK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void CNDIAJBCCCM(bool JHCEDHODBOE)
	{
		GJHMBLDOFJB.KJKHOEOBEPE(JHCEDHODBOE);
	}

	public void PBAPOINLKED(bool AEGBDPPNNHC)
	{
		BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PHLDJPJEFPJ()
	{
		CAIMPMMKIPC.sprite = APCFNMEIDEM.BFPDFLJOIIE(EOICOPLMKAL.DDPHOIPCKLG);
		if (NPCCBAOBGJA == null)
		{
			NPCCBAOBGJA = new HEGCPBKNPCI(HKDMMOINGKK.GHHMGPGKEBD());
		}
		NPCCBAOBGJA.PKBKGFGNFBL(EOICOPLMKAL);
	}

	public CJNEAOIJNMH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FJMABGKAJHO.KJKHOEOBEPE(JLDANEKNAAH: false);
		CAIMPMMKIPC.KJKHOEOBEPE(JLDANEKNAAH: true);
	}
}
