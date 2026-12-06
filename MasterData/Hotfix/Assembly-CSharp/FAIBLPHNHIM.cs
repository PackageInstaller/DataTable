using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAIBLPHNHIM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CICEIHNEBKK GMNHEJOBOBO;

	private LDLDDKKCPLH KNJIBGLMBJP;

	private uint KMAEHLLIODO;

	private bool IEKENHGJGHD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJPPPPAPBOE;

	private Text BFAAHKCGJCI;

	private Text CJMAFIINKLE;

	private Text NNNOPJFMFIE;

	private Text JNDOOEDBFEL;

	private Text FBPDDEDAHIC;

	private Text PPHDBLLACPN;

	private Text PMJNMNCODMF;

	private Text PKFKHBDEMNG;

	private Text MJMIPKLNPOA;

	private GFButton DBHBFJCBPNJ;

	private GFButton EKLHLCICAGO;

	private Text CEGGMBCFEMI;

	private RectTransform NGDHONJOAAM;

	private Image GBPKIOJKBPO;

	private Image JHMBABDGCFP;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KMAEHLLIODO = (uint)MMCIMBBDCPD.CEGOMBCLFEM;
		KNJIBGLMBJP = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(KMAEHLLIODO);
		GMNHEJOBOBO = Singleton<ELCLECKEIGP>.Instance.PMCFBPINLCN(KMAEHLLIODO);
		if (GMNHEJOBOBO == null)
		{
			return;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(GMNHEJOBOBO.BDFOCHGIHLA);
		PMJNMNCODMF.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.FCHEDIPLFHF);
		PKFKHBDEMNG.text = JPKBLHJDOAI.MEKONCAOKFG(GMNHEJOBOBO.PDPCNIKKCKL);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.KMHEEKBOPPO(KNJIBGLMBJP.MLJBDOFEPOG.OFCGONAHHGK);
		int num = 0;
		foreach (uint item in GMNHEJOBOBO.ANIKJFPGFHO)
		{
			num += (int)LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item).GOLBJICPKEE;
		}
		foreach (uint item2 in GMNHEJOBOBO.NLALHJPFMHC)
		{
			num += (int)LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item2).GOLBJICPKEE;
		}
		if (GMNHEJOBOBO.DBBILEEFMPI != 0)
		{
			foreach (uint item3 in LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(GMNHEJOBOBO.DBBILEEFMPI).BJHIGAPDGBP)
			{
				MFLBMHINIFA dataById2 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item3);
				num += (int)LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.EMFLAKIJLKP).GOLBJICPKEE;
			}
		}
		MJMIPKLNPOA.text = $"+{num}";
		NGDHONJOAAM.KJKHOEOBEPE(IEKENHGJGHD);
		MHCKECCEIAH.DCCGIKDBLPO(DBHBFJCBPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IEKENHGJGHD = !IEKENHGJGHD;
			NGDHONJOAAM.KJKHOEOBEPE(IEKENHGJGHD);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<MessageSystemEx>.Instance.SendMessage(1805u, null);
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public FAIBLPHNHIM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(GMNHEJOBOBO.BDFOCHGIHLA);
		bool flag = Singleton<ELCLECKEIGP>.Instance.AHDPAHGJGJH || Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF;
		bool flag2 = dataById.FDKMFJFIDEI == 109;
		DBHBFJCBPNJ.KJKHOEOBEPE(!(flag | flag2));
	}

	protected override void FALCDMCOLAO()
	{
		if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(GMNHEJOBOBO.FDDMBOMMIPI))
		{
			if (IEKENHGJGHD)
			{
				Singleton<ELCLECKEIGP>.Instance.CAKLBHBJDKG(GMNHEJOBOBO.FDDMBOMMIPI, GMNHEJOBOBO.EJAINCBCOHJ, () =>
				{
				});
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.UpdateRoomFurnitureOutfit, GMNHEJOBOBO.FDDMBOMMIPI, false);
			}
		}
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<MessageSystemEx>.Instance.SendMessage(1805u, null);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FJPPPPAPBOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum1");
		BFAAHKCGJCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum2");
		CJMAFIINKLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum3");
		NNNOPJFMFIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum4");
		JNDOOEDBFEL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum5");
		FBPDDEDAHIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum6");
		PPHDBLLACPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextNum7");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		CEGGMBCFEMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DutyName1");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		JHMBABDGCFP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconScore");
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject PJIBLJBPEAO)
	{
		IEKENHGJGHD = !IEKENHGJGHD;
		NGDHONJOAAM.KJKHOEOBEPE(IEKENHGJGHD);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
