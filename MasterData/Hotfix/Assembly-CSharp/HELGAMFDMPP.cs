using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HELGAMFDMPP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA IGGJIGCDGHA;

	private ELFHGMIKNKC GBFBIKAIBKD;

	private bool OAIOJHGBNBO = true;

	private PGHHLLCJJJH DBFNPPNBMAB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public HELGAMFDMPP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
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

	[CompilerGenerated]
	private void ECBHDODDBON(object GIANBBJADPH)
	{
		LODPNJFOIBN nEJIDECLNML = LobbyHelper.PHCLLBHGMIB(DBFNPPNBMAB);
		Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(nEJIDECLNML);
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(object ACCGGGPIHAM)
	{
		OAIOJHGBNBO = false;
		LODPNJFOIBN nEJIDECLNML = LobbyHelper.PHCLLBHGMIB(DBFNPPNBMAB);
		Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN((int)nEJIDECLNML);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DBFNPPNBMAB = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.JCOMFDOMCBJ.MJBLFKOOPJB);
		if (DBFNPPNBMAB != null)
		{
			MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(DBFNPPNBMAB.LOFOELMBDBM);
		}
		OAIOJHGBNBO = true;
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object ACCGGGPIHAM) =>
		{
			OAIOJHGBNBO = false;
			LODPNJFOIBN nEJIDECLNML = LobbyHelper.PHCLLBHGMIB(DBFNPPNBMAB);
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN((int)nEJIDECLNML);
		});
		MLMKNPCIAIB(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MNLLPMCINKF();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		bool flag = mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != (int)LobbyHelper.PHCLLBHGMIB(DBFNPPNBMAB);
		if (((mCCHHLJGDBF != null) & flag) && OAIOJHGBNBO)
		{
			MNLLPMCINKF();
		}
	}

	private void MNLLPMCINKF()
	{
		OAIOJHGBNBO = false;
		IGGJIGCDGHA?.OFCHJEBIIKP();
		GBFBIKAIBKD = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GIANBBJADPH) =>
		{
			LODPNJFOIBN nEJIDECLNML = LobbyHelper.PHCLLBHGMIB(DBFNPPNBMAB);
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(nEJIDECLNML);
		});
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
