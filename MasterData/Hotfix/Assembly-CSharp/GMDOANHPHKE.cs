using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GMDOANHPHKE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GAMEGDMBAMN
	{
		public List<LHGNLLPIMOI> AABOFOJDBPG;

		public GAMEGDMBAMN()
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

	private List<LHGNLLPIMOI> AABOFOJDBPG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController PKNNGCGMIAM;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is GAMEGDMBAMN gAMEGDMBAMN)
		{
			AABOFOJDBPG = gAMEGDMBAMN.AABOFOJDBPG;
			PKNNGCGMIAM.FHFAPLPACHG(AABOFOJDBPG.Count);
		}
	}

	public GMDOANHPHKE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
		PKNNGCGMIAM.FNDPOPNPFMI = null;
		PKNNGCGMIAM.PLPAJEHLGFB = null;
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		PKNNGCGMIAM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Items");
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (Singleton<KILCFJOMFKF>.Instance.JOAIDCCABBH())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyAmoTescoLevelUpPanel);
		}
		OBBAHOMKLNP();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			LHGNLLPIMOI lHGNLLPIMOI = AABOFOJDBPG.get_Item(JFDBEBMJNEE);
			GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(lHGNLLPIMOI.MHLBFDCIHJG);
			mJHJCPICCOD.OEFDOBHINHI(dataById.CICBJAGANKJ, (int)dataById.KPLBBCMGMKJ, 0L);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
		PKNNGCGMIAM.FNDPOPNPFMI = KFPHNKPNIPP;
		PKNNGCGMIAM.PLPAJEHLGFB = IBKHNIKNMJB;
	}
}
