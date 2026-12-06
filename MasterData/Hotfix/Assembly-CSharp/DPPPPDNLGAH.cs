using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DPPPPDNLGAH
{
	[CompilerGenerated]
	private sealed class FDMIOLAJCOL
	{
		public Action<MJHJCPICCOD, uint> callback;

		public DPPPPDNLGAH _003C_003E4__this;

		public FDMIOLAJCOL()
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

		internal void IONALCKIEOG(MJHJCPICCOD obj)
		{
			callback?.Invoke(obj, _003C_003E4__this.AANMPNGHHHJ);
		}
	}

	private MJHJCPICCOD NKLFAPCKEAL;

	private uint AANMPNGHHHJ;

	private uint OJOMLALPNHM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild AMJJCEFAFOJ;

	private RectTransform CCFOGDGOHBO;

	private RectTransform GNKBEFFADIE;

	private Text IPHOOGNNKBI;

	private Text KCAABJFCMHF;

	public void PKBKGFGNFBL(uint LMOJOLOLOCJ, uint BNGBDKFKIFH, Action<MJHJCPICCOD, uint> JJKNCOLEFOO)
	{
		FDMIOLAJCOL CS_0024_003C_003E8__locals4 = new FDMIOLAJCOL();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		AANMPNGHHHJ = LMOJOLOLOCJ;
		OJOMLALPNHM = BNGBDKFKIFH;
		GCHLLOOIEBA dataById = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(LMOJOLOLOCJ);
		NKLFAPCKEAL = new MJHJCPICCOD(AMJJCEFAFOJ.GHHMGPGKEBD());
		uint iHCHOJFOAAJ = 0u;
		uint iNBEPFFJIJG = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById.MJBEIBBKNIN)
		{
			iHCHOJFOAAJ = item.Key;
			iNBEPFFJIJG = item.Value;
		}
		NKLFAPCKEAL.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
		NKLFAPCKEAL.FCCAHDPPBFK(KGLHBNLBMMA: false);
		LANGPACDPED();
		NKLFAPCKEAL.PPCLPDHBEPJ((MJHJCPICCOD obj) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(obj, CS_0024_003C_003E8__locals4._003C_003E4__this.AANMPNGHHHJ);
		});
		IPHOOGNNKBI.text = string.Concat(dataById.CCFNJIAIHMB);
		KCAABJFCMHF.text = string.Concat(dataById.CCFNJIAIHMB);
	}

	public DPPPPDNLGAH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AMJJCEFAFOJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Item");
		CCFOGDGOHBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFinsh");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		IPHOOGNNKBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_UnFinish");
		KCAABJFCMHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Finish");
	}

	public void MHEEICBDOEE()
	{
	}

	public void LANGPACDPED()
	{
		List<uint> list = Singleton<DFPIPJGBAHF>.Instance.OMEAOJBJGMB(OJOMLALPNHM);
		GCHLLOOIEBA dataById = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(AANMPNGHHHJ);
		uint num = Singleton<DFPIPJGBAHF>.Instance.FBEBLMLHFLK(OJOMLALPNHM).DHJGDEJOFCP;
		NKLFAPCKEAL.LIECKMJFODD(JMIBAFKJDJF: false);
		if (list.IndexOf(AANMPNGHHHJ) > -1)
		{
			NKLFAPCKEAL.FJMNGEOGJKF(NJIEDNKDMOC: true);
		}
		else
		{
			NKLFAPCKEAL.LIECKMJFODD(num >= dataById.CCFNJIAIHMB);
		}
		GNKBEFFADIE.gameObject.JMHGAPHAOEO(num >= dataById.CCFNJIAIHMB);
		CCFOGDGOHBO.gameObject.JMHGAPHAOEO(num < dataById.CCFNJIAIHMB);
	}
}
