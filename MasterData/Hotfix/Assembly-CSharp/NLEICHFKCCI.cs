using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NLEICHFKCCI
{
	[CompilerGenerated]
	private sealed class ILMBMEFMCPF
	{
		public int t;

		public ILMBMEFMCPF()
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

		internal void CJAOLKLPHCE(GameObject go)
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.GUARD,
				GJPOHJPLLJM = ((t != 1) ? 203u : 202u)
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text DLOHGCHCJOH;

	private Image HBIICEPNCLH;

	private Image HJBMDJCFMCO;

	private Image LBKJENLMJIM;

	private Image GCLAMIDCKEG;

	private RectTransform AIFJCMANGMG;

	private RectTransform ONAHKCACMHK;

	private RectTransform OBOEPKHJEBJ;

	private GFButton FFMKONOGMHJ;

	public void MHEEICBDOEE()
	{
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
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DLOHGCHCJOH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Condition");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		HJBMDJCFMCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxBar");
		LBKJENLMJIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxBar");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		AIFJCMANGMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConditionBar");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void GJCMLHLAIBP(int GIANBBJADPH)
	{
		ILMBMEFMCPF CS_0024_003C_003E8__locals6 = new ILMBMEFMCPF();
		CS_0024_003C_003E8__locals6.t = GIANBBJADPH;
		HNIMGGOKOGD dataById = LKPKEOCIFAI.DPENCAIPCFP.GetDataById(CS_0024_003C_003E8__locals6.t);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.OOIALDOLBOF(dataById.CEPCCAJHOAK);
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.CDLJNFDMLKC[CS_0024_003C_003E8__locals6.t - 1];
		ONAHKCACMHK.KJKHOEOBEPE(nJEDNGHNLKB.MEGFONCMLPG != 0);
		OBOEPKHJEBJ.KJKHOEOBEPE(nJEDNGHNLKB.MEGFONCMLPG == 0);
		if (nJEDNGHNLKB.MEGFONCMLPG != 0L)
		{
			KNAOGKHFFAI dataById2 = LKPKEOCIFAI.OHNOJKDECAP.GetDataById(nJEDNGHNLKB.LPPNHNIELOA);
			MMADDGJMDOH dataById3 = LKPKEOCIFAI.CDHEJEEJLFM.GetDataById(dataById2.ABPPMKJLBDD);
			string text = string.Empty;
			if (dataById3.IBCKNHDOMOB.ContainsKey(3013))
			{
				int iMBDBDFDNLH = ((CS_0024_003C_003E8__locals6.t == 1) ? Singleton<MHJIIPMGNOD>.Instance.JINCIAMEFLL() : Singleton<MHJIIPMGNOD>.Instance.KKBLCNCAMHF());
				text = MHJIIPMGNOD.CBLFCCPEIII(KPNIDJECOML.BodyArmorLevel, iMBDBDFDNLH);
			}
			GAPBBEOBNKF.text = text.ToString();
			int num = nJEDNGHNLKB.JDCCMEEPBMJ();
			int num2 = nJEDNGHNLKB.JIJPHBCMPGO();
			CMEANPILAEG cMEANPILAEG = nJEDNGHNLKB.BBNIHFNPDFO();
			DLOHGCHCJOH.text = $"({(int)Math.Floor((double)num * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)}/{(int)Math.Floor((double)num2 * LKPKEOCIFAI.PBKDJDIEMAG.HOBGJMDHBEG)})";
			HBIICEPNCLH.fillAmount = (float)num / (float)cMEANPILAEG.GFEEDLACBNG;
			LBKJENLMJIM.fillAmount = (float)num2 / (float)cMEANPILAEG.GFEEDLACBNG;
			HJBMDJCFMCO.fillAmount = 1f;
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC((CS_0024_003C_003E8__locals6.t != 1) ? 2015010 : 2015009);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject go) =>
		{
			CMJGOCOACGH lCHDHKPOFMB = new CMJGOCOACGH
			{
				CHNCGNJPPOH = JJAAHPHAONG.GUARD,
				GJPOHJPLLJM = ((CS_0024_003C_003E8__locals6.t != 1) ? 203u : 202u)
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, lCHDHKPOFMB);
		};
	}

	public NLEICHFKCCI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
