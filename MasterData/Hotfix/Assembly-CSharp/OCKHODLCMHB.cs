using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCKHODLCMHB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private NCFPNCMOGAD IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text IDDDBBOHGHB;

	private Text MDPHBEDHNFI;

	private Text HKBFFCPCLEB;

	private Text HBEHJJNBAJO;

	private Animator ECGHONOLNHH;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IDDDBBOHGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventType");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		HBEHJJNBAJO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Pos");
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FEDEEEMEKGJ;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void FEDEEEMEKGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyEventHintDialog);
		if (IEHJGDFOIFB != null && IEHJGDFOIFB.HCPHHBEOLJF != null)
		{
			IEHJGDFOIFB.HCPHHBEOLJF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
	}

	public OCKHODLCMHB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as NCFPNCMOGAD;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EHEJGBPNNDJ();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EHEJGBPNNDJ()
	{
		KNJIPKOPCLH dataById = LKPKEOCIFAI.KFMKALECNJI.GetDataById(IEHJGDFOIFB.EGMMPPMFOHG);
		NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(IEHJGDFOIFB.EJOEJOKBFHH);
		if (dataById.NLCEOGLCJCH == 1)
		{
			ECGHONOLNHH.SetInteger("Switch", 1);
			IDDDBBOHGHB.text = HOMJKCMHFCE.OEFJKLGKDEC(800903);
		}
		else
		{
			ECGHONOLNHH.SetInteger("Switch", 0);
			IDDDBBOHGHB.text = HOMJKCMHFCE.OEFJKLGKDEC(800904);
		}
		MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		HKBFFCPCLEB.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		HBEHJJNBAJO.text = dataById2.FCHEDIPLFHF.EFBNCCHMFCE;
	}
}
