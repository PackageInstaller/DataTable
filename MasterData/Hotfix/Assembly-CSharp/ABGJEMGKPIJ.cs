using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ABGJEMGKPIJ
{
	[CompilerGenerated]
	private sealed class KLOGAHGMIAE
	{
		public OIJFLKHENML itemData;

		public Action<ABGJEMGKPIJ> onClick;

		public ABGJEMGKPIJ _003C_003E4__this;

		internal void IONALCKIEOG()
		{
			NLMJDPDDGON.JLKLAKGIIAK(itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
		}

		internal void AHJGIHDPLNG(GameObject go)
		{
			onClick?.Invoke(_003C_003E4__this);
		}

		public KLOGAHGMIAE()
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

	private MJHJCPICCOD OICOHDOLLEI;

	public uint FMCLNLEHKIH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform EAKMIDEBFMN;

	private RectTransform JNFOMCHKAHP;

	private RectTransform GDILILGFDMO;

	private Text ALECGJNLLNK;

	public ABGJEMGKPIJ(Transform IIHMKDNGOAA)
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
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		JNFOMCHKAHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SelectFrame");
		GDILILGFDMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemContent");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void PKBKGFGNFBL(uint KOKKEMABOMA, Action<ABGJEMGKPIJ> FAPMMFAGJFE)
	{
		KLOGAHGMIAE CS_0024_003C_003E8__locals9 = new KLOGAHGMIAE();
		CS_0024_003C_003E8__locals9.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		OICOHDOLLEI?.MHEEICBDOEE();
		OICOHDOLLEI = new MJHJCPICCOD(GDILILGFDMO, OCGOGGDCOFE: true);
		CS_0024_003C_003E8__locals9.itemData = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (CS_0024_003C_003E8__locals9.itemData == null)
		{
			return;
		}
		OICOHDOLLEI.AGBIEHDPONB(CS_0024_003C_003E8__locals9.itemData, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			NLMJDPDDGON.JLKLAKGIIAK(CS_0024_003C_003E8__locals9.itemData, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL, null, LEOJMAMPPDH: false, FIODDCNPDGO: false, OEAHHPPIFJI: false, DMOHOGKAKJN: true);
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals9.itemData.LOFOELMBDBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(820052, Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(KOKKEMABOMA, 0L));
		FMCLNLEHKIH = KOKKEMABOMA;
		bool jMIBAFKJDJF = Singleton<CHBCOICEBKF>.Instance.MBJLCCMOIJI(FMCLNLEHKIH);
		EAKMIDEBFMN.EJIOKCJNFOL(jMIBAFKJDJF);
		GFButton component = IIOABMACGMK.GetComponent<GFButton>();
		if (component != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(component).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals9.onClick?.Invoke(CS_0024_003C_003E8__locals9._003C_003E4__this);
			};
		}
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void GHFBIPNAGJM(bool FMDHHEJLPML)
	{
		GFButton component = IIOABMACGMK.GetComponent<GFButton>();
		if (component != null)
		{
			component.interactable = FMDHHEJLPML;
		}
	}
}
