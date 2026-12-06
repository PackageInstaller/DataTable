using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COPPLAFCIPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GGNOJPKCBPK
	{
		public uint BBADBPKMNDA;

		public bool FNGJHDLNGBP;

		public string KHCFLFHPPBI;

		public MPCAEBJJGFD AGIAEBKPEIM;

		public string ALKCACIKION;

		public string OJBMCNJGCGI;

		public GGNOJPKCBPK()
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

	private LuaBindingNew EBPOFLJGDIC;

	private Text BDMNEMHECHG;

	private Text FPEEIBOAPIJ;

	private Image PECOHJBOCGA;

	private RectTransform BKHBMINGMBF;

	private Button EKLHLCICAGO;

	private Button GDAFPBPJKPG;

	private RectTransform IEHBBAMDBHK;

	private Text BAAIHNNPGNF;

	private Image NKLPOIGLNND;

	private UIReplaceSkin PHCECPODPJA;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BDMNEMHECHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BossWord");
		FPEEIBOAPIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum");
		PECOHJBOCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RewardIcon");
		BKHBMINGMBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EmoRoot");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IEHBBAMDBHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BossEmo");
		BAAIHNNPGNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardHint");
		NKLPOIGLNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	public COPPLAFCIPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = JDCDBANLCCB;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (MMCIMBBDCPD.CEGOMBCLFEM is GGNOJPKCBPK gGNOJPKCBPK)
		{
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(Singleton<BNDNAEHHCIL>.Instance.BBBOGGOKHLB(gGNOJPKCBPK.BBADBPKMNDA));
			if (dataById != null)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(570190, dataById.MOLMKCBPIAH.EFBNCCHMFCE));
			}
		}
		OBBAHOMKLNP();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is GGNOJPKCBPK gGNOJPKCBPK)
		{
			NKLPOIGLNND.sprite = HFKAEGCLGKO.NOBPAPHJIFE(gGNOJPKCBPK.BBADBPKMNDA);
			BDMNEMHECHG.text = gGNOJPKCBPK.OJBMCNJGCGI;
			BAAIHNNPGNF.text = gGNOJPKCBPK.ALKCACIKION;
			FPEEIBOAPIJ.text = gGNOJPKCBPK.AGIAEBKPEIM.INBEPFFJIJG.ToString();
			PECOHJBOCGA.sprite = APCFNMEIDEM.NKNPPPJIJLH((uint)gGNOJPKCBPK.AGIAEBKPEIM.IMJMMNPMIEH);
			if (gGNOJPKCBPK.FNGJHDLNGBP)
			{
				IEHBBAMDBHK.KJKHOEOBEPE(JLDANEKNAAH: true);
				Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("WorldBoss/" + gGNOJPKCBPK.KHCFLFHPPBI + ".prefab", MOAEJIFDJCF: false), BKHBMINGMBF, worldPositionStays: false);
			}
			else
			{
				IEHBBAMDBHK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			HFKAEGCLGKO.HODENJDBHLB(gGNOJPKCBPK.BBADBPKMNDA, PHCECPODPJA);
		}
		else
		{
			BDMNEMHECHG.text = "[Debug]没有传入初始参数！！！";
		}
	}
}
