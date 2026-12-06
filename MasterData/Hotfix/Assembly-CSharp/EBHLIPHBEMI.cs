using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EBHLIPHBEMI
{
	[CompilerGenerated]
	private sealed class IJKPGDFEFPH
	{
		public uint basicShowId;

		public IJKPGDFEFPH()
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

		internal void ILBFNLBCJAD(GameObject go)
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.BASIC,
				GJPOHJPLLJM = basicShowId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Image HBIICEPNCLH;

	private RectTransform NGJJFAAJFAD;

	private RectTransform ODDAPEMABAE;

	private Image INKMBEIBJHN;

	private GFButton NIEFHGPDOCN;

	private Image GCLAMIDCKEG;

	public void HNPHHMPJNLA(uint CPCCGBALIBC)
	{
		IJKPGDFEFPH CS_0024_003C_003E8__locals3 = new IJKPGDFEFPH();
		CS_0024_003C_003E8__locals3.basicShowId = CPCCGBALIBC;
		GFCBPIEBHMJ dataById = LKPKEOCIFAI.CIOGNEAICBB.GetDataById(CS_0024_003C_003E8__locals3.basicShowId);
		HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(dataById.OEFMDGGFIAA);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.NALBOGJHKLA);
		string text = Singleton<MHJIIPMGNOD>.Instance.JIFIKPFAHFG((KPNIDJECOML)dataById.MICAMJLDEFP[0]);
		PGNJGOFEKHH.text = text.ToString();
		CACFOENHGOB.text = "/" + text.ToString();
		HBIICEPNCLH.fillAmount = 1f;
		IDJMPNOMEDE dataById3 = LKPKEOCIFAI.AMBEFNHMANE.GetDataById(dataById.MICAMJLDEFP[0]);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.GPGMEIDMOBK(dataById3.HJANMMINPGN);
		MHCKECCEIAH.DCCGIKDBLPO(NIEFHGPDOCN).onClick = (GameObject go) =>
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.BASIC,
				GJPOHJPLLJM = CS_0024_003C_003E8__locals3.basicShowId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		};
	}

	public EBHLIPHBEMI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		INKMBEIBJHN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BarBg");
		NIEFHGPDOCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Attribute");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
