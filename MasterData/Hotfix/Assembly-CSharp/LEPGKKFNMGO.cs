using System;
using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LEPGKKFNMGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DFMFNLNODJI
	{
		public Dictionary<uint, uint> HCOFFINLOJP;

		public uint LCOENBNFJBE;

		public Action BMCDMFEHDPM;

		public DFMFNLNODJI()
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

	private Dictionary<uint, uint> HCOFFINLOJP;

	private uint LCOENBNFJBE;

	private Action NLEHKNBAPGB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public LEPGKKFNMGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DFMFNLNODJI dFMFNLNODJI)
		{
			HCOFFINLOJP = dFMFNLNODJI.HCOFFINLOJP;
			LCOENBNFJBE = dFMFNLNODJI.LCOENBNFJBE;
			NLEHKNBAPGB = dFMFNLNODJI.BMCDMFEHDPM;
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		if (LCOENBNFJBE != 0)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isPartyReviewing)
				{
					Singleton<ELCLECKEIGP>.Instance.AKIMCBBDINO(LCOENBNFJBE);
				}
				else
				{
					Singleton<ELCLECKEIGP>.Instance.NCDNLDKIKLG(LCOENBNFJBE);
				}
			}
			else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.AmoParty)
			{
				Singleton<BNCAOIBMLMO>.Instance.NCDNLDKIKLG(LCOENBNFJBE);
			}
		}
		NLEHKNBAPGB?.Invoke();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DNBBEIKFFEO()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, uint> item in HCOFFINLOJP)
		{
			new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ()).OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
