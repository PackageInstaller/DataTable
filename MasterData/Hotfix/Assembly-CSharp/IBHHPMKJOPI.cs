using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBHHPMKJOPI
{
	[CompilerGenerated]
	private sealed class FIAIJELIGLJ
	{
		public EHLIFMEMBKL.AHOOONNNION info;

		public Action<ulong> onClickCancel;

		public FIAIJELIGLJ()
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
			if (info.LIIAEDJDEMG.LIIAEDJDEMG != null && info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				onClickCancel?.Invoke(info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG);
			}
		}
	}

	private ALBNDPJILAF AFIJLFEJIAP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HLBCLDBCECP;

	private Text DCLHIBHKHKB;

	private ScrollListChild KOAOKFEEHHA;

	private Text ALECGJNLLNK;

	private Text EHJJHDDOCPM;

	private Image GCLAMIDCKEG;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(EHLIFMEMBKL.AHOOONNNION CBJNHMPKKCN, Action<ulong> MLOMNAPBLFO)
	{
		FIAIJELIGLJ CS_0024_003C_003E8__locals15 = new FIAIJELIGLJ();
		CS_0024_003C_003E8__locals15.info = CBJNHMPKKCN;
		CS_0024_003C_003E8__locals15.onClickCancel = MLOMNAPBLFO;
		if (CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG == null || CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN == null || CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA == 0)
		{
			return;
		}
		uint num = CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		foreach (Transform item in KOAOKFEEHHA.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(KOAOKFEEHHA.GHHMGPGKEBD());
		cBCGPNPIKAL.PKBKGFGNFBL(CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN);
		cBCGPNPIKAL.FCHMONJOOKD(FMDHHEJLPML: false);
		cBCGPNPIKAL.EMJDMIBLKHF(FMDHHEJLPML: false);
		ALECGJNLLNK.text = "×" + CS_0024_003C_003E8__locals15.info.CCFNJIAIHMB;
		DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		uint num2 = AFIJLFEJIAP.COBDJMDLOJK(CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN) * (uint)CS_0024_003C_003E8__locals15.info.CCFNJIAIHMB;
		EHJJHDDOCPM.text = num2.ToString();
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(MHJIIPMGNOD.EFLHGEEMCOH()));
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG != null && CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN != null && CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.LPPNHNIELOA != 0)
			{
				CS_0024_003C_003E8__locals15.onClickCancel?.Invoke(CS_0024_003C_003E8__locals15.info.LIIAEDJDEMG.LIIAEDJDEMG.BBIPLPPPFFN.MEGFONCMLPG);
			}
		};
	}

	public IBHHPMKJOPI(Transform IIHMKDNGOAA, ALBNDPJILAF AFIJLFEJIAP)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		this.AFIJLFEJIAP = AFIJLFEJIAP;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cancel");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}
}
