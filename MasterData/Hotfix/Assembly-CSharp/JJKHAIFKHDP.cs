using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JJKHAIFKHDP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private List<HBBPPAMAKOJ> IAFKBGKNJAH = new List<HBBPPAMAKOJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LNELHJPOFHG = (uint)MMCIMBBDCPD.CEGOMBCLFEM;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = NODMPBIEKNK;
		CIBHKKGJLFC();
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
		foreach (HBBPPAMAKOJ item in IAFKBGKNJAH)
		{
			item.MHEEICBDOEE();
		}
		IAFKBGKNJAH.Clear();
		FAALMOIFKAC.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void GIKMGENJLDA()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		LGBMNMMHLLL dataById = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(LNELHJPOFHG);
		uint[] array = ACDBAAPEGLC(dataById);
		if (array != null)
		{
			uint[] array2 = array;
			foreach (uint num in array2)
			{
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				HBBPPAMAKOJ hBBPPAMAKOJ = new HBBPPAMAKOJ(FAALMOIFKAC.JBJILGPFMHJ());
				hBBPPAMAKOJ.PKBKGFGNFBL(dataById2);
				IAFKBGKNJAH.Add(hBBPPAMAKOJ);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private unsafe uint[] ACDBAAPEGLC(LGBMNMMHLLL DMLAAAJAFLL)
	{
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected native int or pointer, but got Obj
		//IL_0009: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				string[] array = default;
				if ((nint)(/*Error near IL_0007: Stack underflow*/ - /*Error near IL_0004: ldloca 59 (out-of-bounds)*/) >= (nint)(*(IntPtr*)(nint)array))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2.5043828714125638E-110;
				_ = 8;
				/*Error near IL_0015: Unknown opcode: 0xAB*/;
			}
			if (/*Error near IL_002d: Stack underflow*/ == /*Error near IL_002d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0033: Stack underflow*/ > 7)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0033: Unknown opcode: 0xAA*/;
		}
		/*Error near IL_0017: Unknown opcode: 0xEB*/;
	}

	private void CIBHKKGJLFC()
	{
		GIKMGENJLDA();
	}

	public JJKHAIFKHDP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
