using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNCEALCBMHN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BMIMLJOBMMN
	{
		public uint IAILEOGEMGE;

		public Action JJKNCOLEFOO;

		public BMIMLJOBMMN(uint PPDENFGPIIO, Action LCFOKDFLPPJ = null)
		{
			IAILEOGEMGE = PPDENFGPIIO;
			JJKNCOLEFOO = LCFOKDFLPPJ;
		}
	}

	private uint IAILEOGEMGE;

	private Action JJKNCOLEFOO;

	private OOEDOMCFFAM OKOHJMONMDH;

	private PCODPEIDJAH KHPNDKKKENF;

	private LDLDDKKCPLH KNJIBGLMBJP;

	private bool EOKMDKANJAN;

	private AFLDDPJFLJD PNKOEMINFGL;

	private bool DECOGPNLEFL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FJPPPPAPBOE;

	private Text BFAAHKCGJCI;

	private Text CJMAFIINKLE;

	private Text NNNOPJFMFIE;

	private Text JNDOOEDBFEL;

	private Text FBPDDEDAHIC;

	private Text PPHDBLLACPN;

	private Text CCCKGMCOKIN;

	private Text PMJNMNCODMF;

	private Text PKFKHBDEMNG;

	private Text CEGGMBCFEMI;

	private Text GMFPGFHIFMI;

	private Text CLFIAJMHMEP;

	private Text JLANDIPLNBF;

	private GFButton OGIFLEFHDFE;

	private GFButton DHNJEGIINNL;

	private GFButton NGIHKDGDDGL;

	private GFButton DBHBFJCBPNJ;

	private GFButton EKLHLCICAGO;

	private RectTransform NGDHONJOAAM;

	private RectTransform GDBADMBODGN;

	private RectTransform AMHIJDNANLG;

	private Image JLAOPHIJGLJ;

	private Image GIEFANAIKFP;

	private Image MKKHHKNHHIB;

	private RectTransform FBIAFFCBKAP;

	private RectTransform KKGOCEJHLBA;

	private Image JDCIFDHJGFI;

	private Image GEJDEBKKECA;

	private Image HEBIHPHPOCL;

	private RectTransform EFBGLJOAAEH;

	private GFButton AIPBNCDFPMP;

	private Image LLEONINPLOD;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PENPJMOFLIJ(GameObject PJIBLJBPEAO)
	{
		if (OKOHJMONMDH != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(OKOHJMONMDH));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JJKNCOLEFOO?.Invoke();
		Singleton<AccountNetCmdHandler>.Instance.LGKODDCCNKH(AccountNetCmdHandler.GAOFFMFLDNB.NewBee);
		Singleton<AccountNetCmdHandler>.Instance.LGKODDCCNKH(AccountNetCmdHandler.GAOFFMFLDNB.BuySkin);
	}

	private void DLKMCMBCMPA(GameObject PJIBLJBPEAO)
	{
		if (OKOHJMONMDH != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(OKOHJMONMDH, GNHHLMOFCEC.LIDIICAHPEO.RepalceableModel));
		}
	}

	private void BPPKENDANFL(GameObject PJIBLJBPEAO)
	{
		EOKMDKANJAN = !EOKMDKANJAN;
		NGDHONJOAAM.KJKHOEOBEPE(EOKMDKANJAN);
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

	private void HDNOMOACAKP(GameObject PJIBLJBPEAO)
	{
		if (KNJIBGLMBJP != null)
		{
			IJEJOMCEIAJ.NNHGDPLJMAL(KNJIBGLMBJP);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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
		CCCKGMCOKIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDeco");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		CEGGMBCFEMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DutyName1");
		GMFPGFHIFMI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DutyName2");
		CLFIAJMHMEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinNum");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		DHNJEGIINNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DutyType1");
		NGIHKDGDDGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DutyType2");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		NGDHONJOAAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSelet");
		GDBADMBODGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_All");
		AMHIJDNANLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Several");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		GIEFANAIKFP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyBg1");
		MKKHHKNHHIB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DutyBg2");
		FBIAFFCBKAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DutyType1");
		KKGOCEJHLBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DutyType2");
		JDCIFDHJGFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Smoke");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		HEBIHPHPOCL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorLine");
		EFBGLJOAAEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Part");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Part");
		LLEONINPLOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgSkinLogo");
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<MessageSystemEx>.Instance.SendMessage(1805u, null);
		if (!EOKMDKANJAN)
		{
			return;
		}
		uint num = 0u;
		if (Singleton<JPNCPBHPNLA>.Instance.BPIBNCCDKOJ(KHPNDKKKENF.IHCHOJFOAAJ))
		{
			num = Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(KHPNDKKKENF.IHCHOJFOAAJ);
		}
		Singleton<CPEBOKAGMIK>.Instance.PGGGNINONCD(KHPNDKKKENF.IHCHOJFOAAJ, OKOHJMONMDH.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
				Singleton<MessageSystemEx>.Instance.SendMessage(41607u, this);
			}
		});
		if (num != 0)
		{
			Singleton<CPEBOKAGMIK>.Instance.PGGGNINONCD(num, OKOHJMONMDH.IHCHOJFOAAJ, (int ret) =>
			{
			});
		}
		if (OKOHJMONMDH.FLDHOOJKOOH == 2)
		{
			if (Singleton<CBKFICBBIIB>.Instance.JIGEKCDAPMG(KHPNDKKKENF.IHCHOJFOAAJ))
			{
				return;
			}
			if (Singleton<KOOODOBOGBA>.Instance.DKCPHICJHPE() is GEKNBHNLPFP)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(MHLBHAGNBMO.ImmediateChangeClothes, null, null);
			}
			else
			{
				Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD(KHPNDKKKENF.IHCHOJFOAAJ, OKOHJMONMDH.IHCHOJFOAAJ, (int ret) =>
				{
					if (ret == -1000001)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
					}
				});
				if (num != 0)
				{
					Singleton<CBKFICBBIIB>.Instance.PGGGNINONCD(num, OKOHJMONMDH.IHCHOJFOAAJ, (int ret) =>
					{
					});
				}
			}
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Lobby) || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyGunEdit))
		{
			return;
		}
		Singleton<ELCLECKEIGP>.Instance.ILPCLNHKGPD(KHPNDKKKENF.IHCHOJFOAAJ, OKOHJMONMDH.IHCHOJFOAAJ, 0u, checked((int ret) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC1*/;
		}), HNDLIBMKPFL: true);
	}

	public CNCEALCBMHN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.CEGOMBCLFEM is BMIMLJOBMMN bMIMLJOBMMN)
		{
			IAILEOGEMGE = bMIMLJOBMMN.IAILEOGEMGE;
			JJKNCOLEFOO = bMIMLJOBMMN.JJKNCOLEFOO;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IAILEOGEMGE, ignoreEmpty: true);
		NLCEOGLCJCH = ((dataById == null) ? DBINMACLOFB.Dialog : DBINMACLOFB.Panel);
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = DHKANLEIBBF;
		ButtonEventTriggerListener.GMBACJEEACH(OGIFLEFHDFE).onClick = PENPJMOFLIJ;
		ButtonEventTriggerListener.GMBACJEEACH(DBHBFJCBPNJ).onClick = BPPKENDANFL;
		ButtonEventTriggerListener.GMBACJEEACH(DHNJEGIINNL).onClick = HDNOMOACAKP;
		ButtonEventTriggerListener.GMBACJEEACH(NGIHKDGDDGL).onClick = HDNOMOACAKP;
		ButtonEventTriggerListener.GMBACJEEACH(AIPBNCDFPMP).onClick = DLKMCMBCMPA;
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is BMIMLJOBMMN bMIMLJOBMMN))
		{
			return;
		}
		IAILEOGEMGE = bMIMLJOBMMN.IAILEOGEMGE;
		JJKNCOLEFOO = bMIMLJOBMMN.JJKNCOLEFOO;
		PNKOEMINFGL = LKPKEOCIFAI.MINKPNHIEAA.GetDataById(IAILEOGEMGE, ignoreEmpty: true);
		DECOGPNLEFL = PNKOEMINFGL != null;
		if (DECOGPNLEFL)
		{
			EOKMDKANJAN = false;
			PMJNMNCODMF.text = HOMJKCMHFCE.OEFJKLGKDEC(100);
			PKFKHBDEMNG.text = PNKOEMINFGL.LOFOELMBDBM.EFBNCCHMFCE;
			JLANDIPLNBF.text = PNKOEMINFGL.JNKJGPLPKNN.EFBNCCHMFCE;
			CLFIAJMHMEP.text = HOMJKCMHFCE.OEFJKLGKDEC(803003);
			JDCIFDHJGFI.color = BJELBPNBMGF.JPDCCPKBBJJ(PNKOEMINFGL.DEMILDDLMBN);
			GEJDEBKKECA.color = BJELBPNBMGF.JPDCCPKBBJJ(PNKOEMINFGL.DEMILDDLMBN);
			string cLPIBAHMDDP = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? PNKOEMINFGL.CJJEJFLDNPN : PNKOEMINFGL.OKCGNFOGGDO);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.CEDEKFNOHFJ(cLPIBAHMDDP);
			AMHIJDNANLG.KJKHOEOBEPE(JLDANEKNAAH: false);
			GDBADMBODGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			EFBGLJOAAEH.KJKHOEOBEPE(JLDANEKNAAH: false);
			FBIAFFCBKAP.KJKHOEOBEPE(JLDANEKNAAH: false);
			KKGOCEJHLBA.KJKHOEOBEPE(JLDANEKNAAH: false);
			DBHBFJCBPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		OKOHJMONMDH = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IAILEOGEMGE);
		if (OKOHJMONMDH == null)
		{
			return;
		}
		KHPNDKKKENF = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OKOHJMONMDH.AHIMLLJCLLP);
		if (KHPNDKKKENF != null)
		{
			uint eONGALBBLOO = OKOHJMONMDH.ICEADEAOIJM;
			KNJIBGLMBJP = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eONGALBBLOO);
			PMJNMNCODMF.text = KHPNDKKKENF.NKJEENJHGMG.EFBNCCHMFCE;
			PKFKHBDEMNG.text = OKOHJMONMDH.LOFOELMBDBM.EFBNCCHMFCE;
			JLANDIPLNBF.text = OKOHJMONMDH.JNKJGPLPKNN.EFBNCCHMFCE;
			CLFIAJMHMEP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(500004), Singleton<CPEBOKAGMIK>.Instance.FOLOGJFHAJI());
			Singleton<CPEBOKAGMIK>.Instance.CHAPKGIJAJG(IAILEOGEMGE);
			AMHIJDNANLG.KJKHOEOBEPE(OKOHJMONMDH.FLDHOOJKOOH == 1);
			GDBADMBODGN.KJKHOEOBEPE(OKOHJMONMDH.FLDHOOJKOOH == 2);
			EFBGLJOAAEH.KJKHOEOBEPE(Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(OKOHJMONMDH));
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + OKOHJMONMDH.CLPIBAHMDDP);
			if (!string.IsNullOrEmpty(OKOHJMONMDH.NKBLLIDEIHL))
			{
				LLEONINPLOD.KJKHOEOBEPE(JLDANEKNAAH: true);
				LLEONINPLOD.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/SkinLogo/" + OKOHJMONMDH.NKBLLIDEIHL);
			}
			else
			{
				LLEONINPLOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			List<uint> list = OKOHJMONMDH.DAKIMHLPEDM.Where((uint i) =>
			{
				AECEAOHBKOK dataById3 = LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(i);
				return dataById3 != null && dataById3.HDLBLNMJEIF != 0;
			}).ToList();
			list.Sort((uint a, uint b) =>
			{
				AECEAOHBKOK dataById3 = LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(a);
				return LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(b).HDLBLNMJEIF.CompareTo(dataById3.HDLBLNMJEIF);
			});
			FBIAFFCBKAP.KJKHOEOBEPE(list.Count > 0);
			KKGOCEJHLBA.KJKHOEOBEPE(list.Count > 1);
			if (list.Count > 0)
			{
				AECEAOHBKOK dataById = LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(list.get_Item(0));
				GIEFANAIKFP.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/SkinType/" + dataById.DHFDLIIJLKP);
				CEGGMBCFEMI.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
				CEGGMBCFEMI.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById.DEMILDDLMBN);
			}
			if (list.Count > 1)
			{
				AECEAOHBKOK dataById2 = LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(list.get_Item(1));
				MKKHHKNHHIB.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/SkinType/" + dataById2.DHFDLIIJLKP);
				GMFPGFHIFMI.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				GMFPGFHIFMI.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById2.DEMILDDLMBN);
			}
			JDCIFDHJGFI.color = BJELBPNBMGF.JPDCCPKBBJJ(OKOHJMONMDH.DEMILDDLMBN);
			GEJDEBKKECA.color = BJELBPNBMGF.JPDCCPKBBJJ(OKOHJMONMDH.DEMILDDLMBN);
			HEBIHPHPOCL.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)OKOHJMONMDH.KKGGKKJLEFG);
			EOKMDKANJAN = true;
			bool flag = Singleton<DMDCDBLCFBL>.Instance.MPALJGCPIFK(KHPNDKKKENF.IHCHOJFOAAJ);
			if (flag)
			{
				EOKMDKANJAN = false;
			}
			DBHBFJCBPNJ.KJKHOEOBEPE(!flag);
			NGDHONJOAAM.KJKHOEOBEPE(EOKMDKANJAN);
		}
	}

	[CompilerGenerated]
	private void FDIOLDFLKKC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(230009));
			Singleton<MessageSystemEx>.Instance.SendMessage(41607u, this);
		}
	}
}
