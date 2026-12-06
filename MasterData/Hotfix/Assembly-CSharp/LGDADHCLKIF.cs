using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGDADHCLKIF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AINODEJOBGF
	{
		public GPLEPCHEFDE EGAIGOOFGAF;

		public bool IBNAHLNCFGN;

		public Action<bool> AKDHMCHGDML;

		public bool DIFEEBJAPFJ;

		public AINODEJOBGF()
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

	private AINODEJOBGF DMLAAAJAFLL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Text OIMHNAHNCNB;

	private Text GEOJCDPGHKO;

	private Image HGFLKGKHPNL;

	private Text MDEIKEEFDNK;

	private Text HELGLFGLFHC;

	private RectTransform FPIONMFEBFM;

	private Button HLBCLDBCECP;

	private Button MBDLMOHLMPK;

	private Button PJJKFLFEOLP;

	private RectTransform KALAMCONABB;

	private RectTransform PMCIDEANFEK;

	private Image KJBKJEAJHEL;

	private Image ILHEMEGJBEA;

	private RectTransform KPLMBLGFGHB;

	private Text MCKDIJJNMLD;

	private RectTransform PAHIPBJGGPL;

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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		DMLAAAJAFLL = MMCIMBBDCPD.CEGOMBCLFEM as AINODEJOBGF;
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		HGFLKGKHPNL.sprite = APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.POPKBLDKFOI.EKEDCJEPIBA);
		MDEIKEEFDNK.text = DMLAAAJAFLL.EGAIGOOFGAF.KOCHLLCBFOB.ToString();
		if (DMLAAAJAFLL.EGAIGOOFGAF.MKDHEDPIIJG)
		{
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: true);
			FPIONMFEBFM.KJKHOEOBEPE(JLDANEKNAAH: true);
			MCKDIJJNMLD.text = OKIDDACBIPG.DANGKIOPHLE(DMLAAAJAFLL.EGAIGOOFGAF.OMEBACNCLBF);
			HELGLFGLFHC.text = DMLAAAJAFLL.EGAIGOOFGAF.KIJPPMJDOHA.ToString();
		}
		else
		{
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
			FPIONMFEBFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(DMLAAAJAFLL.EGAIGOOFGAF.MHLBFDCIHJG);
		if (dataById != null)
		{
			KJBKJEAJHEL.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.CICBJAGANKJ);
			OIMHNAHNCNB.text = dataById.KADMJBFIAAG.EFBNCCHMFCE;
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ);
			if (dataById2 != null)
			{
				GEOJCDPGHKO.text = dataById2.HPIFBBHAPHL.EFBNCCHMFCE;
			}
		}
		OHDGMEALJJP dataById3 = LKPKEOCIFAI.GBAKKJLPGPN.GetDataById(DMLAAAJAFLL.EGAIGOOFGAF.IJDPPLOPAIJ);
		ILHEMEGJBEA.sprite = dataById3.JONHOBCGNJI();
		FKHCAEOLGDE();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MBDLMOHLMPK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(PJJKFLFEOLP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = null;
	}

	private void FKHCAEOLGDE()
	{
		PAHIPBJGGPL.KJKHOEOBEPE(DMLAAAJAFLL.DIFEEBJAPFJ);
		KALAMCONABB.KJKHOEOBEPE(!DMLAAAJAFLL.IBNAHLNCFGN);
		PMCIDEANFEK.KJKHOEOBEPE(DMLAAAJAFLL.IBNAHLNCFGN);
	}

	private void KKNCKGLFMLD(GameObject ILBHDFODPJI)
	{
		DMLAAAJAFLL.IBNAHLNCFGN = false;
		DMLAAAJAFLL.AKDHMCHGDML?.Invoke(DMLAAAJAFLL.IBNAHLNCFGN);
		OBBAHOMKLNP();
	}

	public LGDADHCLKIF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181862972870792E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		OIMHNAHNCNB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GoodsName");
		GEOJCDPGHKO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GoodsDescription");
		HGFLKGKHPNL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Coin");
		MDEIKEEFDNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CoinPrice");
		HELGLFGLFHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OriginPrice");
		FPIONMFEBFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OriginPrice");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		MBDLMOHLMPK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Preorder");
		PJJKFLFEOLP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CancelOrder");
		KALAMCONABB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Preorder");
		PMCIDEANFEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CancelOrder");
		KJBKJEAJHEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GoodsItem");
		ILHEMEGJBEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Merchant");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		PAHIPBJGGPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CheckButtonGroup");
	}

	private void DDOLPLEPMDP(GameObject ILBHDFODPJI)
	{
		DMLAAAJAFLL.IBNAHLNCFGN = true;
		DMLAAAJAFLL.AKDHMCHGDML?.Invoke(DMLAAAJAFLL.IBNAHLNCFGN);
		OBBAHOMKLNP();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MBDLMOHLMPK).onClick = DDOLPLEPMDP;
		MHCKECCEIAH.DCCGIKDBLPO(PJJKFLFEOLP).onClick = KKNCKGLFMLD;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}
}
