using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPBNMLAOJGJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KFLAPBGBNNH
	{
		public List<MHJIIPMGNOD.JEAMNEOFEDK> FJCKKPPFOEF;

		public KFLAPBGBNNH()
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

	public enum JIGIJNGKFIJ
	{
		Gun,
		Equip,
		Bag,
		Storage,
		OtherWeapon,
		Max
	}

	private List<MHJIIPMGNOD.JEAMNEOFEDK> FJCKKPPFOEF = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private Dictionary<JIGIJNGKFIJ, List<MHJIIPMGNOD.JEAMNEOFEDK>> AINAMAPICHI = new Dictionary<JIGIJNGKFIJ, List<MHJIIPMGNOD.JEAMNEOFEDK>>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button MDOKDHOMPNJ;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void CLKJDCLGADI()
	{
		AINAMAPICHI.Clear();
		for (int i = 0; i < 5; i++)
		{
			AINAMAPICHI.Add((JIGIJNGKFIJ)i, new List<MHJIIPMGNOD.JEAMNEOFEDK>());
		}
		if (FJCKKPPFOEF == null)
		{
			return;
		}
		foreach (MHJIIPMGNOD.JEAMNEOFEDK item in FJCKKPPFOEF)
		{
			if (item == null)
			{
				continue;
			}
			switch (item.MHKODMDMAPH)
			{
			case HJIDLMLOJGF.Weapon:
				if (Singleton<MHJIIPMGNOD>.Instance.HIGPAADNEAO(item.OMPKIALFHKL, item.BBIPLPPPFFN))
				{
					AINAMAPICHI.get_Item(JIGIJNGKFIJ.OtherWeapon).Add(item);
				}
				else
				{
					AINAMAPICHI.get_Item(JIGIJNGKFIJ.Gun).Add(item);
				}
				break;
			case HJIDLMLOJGF.WeaponMod:
				AINAMAPICHI.get_Item(JIGIJNGKFIJ.Gun).Add(item);
				break;
			case HJIDLMLOJGF.Equip:
				AINAMAPICHI.get_Item(JIGIJNGKFIJ.Equip).Add(item);
				break;
			case HJIDLMLOJGF.Bag:
				AINAMAPICHI.get_Item(JIGIJNGKFIJ.Bag).Add(item);
				break;
			case HJIDLMLOJGF.Repo:
				AINAMAPICHI.get_Item(JIGIJNGKFIJ.Storage).Add(item);
				break;
			}
		}
		for (int j = 0; j < 5; j++)
		{
			List<MHJIIPMGNOD.JEAMNEOFEDK> list = AINAMAPICHI.get_Item((JIGIJNGKFIJ)j);
			if (list.Count > 0)
			{
				new GJLLMFOKHPM(FAALMOIFKAC.GHHMGPGKEBD()).PKBKGFGNFBL((JIGIJNGKFIJ)j, list);
			}
		}
	}

	[CompilerGenerated]
	private void NJHFMLALFPD(GameObject BPHHALPPCME)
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

	public JPBNMLAOJGJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KFLAPBGBNNH { FJCKKPPFOEF: not null } kFLAPBGBNNH)
		{
			FJCKKPPFOEF = kFLAPBGBNNH.FJCKKPPFOEF;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EDCDDBDGCMD();
		CLKJDCLGADI();
	}

	[CompilerGenerated]
	private void PDOCJLNFNNG(GameObject BPHHALPPCME)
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

	public void EDCDDBDGCMD()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
