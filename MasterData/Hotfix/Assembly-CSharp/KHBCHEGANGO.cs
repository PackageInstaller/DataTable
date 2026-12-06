using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KHBCHEGANGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint FJKLKANFAGL;

	private List<MJHJCPICCOD> NMADCNHILHG = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator OJKFPJOMLLA;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private ScrollListChild PPOCIDJDMMH;

	private Text EFKINGJMPBL;

	public KHBCHEGANGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		FJKLKANFAGL = (BLBAOLKJKLI.CEGOMBCLFEM as GAIHCJAFAOD)?.JDOAEINPJFL ?? 0;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OJKFPJOMLLA.SetInteger("Switch", 2);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		EFKINGJMPBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DescText");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAmoWishSpecialPlotCompletedDialog);
			LobbyHelper.GPFILNFGKDD(HAGLNLAFGNA: false);
			Singleton<FBMILMFLJFI>.Instance.MCADJIIJLLM();
		};
		bool flag = Singleton<BNCAOIBMLMO>.Instance.MDGEEMMPGKH(FJKLKANFAGL);
		bool flag2 = Singleton<BNCAOIBMLMO>.Instance.FECCAJJNBMA(FJKLKANFAGL);
		MAALHDENBAG dataById = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(FJKLKANFAGL);
		if (((dataById != null) & flag) && !flag2)
		{
			Singleton<BNCAOIBMLMO>.Instance.KGGDPALPJMM(FJKLKANFAGL);
			for (int num = 0; num < dataById.JEGNIPDNBCJ.OMLJOLDNBOE.Count; num++)
			{
				uint iHCHOJFOAAJ = dataById.JEGNIPDNBCJ.OMLJOLDNBOE[num];
				uint iNBEPFFJIJG = dataById.JEGNIPDNBCJ.DNKINNAGKKE[num];
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(PPOCIDJDMMH.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
				NMADCNHILHG.Add(mJHJCPICCOD);
			}
		}
		EFKINGJMPBL.text = HOMJKCMHFCE.OEFJKLGKDEC(802711);
		if (dataById != null)
		{
			MDPHBEDHNFI.text = dataById.GOLAOIABNFD.EFBNCCHMFCE;
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OJKFPJOMLLA.SetInteger("Switch", 2);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (MJHJCPICCOD item in NMADCNHILHG)
		{
			item?.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
