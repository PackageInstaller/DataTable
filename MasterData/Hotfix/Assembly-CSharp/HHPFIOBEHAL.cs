using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHPFIOBEHAL
{
	public OIHBFLBCKLK HMLFCFNGJMP;

	public LBNLMEEKMBK JPCDKDEOKMG;

	public int COACHGFPJNP;

	public uint DJFAINDJOPE;

	public uint FPFOLIDNJCA;

	public uint NILLKHFFKNO;

	private Action<HHPFIOBEHAL, bool> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform GECOEHONMFC;

	private GFButton AONKEBJOKMA;

	private ScrollListChild APELNILJOHC;

	private RectTransform KOKHBFLAPBP;

	private RectTransform NFCAEGECMNG;

	private RectTransform POFHMEEPLIK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, LBNLMEEKMBK OEJDNPCJFKC, bool OCGFPIIHEIM, Action<HHPFIOBEHAL, bool> JJKNCOLEFOO)
	{
		COACHGFPJNP = JFDBEBMJNEE;
		JPCDKDEOKMG = OEJDNPCJFKC;
		DJFAINDJOPE = OEJDNPCJFKC.ANMNDKFBGLL;
		BBOLIGLOAOC = JJKNCOLEFOO;
		GECOEHONMFC.KJKHOEOBEPE(OEJDNPCJFKC.JCKLKPMBLED);
		KOKHBFLAPBP.KJKHOEOBEPE(!OEJDNPCJFKC.JCKLKPMBLED);
		if (!OEJDNPCJFKC.JCKLKPMBLED)
		{
			if (HMLFCFNGJMP == null)
			{
				HMLFCFNGJMP = new OIHBFLBCKLK(APELNILJOHC.GHHMGPGKEBD());
			}
			HMLFCFNGJMP.PKBKGFGNFBL(JFDBEBMJNEE, OEJDNPCJFKC, OCGFPIIHEIM, PNDMIEJPIJO);
		}
		KHIIEJHFING(OEJDNPCJFKC.CLOGBPAPLBC == GLJGNBHOECC.Current);
		NKKEJDKGIKJ(GFDABLKFBKG: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GECOEHONMFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnEmpty");
		AONKEBJOKMA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnEmpty");
		APELNILJOHC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FurnitureItem");
		KOKHBFLAPBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FurnitureItem");
		NFCAEGECMNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelNow");
		POFHMEEPLIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChooseIcon");
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (JPCDKDEOKMG != null && JPCDKDEOKMG.JCKLKPMBLED)
		{
			AONKEBJOKMA.interactable = !GFDABLKFBKG;
			NFCAEGECMNG.KJKHOEOBEPE(GFDABLKFBKG);
		}
		else if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.NKKEJDKGIKJ(GFDABLKFBKG);
		}
	}

	public void LDKMJFKNNHG(bool OAONPMIMEJA)
	{
		if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.LDKMJFKNNHG(OAONPMIMEJA);
		}
	}

	public void KHIIEJHFING(bool CNNFNHEDIBM)
	{
		if (JPCDKDEOKMG.JCKLKPMBLED)
		{
			POFHMEEPLIK.KJKHOEOBEPE(CNNFNHEDIBM);
		}
		else if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.KHIIEJHFING(CNNFNHEDIBM);
		}
	}

	private unsafe void PNDMIEJPIJO(OIHBFLBCKLK OIAPNLFMIFI)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: starg 28 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe HHPFIOBEHAL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AONKEBJOKMA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: stloc 3 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: starg 28 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ > 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
	}

	public void NDNPAJJPODP(GLJGNBHOECC DCNCKLOKFJM)
	{
		if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.AKNJKOFMJOE = DCNCKLOKFJM;
		}
	}

	[CompilerGenerated]
	private unsafe void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: starg 28 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/% /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void ILJIHGAPCHC(bool OOCIJJKLLCI)
	{
		if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.ILJIHGAPCHC(OOCIJJKLLCI);
		}
	}

	public void DAEMAIHIPAL(uint JDMLKBAJJBM, int JFDBEBMJNEE, Action<HHPFIOBEHAL, bool> JJKNCOLEFOO)
	{
		NILLKHFFKNO = JDMLKBAJJBM;
		COACHGFPJNP = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		if (HMLFCFNGJMP == null)
		{
			HMLFCFNGJMP = new OIHBFLBCKLK(APELNILJOHC.GHHMGPGKEBD());
		}
		HMLFCFNGJMP.DAEMAIHIPAL(JFDBEBMJNEE, JDMLKBAJJBM, PNDMIEJPIJO);
		NKKEJDKGIKJ(GFDABLKFBKG: false);
	}

	public void MHEEICBDOEE()
	{
		if (HMLFCFNGJMP != null)
		{
			HMLFCFNGJMP.MHEEICBDOEE();
			HMLFCFNGJMP = null;
		}
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
