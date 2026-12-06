using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNNNFPJAOJI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FNFNPALMPKM
	{
		public uint BBADBPKMNDA;

		public FNFNPALMPKM()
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

	private uint BBADBPKMNDA;

	private CGIPOHAMHKH MNMPMEBELOJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DHHEGMDKFJH;

	private Text MDPHBEDHNFI;

	private Image EGPCFAMGHIJ;

	private Text KCDGAIEEALN;

	private Text AJGFPEICCJO;

	private Text DHDALDMHJMM;

	private Text MNCOENDGDPP;

	private Text MNDDHMKLJCA;

	private Image AJBAHCGEOMJ;

	private Text KHKMMOHIJFN;

	private Button EKLHLCICAGO;

	private Button HLBCLDBCECP;

	private RectTransform PAOGFCMCPJI;

	private RectTransform FMDOADGJFBH;

	private RectTransform MOLHBHFDBJO;

	private UIReplaceSkin PHCECPODPJA;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DHHEGMDKFJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseGp");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		EGPCFAMGHIJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Gun");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		AJGFPEICCJO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankScore");
		DHDALDMHJMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RankHint");
		MNCOENDGDPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PersonVouch");
		MNDDHMKLJCA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PersonVouchHint");
		AJBAHCGEOMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_VouchTicket");
		KHKMMOHIJFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_VouchTicketNum");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		PAOGFCMCPJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SlideRoot");
		FMDOADGJFBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunRankHint");
		MOLHBHFDBJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PersonVouchHint");
		PHCECPODPJA = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mSkin_Theme");
	}

	public KNNNFPJAOJI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DHHEGMDKFJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		MNMPMEBELOJ.AFCECCHEKAL(null);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MNMPMEBELOJ = new CGIPOHAMHKH(PAOGFCMCPJI);
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is FNFNPALMPKM fNFNPALMPKM)
		{
			BBADBPKMNDA = fNFNPALMPKM.BBADBPKMNDA;
		}
		HFKAEGCLGKO.HODENJDBHLB(BBADBPKMNDA, PHCECPODPJA);
		uint num = Singleton<BNDNAEHHCIL>.Instance.BBBOGGOKHLB(BBADBPKMNDA);
		uint lLHOLOLDGHL = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(num);
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(570103, dataById.LOFOELMBDBM.EFBNCCHMFCE);
		EGPCFAMGHIJ.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.IEANFILHDBE);
		KCDGAIEEALN.text = lLHOLOLDGHL.ToString();
		KCDGAIEEALN.color = HFKAEGCLGKO.LBAFJMCHHHP(lLHOLOLDGHL);
		AJGFPEICCJO.text = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(num).ToString();
		ulong num2 = Singleton<BNDNAEHHCIL>.Instance.GFNJAFDLKJF(BBADBPKMNDA, num);
		if (num2 != 0L && num2 <= LKPKEOCIFAI.OIMAKIHDIPN.PPCODFJMILD)
		{
			DHDALDMHJMM.text = HOMJKCMHFCE.OEFJKLGKDEC(570111, num2);
			FMDOADGJFBH.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			FMDOADGJFBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num3 = Singleton<BNDNAEHHCIL>.Instance.OMMHPKBDFDO(BBADBPKMNDA);
		if (Singleton<BNDNAEHHCIL>.Instance.EBBEEKCDLJO(BBADBPKMNDA, out var GGELCJBEGHB))
		{
			MNCOENDGDPP.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num3, HOMJKCMHFCE.OEFJKLGKDEC(570107, GGELCJBEGHB));
		}
		else if (GGELCJBEGHB != 0)
		{
			MNCOENDGDPP.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num3, HOMJKCMHFCE.OEFJKLGKDEC(570108, GGELCJBEGHB));
		}
		else
		{
			MNCOENDGDPP.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num3, HOMJKCMHFCE.OEFJKLGKDEC(570131));
		}
		uint num4 = Singleton<BNDNAEHHCIL>.Instance.JHEECIFNIMA(BBADBPKMNDA);
		if (num4 != 0 && num4 <= LKPKEOCIFAI.OIMAKIHDIPN.PPCODFJMILD)
		{
			MNDDHMKLJCA.text = HOMJKCMHFCE.OEFJKLGKDEC(570111, num4);
			MOLHBHFDBJO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MOLHBHFDBJO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MHJLIKCPLAK mHJLIKCPLAK = HFKAEGCLGKO.HBECPFFJHJI(BBADBPKMNDA);
		AJBAHCGEOMJ.sprite = APCFNMEIDEM.NKNPPPJIJLH(mHJLIKCPLAK.OLDNKPFDELN);
		int num5 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(mHJLIKCPLAK.OLDNKPFDELN, 0L);
		MNMPMEBELOJ.OHAMDALMEMH(num5);
		MNMPMEBELOJ.HEFNMPNECFI(num5);
		KHKMMOHIJFN.text = num5.ToString();
		EKLHLCICAGO.interactable = MNMPMEBELOJ.DNKINNAGKKE > 0;
	}

	private void KIHFBEBELMJ(int IMBDBDFDNLH)
	{
		KHKMMOHIJFN.text = IMBDBDFDNLH.ToString();
		EKLHLCICAGO.interactable = IMBDBDFDNLH > 0;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DHHEGMDKFJH).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		MNMPMEBELOJ.AFCECCHEKAL(KIHFBEBELMJ);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		MNMPMEBELOJ.MHEEICBDOEE();
		base.FALCDMCOLAO();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		Singleton<BNDNAEHHCIL>.Instance.GJPKDHPOKMF(BBADBPKMNDA, (uint)MNMPMEBELOJ.DNKINNAGKKE, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(570169));
			}
		});
		OBBAHOMKLNP();
	}
}
