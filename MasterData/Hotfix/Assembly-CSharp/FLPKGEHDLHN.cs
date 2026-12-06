using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLPKGEHDLHN
{
	[CompilerGenerated]
	private sealed class IPFPCLINBON
	{
		public NJEDNGHNLKB item;

		public Action onCancel;

		internal void IONALCKIEOG(GameObject o)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43016u, item.MEGFONCMLPG);
			onCancel?.Invoke();
		}

		public IPFPCLINBON()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private GFButton HLBCLDBCECP;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cancel");
	}

	public void MHEEICBDOEE()
	{
	}

	public FLPKGEHDLHN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(APMCKIFEEMM.GIJNEECDFKB CBJNHMPKKCN, Action GIGPFOJDCLM = null)
	{
		IPFPCLINBON CS_0024_003C_003E8__locals8 = new IPFPCLINBON();
		CS_0024_003C_003E8__locals8.onCancel = GIGPFOJDCLM;
		if (CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG == null || CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN == null || CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		CS_0024_003C_003E8__locals8.item = CBJNHMPKKCN.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals8.item.LPPNHNIELOA);
		if (dataById == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		BALPIFAECBK.text = "× " + CBJNHMPKKCN.CCFNJIAIHMB;
		foreach (Transform item in JFAHKNOBLNL.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(JFAHKNOBLNL.GHHMGPGKEBD());
		cBCGPNPIKAL.PKBKGFGNFBL(CS_0024_003C_003E8__locals8.item.LPPNHNIELOA, (uint)CBJNHMPKKCN.CCFNJIAIHMB, CLAJAFLEIKJ: false, EOONOMEMGFM: true, DCPGPOMFNNA: false);
		cBCGPNPIKAL.LPELOGAODCC(CS_0024_003C_003E8__locals8.item);
		cBCGPNPIKAL.FLKENGBFFPI(CS_0024_003C_003E8__locals8.item);
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43016u, CS_0024_003C_003E8__locals8.item.MEGFONCMLPG);
			CS_0024_003C_003E8__locals8.onCancel?.Invoke();
		};
	}
}
