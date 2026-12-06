using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KANEFAGNFOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AMGGBKPCAPK
	{
		public uint LBDGPDDJFGL;

		public uint ACPHPMADMEP;

		public AMGGBKPCAPK()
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

	private AKLCEGHALOA GCLDCHDIKDK;

	private DFJGPILOIDM ACLOPCMGLCK;

	private uint LBDGPDDJFGL;

	private uint ACPHPMADMEP;

	private LDLDDKKCPLH AEMNBFLDPLA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Button KLAODEHKLGD;

	private RectTransform NFBHGHHCDFL;

	private Text OIMHNAHNCNB;

	private RectTransform KMKCKHBFLNN;

	private Image JIKCFIJDCGA;

	private Text KOPJHDPAFAA;

	public KANEFAGNFOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is AMGGBKPCAPK aMGGBKPCAPK)
		{
			LBDGPDDJFGL = aMGGBKPCAPK.LBDGPDDJFGL;
			ACPHPMADMEP = aMGGBKPCAPK.ACPHPMADMEP;
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = null;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(KLAODEHKLGD).onClick = DKOBKGGBFPB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		KLAODEHKLGD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Purchase");
		NFBHGHHCDFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemInfo");
		OIMHNAHNCNB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GoodsName");
		KMKCKHBFLNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinGiftDetail");
		JIKCFIJDCGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PriceIcon");
		KOPJHDPAFAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PriceNum");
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

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		if (AEMNBFLDPLA == null || AEMNBFLDPLA.PKNOKCAJLJF == 0)
		{
			return;
		}
		JDJKFDGCPJN jDJKFDGCPJN = AEMNBFLDPLA.EKBNLNNDDCP();
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(jDJKFDGCPJN.ODKBAMLOAGJ, 0L) >= jDJKFDGCPJN.EPGNAMCNAKN)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK(AEMNBFLDPLA.IHCHOJFOAAJ, jDJKFDGCPJN.ODKBAMLOAGJ, jDJKFDGCPJN.EPGNAMCNAKN, (int errorCode) =>
			{
				if (errorCode.PDGJBGCPCDD())
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
			});
			OBBAHOMKLNP();
			return;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(ACPHPMADMEP);
		JDJKFDGCPJN jDJKFDGCPJN2 = lDLDDKKCPLH.EKBNLNNDDCP();
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(jDJKFDGCPJN2.ODKBAMLOAGJ);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(jDJKFDGCPJN.ODKBAMLOAGJ);
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(260449, dataById2.LOFOELMBDBM.EFBNCCHMFCE), HOMJKCMHFCE.OEFJKLGKDEC(260450, jDJKFDGCPJN2.EPGNAMCNAKN, dataById.LOFOELMBDBM.EFBNCCHMFCE, lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).INBEPFFJIJG, dataById2.LOFOELMBDBM.EFBNCCHMFCE), null, (object BPHHALPPCME) =>
		{
			CCBKNHNGMBJ();
		}, null, HFAKLOGEFPC);
	}

	private void IPPHGLHMOEI()
	{
		if (AEMNBFLDPLA == null)
		{
			LoggerHelper.Error($"没有配置相关商品：{LBDGPDDJFGL}");
			return;
		}
		GCLDCHDIKDK.JBPKCCPHNCO(AEMNBFLDPLA);
		OIMHNAHNCNB.text = AEMNBFLDPLA.LOFOELMBDBM;
		ACLOPCMGLCK.PKBKGFGNFBL(AEMNBFLDPLA);
		JDJKFDGCPJN jDJKFDGCPJN = AEMNBFLDPLA.EKBNLNNDDCP();
		if (jDJKFDGCPJN == null)
		{
			return;
		}
		if (ACPHPMADMEP != 0)
		{
			IEFJJDIPBFP.JPCFHINBFMJ.GKAKGENMOGH(jDJKFDGCPJN.ODKBAMLOAGJ, CCBKNHNGMBJ);
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(ACPHPMADMEP);
			if (lDLDDKKCPLH != null)
			{
				JDJKFDGCPJN jDJKFDGCPJN2 = lDLDDKKCPLH.EKBNLNNDDCP();
				IEFJJDIPBFP.JPCFHINBFMJ.GKAKGENMOGH(jDJKFDGCPJN2.ODKBAMLOAGJ);
			}
		}
		else
		{
			IEFJJDIPBFP.JPCFHINBFMJ.GKAKGENMOGH(jDJKFDGCPJN.ODKBAMLOAGJ);
		}
		JIKCFIJDCGA.sprite = APCFNMEIDEM.NKNPPPJIJLH(jDJKFDGCPJN.ODKBAMLOAGJ);
		KOPJHDPAFAA.text = jDJKFDGCPJN.EPGNAMCNAKN.ToString();
	}

	[CompilerGenerated]
	private void CBMNBENPFAP(object BPHHALPPCME)
	{
		CCBKNHNGMBJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GCLDCHDIKDK = new AKLCEGHALOA(NFBHGHHCDFL);
		ACLOPCMGLCK = new DFJGPILOIDM(KMKCKHBFLNN);
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		AEMNBFLDPLA = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		IPPHGLHMOEI();
		BAPLPIKFMKH();
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void CCBKNHNGMBJ()
	{
		if (ACPHPMADMEP != 0)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(ACPHPMADMEP);
			if (lDLDDKKCPLH != null)
			{
				MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB = new MNFAIDGAPKG.CIFHNBGDJJJ(lDLDDKKCPLH, 0L);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
			}
		}
	}
}
