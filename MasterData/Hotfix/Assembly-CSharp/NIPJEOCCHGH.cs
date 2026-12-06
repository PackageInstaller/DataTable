using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;

public class NIPJEOCCHGH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int HDKPJBFFKIA;

	private Button GDAFPBPJKPG;

	private void BONKOJODADP(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(810073);
			string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802047);
			if (Singleton<ELCLECKEIGP>.Instance.IIFGOEHAMLF)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(802048);
			}
			MessageBox.DIONNNOHNPO(ANDIBPAPCOP: HOMJKCMHFCE.OEFJKLGKDEC(802049), DJPEMAKFHAK: HOMJKCMHFCE.OEFJKLGKDEC(802016), FAJEJFNLIAM: APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Confirm"), JOAJDJJFJNL: APCFNMEIDEM.IDCLFCHCJHK("BtnIcon", "Icon_Btn_Back"), FGEANDDHBBM: fGEANDDHBBM, FCMKJABEDAA: fCMKJABEDAA, GJLMBIAACPN: (object param) =>
			{
				Singleton<ELCLECKEIGP>.Instance.FNCBKNICLEC = 0;
				Singleton<ELCLECKEIGP>.Instance.IAHCJALDPFO();
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}, BJCDOJOJFDD: (object d) =>
			{
				Singleton<ELCLECKEIGP>.Instance.FNCBKNICLEC = 0;
				Singleton<ELCLECKEIGP>.Instance.IAHCJALDPFO();
				LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
				Singleton<ELCLECKEIGP>.Instance.CBOBGFJBHFE();
			}, DCMFMMPBBHK: (object data) =>
			{
			});
		}
	}

	public NIPJEOCCHGH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IFGEENAEJBN = false;
		HDKPJBFFKIA = ((BLBAOLKJKLI.CEGOMBCLFEM != null) ? ((int)BLBAOLKJKLI.CEGOMBCLFEM) : 0);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "Btn_Close");
		GDAFPBPJKPG = transform.GetComponent<Button>();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = BONKOJODADP;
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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
}
