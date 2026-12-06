using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class JCDCFMOLHGL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BLDKMGCFCHL
	{
		public List<uint> JFCKLCNAKEM;

		public List<uint> GBNEIILIHJM;

		public List<uint> IAKAKHEKIGL;

		public BLDKMGCFCHL(List<uint> ODMNIKCPFKA, List<uint> FMLFNBFFOMK, List<uint> GCJNBOMEIIP)
		{
			JFCKLCNAKEM = ODMNIKCPFKA;
			GBNEIILIHJM = FMLFNBFFOMK;
			IAKAKHEKIGL = GCJNBOMEIIP;
		}
	}

	public List<uint> JFCKLCNAKEM;

	public List<uint> GBNEIILIHJM;

	public List<uint> IAKAKHEKIGL;

	private float OCFEEOEPOME;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is BLDKMGCFCHL bLDKMGCFCHL)
		{
			JFCKLCNAKEM = bLDKMGCFCHL.JFCKLCNAKEM;
			GBNEIILIHJM = bLDKMGCFCHL.GBNEIILIHJM;
			IAKAKHEKIGL = bLDKMGCFCHL.IAKAKHEKIGL;
		}
		OCFEEOEPOME = Time.time;
		int num = 3;
		int num2 = 0;
		if (JFCKLCNAKEM != null)
		{
			foreach (uint item in JFCKLCNAKEM)
			{
				if (num2 >= num)
				{
					break;
				}
				new PNBPAJNCODI(FAALMOIFKAC.GHHMGPGKEBD()).OCHKBLPHDMI(item);
				num2++;
			}
		}
		if (GBNEIILIHJM != null)
		{
			foreach (uint item2 in GBNEIILIHJM)
			{
				if (num2 >= num)
				{
					break;
				}
				new PNBPAJNCODI(FAALMOIFKAC.GHHMGPGKEBD()).ILPPGLBPLAA(item2);
				num2++;
			}
		}
		if (IAKAKHEKIGL == null)
		{
			return;
		}
		foreach (uint item3 in IAKAKHEKIGL)
		{
			if (num2 >= num)
			{
				break;
			}
			new PNBPAJNCODI(FAALMOIFKAC.GHHMGPGKEBD()).MKFILCAHEFO(item3);
			num2++;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public JCDCFMOLHGL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - OCFEEOEPOME >= 3f)
		{
			OBBAHOMKLNP();
		}
	}
}
