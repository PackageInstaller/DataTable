using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GEHCGJHFGJE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OFGMPOPKMIK
	{
		public uint GLMHFKJLMDP;

		public uint KBNNPFBJMDN;

		public string FGEANDDHBBM;

		public string JMMAOFKJOIM;

		public Action<uint> HOGJIIKOOPL;

		public Action AIBNFEKMOOA;

		public Action MJGBAMNKGOK;

		public Action BIICKPLMPCK;

		public OFGMPOPKMIK()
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

	private uint GLMHFKJLMDP;

	private uint KBNNPFBJMDN;

	public string FGEANDDHBBM;

	public string JMMAOFKJOIM;

	private Action<uint> HOGJIIKOOPL;

	private Action AIBNFEKMOOA;

	private Action MJGBAMNKGOK;

	private Action BIICKPLMPCK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBOMLNAKKAE;

	private Component LDIMAGLOLCN;

	private Text PDBODOOLDOD;

	private Text KADEKAAFPIN;

	private Text PBGPDMPMBBB;

	private Text JHHGKBMAHLE;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild HKDMMOINGKK;

	private ScrollListChild OGJAALCKLNM;

	private RectTransform FKNLEMMBBID;

	private RectTransform NKFGDKIMPAK;

	private Text LFLDPDNABMD;

	private Image OCMNGPNEIFF;

	private RectTransform GIMELHPOBBE;

	private RectTransform DBFMKDHKDOK;

	private RectTransform KPGNPICHBND;

	private Image JLAOPHIJGLJ;

	private Image HJJFKAAPBBD;

	private Image KEMHPEKKPOF;

	private GFButton PLBJEPNIECL;

	private Text GMKMFJMJLDD;

	private Text MAEJBIBCOKK;

	private GFButton HNCECJCGPHD;

	private Text FGAHOIFGAHH;

	private Text BJNFMPMMGFN;

	private Image LMOJAIEHJMC;

	private void GAJLLGDGFOK(GameObject PJIBLJBPEAO)
	{
		KBNNPFBJMDN = 2u;
		PLBJEPNIECL.interactable = KBNNPFBJMDN == 1;
		HNCECJCGPHD.interactable = KBNNPFBJMDN == 2;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GLBKPMACAAE(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		BIICKPLMPCK?.Invoke();
	}

	private void JPJFLOHBJDM(GameObject PJIBLJBPEAO)
	{
		KBNNPFBJMDN = 1u;
		PLBJEPNIECL.interactable = KBNNPFBJMDN == 1;
		HNCECJCGPHD.interactable = KBNNPFBJMDN == 2;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Text");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		KADEKAAFPIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ConsumeNum");
		PBGPDMPMBBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameScene");
		JHHGKBMAHLE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameGun");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		HKDMMOINGKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		OGJAALCKLNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_GrpCurrency");
		FKNLEMMBBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top");
		NKFGDKIMPAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ConsumeRoot");
		LFLDPDNABMD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ConsumeTitle");
		OCMNGPNEIFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_ConsumeIcon");
		GIMELHPOBBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImgTop");
		DBFMKDHKDOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransGun");
		KPGNPICHBND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransScene");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		KEMHPEKKPOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Scene");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		MAEJBIBCOKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		FGAHOIFGAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum_1");
		BJNFMPMMGFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_2");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	private void LDBDPKLIAHN()
	{
		KPGNPICHBND.KJKHOEOBEPE(JLDANEKNAAH: false);
		DBFMKDHKDOK.KJKHOEOBEPE(JLDANEKNAAH: true);
		_ = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).NKJEENJHGMG.EFBNCCHMFCE;
		JLAOPHIJGLJ.sprite = Singleton<COGHNFFEMCF>.Instance.NBLMFCAFKHL(GLMHFKJLMDP, "S");
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(GLMHFKJLMDP);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.BBHADLCJJBB);
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.JDOODAFMHIC(lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		PDBODOOLDOD.text = JMMAOFKJOIM;
		KBOMLNAKKAE.text = FGEANDDHBBM;
		LIHMCKJNOLD();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public GEHCGJHFGJE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		MJGBAMNKGOK?.Invoke();
	}

	private void LIHMCKJNOLD()
	{
		IFDEINKBFDD dataById = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(GLMHFKJLMDP);
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById.BBHADLCJJBB);
		PLBJEPNIECL.interactable = KBNNPFBJMDN == 1;
		HNCECJCGPHD.interactable = KBNNPFBJMDN == 2;
		if (lDLDDKKCPLH.NHNJCNKMKBO != 0)
		{
			MAEJBIBCOKK.text = lDLDDKKCPLH.MDMAIPBEIOH();
			MAEJBIBCOKK.color = (lDLDDKKCPLH.OBEKMJGNOBK ? IJEJOMCEIAJ.CJMOIHGINBA : Color.white);
			GMKMFJMJLDD.KJKHOEOBEPE(lDLDDKKCPLH.OBEKMJGNOBK);
			GMKMFJMJLDD.text = lDLDDKKCPLH.ANHMKIFMJGM();
		}
		LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(lDLDDKKCPLH.LCHJEDDDPLP);
		FGAHOIFGAHH.text = lDLDDKKCPLH.DHOAIKPCDIK();
		FGAHOIFGAHH.color = (lDLDDKKCPLH.JOPFAHLGKHJ ? IJEJOMCEIAJ.CJMOIHGINBA : Color.white);
		BJNFMPMMGFN.KJKHOEOBEPE(lDLDDKKCPLH.JOPFAHLGKHJ);
		BJNFMPMMGFN.text = lDLDDKKCPLH.KPMPIFBHACK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		AIBNFEKMOOA?.Invoke();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = GLBKPMACAAE;
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = BELMFFBCGBO;
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = DHKANLEIBBF;
		MHCKECCEIAH.DCCGIKDBLPO(PLBJEPNIECL).onClick = GAJLLGDGFOK;
		MHCKECCEIAH.DCCGIKDBLPO(HNCECJCGPHD).onClick = JPJFLOHBJDM;
		if (MMCIMBBDCPD.CEGOMBCLFEM is OFGMPOPKMIK oFGMPOPKMIK)
		{
			GLMHFKJLMDP = oFGMPOPKMIK.GLMHFKJLMDP;
			KBNNPFBJMDN = oFGMPOPKMIK.KBNNPFBJMDN;
			FGEANDDHBBM = oFGMPOPKMIK.FGEANDDHBBM;
			JMMAOFKJOIM = oFGMPOPKMIK.JMMAOFKJOIM;
			HOGJIIKOOPL = oFGMPOPKMIK.HOGJIIKOOPL;
			AIBNFEKMOOA = oFGMPOPKMIK.AIBNFEKMOOA;
			MJGBAMNKGOK = oFGMPOPKMIK.MJGBAMNKGOK;
			BIICKPLMPCK = oFGMPOPKMIK.BIICKPLMPCK;
		}
		LDBDPKLIAHN();
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		HOGJIIKOOPL?.Invoke(KBNNPFBJMDN);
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
}
