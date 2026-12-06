using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCMLLMPANHL
{
	[CompilerGenerated]
	private sealed class ODNNHDOLFNC
	{
		public Action callback;

		internal void BKCCEEPOPLL(GameObject goBtn)
		{
			if (callback != null)
			{
				callback();
			}
		}

		public ODNNHDOLFNC()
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

	private Action JJKNCOLEFOO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton IJBLDDGHOAI;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform OIALDDAMEEM;

	private RectTransform COJDKIHCFBG;

	private RectTransform NGAHDLCHJLE;

	private Text CJNCJHJOPBM;

	private RectTransform NKLPNBDJGJE;

	public void BNIPLCDAOHK(bool MDGMOALONOI)
	{
		IJBLDDGHOAI.interactable = !MDGMOALONOI;
	}

	public OCMLLMPANHL(Transform IIHMKDNGOAA, Action JJKNCOLEFOO)
	{
		ODNNHDOLFNC CS_0024_003C_003E8__locals3 = new ODNNHDOLFNC();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		base._002Ector();
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IJBLDDGHOAI).onClick = (GameObject goBtn) =>
		{
			if (CS_0024_003C_003E8__locals3.callback != null)
			{
				CS_0024_003C_003E8__locals3.callback();
			}
		};
		IJBLDDGHOAI.KNAIEHMMJBM.AddListener(OnSelect);
		IJBLDDGHOAI.JMEGNLBOCJG.AddListener(GMOOCAIAIBL);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, IJBLDDGHOAI, NKLPNBDJGJE);
	}

	public void MHEEICBDOEE()
	{
		IJBLDDGHOAI.KNAIEHMMJBM.RemoveListener(OnSelect);
		IJBLDDGHOAI.JMEGNLBOCJG.RemoveListener(GMOOCAIAIBL);
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OnSelect()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IJBLDDGHOAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComAccessListItemV2");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		OIALDDAMEEM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Open");
		COJDKIHCFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Close");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		CJNCJHJOPBM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AccessName");
		NKLPNBDJGJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSHint");
	}

	private void GMOOCAIAIBL()
	{
	}

	public void OGGCIBGBFGL(string EFAOABPGIJN)
	{
		CJNCJHJOPBM.text = EFAOABPGIJN;
	}
}
