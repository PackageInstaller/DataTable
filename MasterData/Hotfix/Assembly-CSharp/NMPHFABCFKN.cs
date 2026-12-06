using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMPHFABCFKN
{
	[CompilerGenerated]
	private sealed class JANIDMIBLMP
	{
		public Action<int> callback;

		public NMPHFABCFKN _003C_003E4__this;

		internal void OJNOIAKLBJE(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this.COACHGFPJNP);
		}

		public JANIDMIBLMP()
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

	private uint JDELLKJPCJH;

	private int COACHGFPJNP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image CKGMOEGALKN;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private GFButton BHMBNPHKLKN;

	private RectTransform GMJGMENDLDL;

	private RectTransform NDKDJMEBOGA;

	public uint FFKOCPJABGH => JDELLKJPCJH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CKGMOEGALKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void BIAOPJMJOEO(Action<int> JJKNCOLEFOO)
	{
		JANIDMIBLMP CS_0024_003C_003E8__locals4 = new JANIDMIBLMP();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this.COACHGFPJNP);
		};
	}

	public void PKBKGFGNFBL(uint BBADBPKMNDA, int JFDBEBMJNEE, bool GFDABLKFBKG)
	{
		JDELLKJPCJH = BBADBPKMNDA;
		COACHGFPJNP = JFDBEBMJNEE;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(JDELLKJPCJH);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		CKGMOEGALKN.sprite = APCFNMEIDEM.BKJLALIDEIK(dataById.HJANMMINPGN);
		NKKEJDKGIKJ(GFDABLKFBKG);
		MAIFJPCNBGP();
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void MAIFJPCNBGP()
	{
		if (Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(JDELLKJPCJH))
		{
			GMJGMENDLDL.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
			NDKDJMEBOGA.gameObject.SetActive(value: false);
			return;
		}
		if (!Singleton<AGGGDPHMFMI>.Instance.PIKMNEDMNAK(JDELLKJPCJH))
		{
			NDKDJMEBOGA.gameObject.SetActive(value: true);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		else
		{
			NDKDJMEBOGA.gameObject.SetActive(value: false);
			HDNOCBKKKCH.gameObject.SetActive(Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(JDELLKJPCJH));
		}
		GMJGMENDLDL.gameObject.SetActive(value: false);
	}

	public NMPHFABCFKN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
