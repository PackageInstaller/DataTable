using System;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMOJPEFJKIE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NPNBJIBHHGP
	{
		public bool FDJGBKNOKBA;

		public Action JFDLCLPGJPJ;

		public NPNBJIBHHGP(bool MKGDPDPLAOK, Action OLBINFIMEOH = null)
		{
			FDJGBKNOKBA = MKGDPDPLAOK;
			JFDLCLPGJPJ = OLBINFIMEOH;
		}
	}

	public bool FDJGBKNOKBA;

	public Action JFDLCLPGJPJ;

	private uint FGGOFDJBDKM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Button FEMLMBNDBHM;

	private Button IKEPEGMNMKD;

	private Button HLBCLDBCECP;

	private ScrollListChild KAJIADBBMCL;

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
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

	private void BHPBLDNGLLD(GameObject PJIBLJBPEAO)
	{
		if (FDJGBKNOKBA)
		{
			Singleton<ELCLECKEIGP>.Instance.LJKJHMLFDLI(FGGOFDJBDKM, CCIOFBBPPBH: false);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.KOOGOLLMCKG(CCIOFBBPPBH: false);
		}
		MOOGECPOOFC mOOGECPOOFC = new MOOGECPOOFC(FGGOFDJBDKM, 1u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyBackgroundLog, null, mOOGECPOOFC);
		OBBAHOMKLNP();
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

	public JMOJPEFJKIE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is NPNBJIBHHGP nPNBJIBHHGP)
		{
			FDJGBKNOKBA = nPNBJIBHHGP.FDJGBKNOKBA;
			JFDLCLPGJPJ = nPNBJIBHHGP.JFDLCLPGJPJ;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Save");
		IKEPEGMNMKD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Use");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = BELMFFBCGBO;
		ButtonEventTriggerListener.GMBACJEEACH(FEMLMBNDBHM).onClick = BHPBLDNGLLD;
		ButtonEventTriggerListener.GMBACJEEACH(IKEPEGMNMKD).onClick = BFEBKHCDNNO;
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(801601);
		FGGOFDJBDKM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH;
		if (FDJGBKNOKBA)
		{
			HMFDHNJIIKM dataById = LKPKEOCIFAI.CNFPEGPJKOP.GetDataById(FGGOFDJBDKM);
			Vector3 nOKKGPADENC = new Vector3((float)dataById.CIFGCLAPDHI[0], (float)dataById.CIFGCLAPDHI[1], (float)dataById.CIFGCLAPDHI[2]);
			Vector3 kKJALPIDBAM = new Vector3((float)dataById.LLKOLAIIBDB[0], (float)dataById.LLKOLAIIBDB[1], (float)dataById.LLKOLAIIBDB[2]);
			float lNCKHOIOCCK = (float)dataById.LNCKHOIOCCK;
			MEILPKNECHC gCHJIGEGKLP = new MEILPKNECHC(nOKKGPADENC, kKJALPIDBAM);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP, null, lNCKHOIOCCK);
			FEMLMBNDBHM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.MPAMJHGDMNB();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JFDLCLPGJPJ?.Invoke();
		if (FDJGBKNOKBA)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.EEEOJLCBJJI(IBNEEGGFFAD: true);
		}
	}

	private void BFEBKHCDNNO(GameObject PJIBLJBPEAO)
	{
		if (FDJGBKNOKBA)
		{
			Singleton<ELCLECKEIGP>.Instance.LJKJHMLFDLI(FGGOFDJBDKM, CCIOFBBPPBH: true);
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.KOOGOLLMCKG(CCIOFBBPPBH: true);
		}
		MOOGECPOOFC mOOGECPOOFC = new MOOGECPOOFC(FGGOFDJBDKM, 2u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyBackgroundLog, null, mOOGECPOOFC);
		OBBAHOMKLNP();
	}
}
