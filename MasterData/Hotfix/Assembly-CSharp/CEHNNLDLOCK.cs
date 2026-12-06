using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CEHNNLDLOCK
{
	[CompilerGenerated]
	private sealed class ICCLBEJOJCO
	{
		public CEHNNLDLOCK _003C_003E4__this;

		public FFBBIJDNCNP data;

		public ICCLBEJOJCO()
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

	[CompilerGenerated]
	private sealed class OPGOBKMFNEM
	{
		public KeyValuePair<uint, uint> rewardData;

		public ICCLBEJOJCO CS_0024_003C_003E8__locals1;

		internal void IONALCKIEOG()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.MPHGJKNFOCH(rewardData.Key, CS_0024_003C_003E8__locals1.data.JBCIIOFOBAC);
		}

		public OPGOBKMFNEM()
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

	public int JFDBEBMJNEE;

	public FFBBIJDNCNP DMLAAAJAFLL;

	public Action<CEHNNLDLOCK> FAPMMFAGJFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text PKFKHBDEMNG;

	private ScrollListChild KOAOKFEEHHA;

	private TextImgColorList ONGOLIGECDH;

	private Button CNGKLLAMINE;

	private RectTransform HHBNOGNJGJE;

	private ScrollListChild MEAFLJHGILF;

	private Text BALPIFAECBK;

	private ScrollListChild MGNGNHKPHDN;

	private RectTransform NDKDJMEBOGA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		ONGOLIGECDH = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_QualityBg");
		CNGKLLAMINE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDetails");
		HHBNOGNJGJE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDetails");
		MEAFLJHGILF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkillItem");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		MGNGNHKPHDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEnemy");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, FFBBIJDNCNP DMLAAAJAFLL, Action<CEHNNLDLOCK> FAPMMFAGJFE)
	{
		ICCLBEJOJCO iCCLBEJOJCO = new ICCLBEJOJCO();
		iCCLBEJOJCO._003C_003E4__this = this;
		iCCLBEJOJCO.data = DMLAAAJAFLL;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.DMLAAAJAFLL = iCCLBEJOJCO.data;
		this.FAPMMFAGJFE = FAPMMFAGJFE;
		DCLHIBHKHKB.text = iCCLBEJOJCO.data.AIDMMIOOJHD.EFBNCCHMFCE;
		PKFKHBDEMNG.text = iCCLBEJOJCO.data.KAJOOPAHFKE.EFBNCCHMFCE;
		bool flag = Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(iCCLBEJOJCO.data.JBCIIOFOBAC);
		bool flag2 = Singleton<FOPPEEBGHKL>.Instance.KFGMBMKHECJ(iCCLBEJOJCO.data.IHCHOJFOAAJ);
		HHBNOGNJGJE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag && iCCLBEJOJCO.data.CPKKPCAILHB)
		{
			HHBNOGNJGJE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (!flag2)
		{
			BALPIFAECBK.text = iCCLBEJOJCO.data.GIJJAKIBKHF.EFBNCCHMFCE;
		}
		else
		{
			BALPIFAECBK.text = iCCLBEJOJCO.data.PNPJOMIPCBD.EFBNCCHMFCE;
		}
		ALECGJNLLNK.text = $"{JFDBEBMJNEE:d2}";
		ONGOLIGECDH.JPMGGLICMPB((int)(iCCLBEJOJCO.data.HPLPFCECJKG - 1));
		NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!flag)
		{
			bool flag3 = Singleton<FOPPEEBGHKL>.Instance.DEPCJMAMHPN(iCCLBEJOJCO.data.IHCHOJFOAAJ);
			if (flag2 & flag3)
			{
				NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		KOAOKFEEHHA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MEAFLJHGILF.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (iCCLBEJOJCO.data.JFBIPEDMBIJ == 1 && iCCLBEJOJCO.data.KONGOGKNNGB.Count > 0)
		{
			KOAOKFEEHHA.KJKHOEOBEPE(JLDANEKNAAH: true);
			KOAOKFEEHHA.PNIJEOPHBEE();
			CBCGPNPIKAL cBCGPNPIKAL = new CBCGPNPIKAL(KOAOKFEEHHA.DADLGCOOECC());
			KeyValuePair<uint, uint> keyValuePair = iCCLBEJOJCO.data.KONGOGKNNGB.FirstOrDefault();
			cBCGPNPIKAL.PKBKGFGNFBL(keyValuePair.Key, keyValuePair.Value, CLAJAFLEIKJ: true, EOONOMEMGFM: true, DCPGPOMFNNA: false);
			cBCGPNPIKAL.FJMNGEOGJKF(flag);
		}
		if (iCCLBEJOJCO.data.JFBIPEDMBIJ == 2 && iCCLBEJOJCO.data.KONGOGKNNGB.Count > 0)
		{
			OPGOBKMFNEM CS_0024_003C_003E8__locals7 = new OPGOBKMFNEM();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = iCCLBEJOJCO;
			MEAFLJHGILF.KJKHOEOBEPE(JLDANEKNAAH: true);
			MEAFLJHGILF.PNIJEOPHBEE();
			CS_0024_003C_003E8__locals7.rewardData = CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.data.KONGOGKNNGB.FirstOrDefault();
			KPMLGEEGNFP kPMLGEEGNFP = new KPMLGEEGNFP(MEAFLJHGILF.DADLGCOOECC());
			kPMLGEEGNFP.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.rewardData.Key, INKLLJLDMCA: false, GNBHCCKEFNG: true, () =>
			{
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.MPHGJKNFOCH(CS_0024_003C_003E8__locals7.rewardData.Key, CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.data.JBCIIOFOBAC);
			});
			kPMLGEEGNFP.AGHHMENBCAK(IDJOLHPECMD: true);
			kPMLGEEGNFP.FJMNGEOGJKF(flag);
		}
		MGNGNHKPHDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (iCCLBEJOJCO.data.CGEJJBBMAJA != 0)
		{
			MGNGNHKPHDN.KJKHOEOBEPE(JLDANEKNAAH: true);
			MGNGNHKPHDN.PNIJEOPHBEE();
			new ADCDBKLBIFC(MGNGNHKPHDN.DADLGCOOECC()).PKBKGFGNFBL(iCCLBEJOJCO.data.CGEJJBBMAJA);
		}
	}

	private void MPHGJKNFOCH(uint CMIJCFHPPEM, uint JIIPEPEMJPO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkillInfoDialog, new EGDPJDFOHPK.EGBFNDNDGIM
		{
			CMIJCFHPPEM = CMIJCFHPPEM,
			CBDFJNMCEDP = true,
			JIIPEPEMJPO = JIIPEPEMJPO
		});
	}

	public CEHNNLDLOCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CNGKLLAMINE.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			FAPMMFAGJFE?.Invoke(this);
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void OGAPKIAGEHM(GameObject BPHHALPPCME)
	{
		FAPMMFAGJFE?.Invoke(this);
	}

	public void MHEEICBDOEE()
	{
	}
}
