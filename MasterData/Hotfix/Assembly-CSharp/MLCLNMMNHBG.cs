using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLCLNMMNHBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
	}

	[CompilerGenerated]
	private void ONBNHNHNFJB(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			Singleton<MHJIIPMGNOD>.Instance.OPPOJGKANGI();
			OBBAHOMKLNP();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
	}

	[CompilerGenerated]
	private void PAHGIFFMPML()
	{
		GAMDGPOGMBP gAMDGPOGMBP = new GAMDGPOGMBP
		{
			NEHAAJCANMG = Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML,
			OFCHBADIANN = 3u
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EsExploreReconnectLog, null, gAMDGPOGMBP);
		DMAIBPDOCDD.MHLBKMBMMJI?.JJAAEHGJFOB(EDABJLJPCOI.ExitTypeForce, (int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				Singleton<MHJIIPMGNOD>.Instance.OPPOJGKANGI();
				OBBAHOMKLNP();
			}
		});
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = DHKANLEIBBF;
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

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		Singleton<FFCPJMPJBKK>.Instance.OEGDHJOCMHP = true;
		OBBAHOMKLNP();
		DMAIBPDOCDD.MHLBKMBMMJI?.BPHCOKMGLMD();
	}

	public MLCLNMMNHBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		MessageBox.IDEHOODMEJI(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_ES_SettlementPauseDialog", HOMJKCMHFCE.OEFJKLGKDEC(2006046), () =>
		{
			GAMDGPOGMBP gAMDGPOGMBP = new GAMDGPOGMBP
			{
				NEHAAJCANMG = Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML,
				OFCHBADIANN = 3u
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EsExploreReconnectLog, null, gAMDGPOGMBP);
			DMAIBPDOCDD.MHLBKMBMMJI?.JJAAEHGJFOB(EDABJLJPCOI.ExitTypeForce, (int BPHHALPPCME) =>
			{
				if (BPHHALPPCME == -1000001)
				{
					Singleton<MHJIIPMGNOD>.Instance.OPPOJGKANGI();
					OBBAHOMKLNP();
				}
			});
		}, null, GAMGJNIMBJF: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIESOutsideMainPanelV2);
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
}
