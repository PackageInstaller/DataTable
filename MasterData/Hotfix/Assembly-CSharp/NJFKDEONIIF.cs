using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NJFKDEONIIF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BDEOLEABNCF
	{
		public BDEOLEABNCF()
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

	private BDEOLEABNCF IDFBMBLBLPB;

	private bool HAHNJGOEIAN;

	private IFDEINKBFDD AKBFJCBMECJ;

	private MEFPBKDAJMD.MPOAMJCDAAC EDLNLDJCOGO;

	private List<HNMGILHDBMD> LODFPLDLFMM = new List<HNMGILHDBMD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Text LDIMAGLOLCN;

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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HAHNJGOEIAN = false;
		foreach (HNMGILHDBMD item in LODFPLDLFMM)
		{
			item.MHEEICBDOEE();
		}
		LODFPLDLFMM.Clear();
		if (MEFPBKDAJMD.KKOMPNAKGDB() != EDLNLDJCOGO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.AsmrParameterSet, null, MEFPBKDAJMD.FBOIDJEJFNP());
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MNPLHCDBMIM()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (HNMGILHDBMD item in LODFPLDLFMM)
		{
			item.MHEEICBDOEE();
		}
		LODFPLDLFMM.Clear();
		foreach (uint item2 in AKBFJCBMECJ.MHEGKKDEMMK)
		{
			HNMGILHDBMD hNMGILHDBMD = new HNMGILHDBMD(FAALMOIFKAC.JBJILGPFMHJ());
			hNMGILHDBMD.BKFGLFEKBCD(item2);
			LODFPLDLFMM.Add(hNMGILHDBMD);
		}
		HNMGILHDBMD hNMGILHDBMD2 = new HNMGILHDBMD(FAALMOIFKAC.JBJILGPFMHJ());
		hNMGILHDBMD2.FHCCHEGIDBC(MEFPBKDAJMD.KKOMPNAKGDB());
		LODFPLDLFMM.Add(hNMGILHDBMD2);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB0*/;
		}
	}

	public NJFKDEONIIF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB0*/;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDFBMBLBLPB = MMCIMBBDCPD.CEGOMBCLFEM as BDEOLEABNCF;
		AKBFJCBMECJ = LKPKEOCIFAI.MLFLPKAFHGM.GetDataById(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.AsmrManager.AGCBHDIAJLG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EDLNLDJCOGO = MEFPBKDAJMD.KKOMPNAKGDB();
		MNPLHCDBMIM();
	}
}
