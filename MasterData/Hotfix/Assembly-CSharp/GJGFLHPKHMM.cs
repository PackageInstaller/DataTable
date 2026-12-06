using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJGFLHPKHMM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NOHOJLIKHEF
	{
		public uint PIKMNGBLEDI;

		public uint ODKBAMLOAGJ;

		public Action EIFKMDOCDCP;

		public NOHOJLIKHEF()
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

	private NOHOJLIKHEF EHHNFOICBGI;

	private bool HOMDFPDIBDK;

	private DHDLEGKIBDK OIAPNLFMIFI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private GFButton DBHBFJCBPNJ;

	private Button AHPKDCHMMLK;

	private Button MDOKDHOMPNJ;

	private ScrollListChild JFJMKJGAKNE;

	private GFButton MLOPJAHHHPE;

	private RectTransform JHCMENHDDIE;

	private ScrollRect JBOBDDPIHMG;

	private void DBELNFGCOHN(GameObject ILBHDFODPJI)
	{
		HOMDFPDIBDK = !HOMDFPDIBDK;
		JHCMENHDDIE.KJKHOEOBEPE(HOMDFPDIBDK);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DKOBKGGBFPB;
		MHCKECCEIAH.DCCGIKDBLPO(MLOPJAHHHPE).onClick = DBELNFGCOHN;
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

	public GJGFLHPKHMM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NOHOJLIKHEF eHHNFOICBGI)
		{
			EHHNFOICBGI = eHHNFOICBGI;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		HOMDFPDIBDK = false;
		JHCMENHDDIE.KJKHOEOBEPE(HOMDFPDIBDK);
		JFJMKJGAKNE.PNIJEOPHBEE();
		OIAPNLFMIFI = new DHDLEGKIBDK(JFJMKJGAKNE.JBJILGPFMHJ());
		OIAPNLFMIFI.OCBCHJFKEJE(EHHNFOICBGI.PIKMNGBLEDI);
		OIAPNLFMIFI.NHGNFCMPJNF(IOICAEFBKPO);
	}

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		OBBAHOMKLNP();
		EHHNFOICBGI?.EIFKMDOCDCP?.Invoke();
	}

	protected override void FALCDMCOLAO()
	{
		OIAPNLFMIFI.MHEEICBDOEE();
		if (HOMDFPDIBDK)
		{
			HKKFOKILNDE.AIOOENCEBAH(EHHNFOICBGI.PIKMNGBLEDI);
		}
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JBOBDDPIHMG.verticalNormalizedPosition = 1f;
		MLOPJAHHHPE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DBHBFJCBPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dressed");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JFJMKJGAKNE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Recommend");
		MLOPJAHHHPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TodayHint");
		JHCMENHDDIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TodayCheck");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Content");
	}

	private void IOICAEFBKPO(PBLCBBPBEGJ DMLAAAJAFLL)
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(EHHNFOICBGI.PIKMNGBLEDI, EHHNFOICBGI.ODKBAMLOAGJ, LGKMAACCKOO.LobbyFurnitureSuit));
	}
}
