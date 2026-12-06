using System;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADDPLIPICED : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint EFBNDKONPDI;

	private bool BMCFMHIODMP;

	private LuaBindingNew EBPOFLJGDIC;

	private ButtonSoundController GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button KOAFIKLDLFD;

	private Button OIGMNCDGCGA;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private ScrollListChild BEABFPADPHP;

	private Text BAFADPFODIL;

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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LOGBAKNKMNM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<ButtonSoundController>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KOAFIKLDLFD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLeft");
		OIGMNCDGCGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRight");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BEABFPADPHP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Chapter");
		BAFADPFODIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChapterBuy");
	}

	private void FBPAOGFHBPE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyMiniGameBuyDialog);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(KOAFIKLDLFD).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(OIGMNCDGCGA).onClick = JDJNJAKOPIP;
	}

	public ADDPLIPICED(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		EFBNDKONPDI = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void LOGBAKNKMNM()
	{
		GOHABFIOHJL gOHABFIOHJL = new GOHABFIOHJL(BEABFPADPHP.GHHMGPGKEBD());
		gOHABFIOHJL.PKBKGFGNFBL(EFBNDKONPDI);
		gOHABFIOHJL.PHNGHECKOMO(JFFBEPDOIGE: false);
		FOKECMLFFPN dataById = LKPKEOCIFAI.EBCBHEGHOFC.GetDataById(EFBNDKONPDI);
		BAFADPFODIL.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800009), dataById.BNCGGAFODKE.EFBNCCHMFCE);
		uint key = dataById.IDHNKHMOEHN.First().Key;
		uint value = dataById.IDHNKHMOEHN.First().Value;
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(key);
		int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(key, MDNIILLFDAD: false, 0L);
		if (num >= value)
		{
			BMCFMHIODMP = true;
			ALECGJNLLNK.text = $"{num}/{value}";
		}
		else
		{
			BMCFMHIODMP = false;
			ALECGJNLLNK.text = $"<color=#FF5E41>{num}</color>/{value}";
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void JDJNJAKOPIP(GameObject PJIBLJBPEAO)
	{
		if (!BMCFMHIODMP)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(252007));
			return;
		}
		Singleton<BFCFEOIOHLE>.Instance.EHCDGPHLPLH(EFBNDKONPDI, MODIPILGDDB.PayGame, EFBNDKONPDI, (int code) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyMiniGameBuyDialog);
		});
	}
}
