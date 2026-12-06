using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APBAKJMJOIC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint OFJABDAKEHP;

	private AOCNCHBALPK OINMKHGNNJB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private ScrollListChild PPOCIDJDMMH;

	private Animator OJKFPJOMLLA;

	private Text EFKINGJMPBL;

	private RectTransform PJDDKBPFDHA;

	public APBAKJMJOIC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		OINMKHGNNJB = BLBAOLKJKLI.CEGOMBCLFEM as AOCNCHBALPK;
		OFJABDAKEHP = OINMKHGNNJB.HLONONMPEDJ;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		EFKINGJMPBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DescText");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
		{
			Singleton<ELCLECKEIGP>.Instance.CBOBGFJBHFE();
		}
		else
		{
			Singleton<ELCLECKEIGP>.Instance.FGIHGLLAOEC();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MDPHBEDHNFI.text = OINMKHGNNJB.LFCEIDHJLBJ.IAIJNOLCJLE.EFBNCCHMFCE;
		PJDDKBPFDHA.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (OINMKHGNNJB.DGFAMHGNNIL)
		{
			EFKINGJMPBL.text = HOMJKCMHFCE.OEFJKLGKDEC(802015);
		}
		else
		{
			EFKINGJMPBL.text = HOMJKCMHFCE.OEFJKLGKDEC(802044);
		}
		PPOCIDJDMMH.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in OINMKHGNNJB.LFCEIDHJLBJ.JLDPALMGCBE)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(PPOCIDJDMMH.JBJILGPFMHJ());
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			mJHJCPICCOD.FJMNGEOGJKF(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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
}
