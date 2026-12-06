using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHMGKGJGDCN
{
	[CompilerGenerated]
	private sealed class NKLJBIDMGEP
	{
		public uint suiviveShowId;

		internal void ILBFNLBCJAD(GameObject go)
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.SURVIVE,
				GJPOHJPLLJM = suiviveShowId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		}

		public NKLJBIDMGEP()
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

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private Image HBIICEPNCLH;

	private RectTransform NGJJFAAJFAD;

	private Image INKMBEIBJHN;

	private GFButton FFMKONOGMHJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		INKMBEIBJHN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BarBg");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void HNPHHMPJNLA(uint GEOMDBDKLPJ)
	{
		NKLJBIDMGEP CS_0024_003C_003E8__locals3 = new NKLJBIDMGEP();
		CS_0024_003C_003E8__locals3.suiviveShowId = GEOMDBDKLPJ;
		GFCBPIEBHMJ dataById = LKPKEOCIFAI.CIOGNEAICBB.GetDataById(CS_0024_003C_003E8__locals3.suiviveShowId);
		string text = Singleton<MHJIIPMGNOD>.Instance.JIFIKPFAHFG((KPNIDJECOML)dataById.MICAMJLDEFP[0]);
		ALECGJNLLNK.text = text;
		GAPBBEOBNKF.text = $"/{text}";
		HBIICEPNCLH.fillAmount = 1f;
		HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(dataById.OEFMDGGFIAA);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.NALBOGJHKLA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.SURVIVE,
				GJPOHJPLLJM = CS_0024_003C_003E8__locals3.suiviveShowId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		};
	}

	public HHMGKGJGDCN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
