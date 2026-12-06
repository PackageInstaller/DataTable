using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOEOBFOMIFN
{
	[CompilerGenerated]
	private sealed class NDEKHCEKLPD
	{
		public Action callback;

		public NDEKHCEKLPD()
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

		internal void IONALCKIEOG(GameObject o)
		{
			callback?.Invoke();
		}
	}

	private uint OAHOJBKOGII;

	private uint KKOMPLKMGML;

	private List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private RectTransform GMJGMENDLDL;

	private RectTransform BPANIINPJPH;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
	}

	public void PKBKGFGNFBL(uint JIIPEPEMJPO, uint JJDBINEHHEK, uint CDONCPHKPCM, List<(uint, int)> MJBEIBBKNIN, Action JJKNCOLEFOO)
	{
		NDEKHCEKLPD CS_0024_003C_003E8__locals2 = new NDEKHCEKLPD();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		OAHOJBKOGII = JIIPEPEMJPO;
		KKOMPLKMGML = JJDBINEHHEK;
		EGGFMCMCMOK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399254), CDONCPHKPCM);
		int num = 0;
		if (MJBEIBBKNIN != null)
		{
			foreach (var item in MJBEIBBKNIN)
			{
				if (num >= CANOAFMBLPC.Count)
				{
					CANOAFMBLPC.Add(new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD()));
				}
				CANOAFMBLPC.get_Item(num).OEFDOBHINHI(item.Item1, item.Item2, 0L);
				CANOAFMBLPC.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: true);
				num++;
			}
		}
		for (int i = num; i < CANOAFMBLPC.Count; i++)
		{
			CANOAFMBLPC.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		PNJFNFMIEAA pNJFNFMIEAA = FJIFFLAONCF();
		BPANIINPJPH.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		NMLEDDFACCG.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		GMJGMENDLDL.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public KOEOBFOMIFN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public PNJFNFMIEAA FJIFFLAONCF()
	{
		if (Singleton<DJPFBGFCPHG>.Instance.CGJIMELAKFI(OAHOJBKOGII, KKOMPLKMGML))
		{
			return PNJFNFMIEAA.Received;
		}
		if (!Singleton<DJPFBGFCPHG>.Instance.FMBMMHNBCKC(OAHOJBKOGII, KKOMPLKMGML))
		{
			return PNJFNFMIEAA.NotComplete;
		}
		if (!Singleton<DJPFBGFCPHG>.Instance.EBLDMJEJDJE(OAHOJBKOGII))
		{
			return PNJFNFMIEAA.NotComplete;
		}
		return PNJFNFMIEAA.CanReceive;
	}
}
