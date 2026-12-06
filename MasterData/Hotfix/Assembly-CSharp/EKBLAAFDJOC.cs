using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKBLAAFDJOC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public EOAADOGBIJA.JHAMDELGKEA GIOIAILOHEN;

	private List<APCLOBJFFFJ> JGDFAHDBPHK = new List<APCLOBJFFFJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button AHPKDCHMMLK;

	private ScrollListChild KAJIADBBMCL;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GIOIAILOHEN = MMCIMBBDCPD.CEGOMBCLFEM as EOAADOGBIJA.JHAMDELGKEA;
	}

	public EKBLAAFDJOC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	protected unsafe override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		List<IFJCCKIFPHC> gADGNCCJGEO = GIOIAILOHEN.GADGNCCJGEO;
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		for (int i = 0; i < gADGNCCJGEO.Count; i++)
		{
			dictionary.set_Item(gADGNCCJGEO.get_Item(i).JKBFIAPPDKF.IHCHOJFOAAJ, i);
		}
		List<IFJCCKIFPHC> kDLGHKPDNJI = GIOIAILOHEN.KDLGHKPDNJI;
		kDLGHKPDNJI?.Sort((IFJCCKIFPHC left, IFJCCKIFPHC right) =>
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and Obj
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 88 (out-of-bounds)*/)
			{
				if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
				{
					if (/*Error near IL_000f: Stack underflow*/ != /*Error near IL_000f: Stack underflow*/)
					{
						goto IL_0032;
					}
					if ((int)/*Error near IL_0012: Stack underflow*/ >= 7)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0012: stloc 87 (out-of-bounds)*/;
					if (/*Error near IL_0016: Stack underflow*/ > /*Error near IL_0016: Stack underflow*/)
					{
						if (/*Error near IL_004b: Stack underflow*/ - /*Error near IL_004a: Stack underflow*/* /*Error near IL_004a: Stack underflow*/<= 2)
						{
							/*Error: Invalid branch target*/;
						}
						goto IL_004e;
					}
				}
				if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0018: stloc 87 (out-of-bounds)*/;
				if (/*Error near IL_001c: Stack underflow*/ == /*Error near IL_001c: Stack underflow*/)
				{
					/*OpCode not supported: DebugBreak*/;
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0020: Stack underflow*/) < Unsafe.As<IFJCCKIFPHC, UIntPtr>(ref right))
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0020: stloc 88 (out-of-bounds)*/;
					if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((/*Error near IL_0026: Stack underflow*/ & (/*Error near IL_0025: Stack underflow*/ % /*Error near IL_0025: Stack underflow*/)) <= /*Error near IL_0026: ldloc 49 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0032: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					goto IL_0032;
				}
			}
			else
			{
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003c: Stack underflow*/+ 324613917)
				{
					/*Error: Invalid branch target*/;
				}
				if ((/*Error near IL_0040: Stack underflow*/ & (/*Error near IL_003f: Stack underflow*/ % /*Error near IL_003f: Stack underflow*/)) <= /*Error near IL_0040: ldloc 49 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004c: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			goto IL_004e;
			IL_004e:
			if (/*Error near IL_0051: Stack underflow*/ <= /*Error near IL_004e: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error near IL_0052: Read out of bounds.*/;
			IL_0032:
			if (/*Error near IL_0034: Stack underflow*/ <= /*Error near IL_0034: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0037: Stack underflow*/ <= /*Error near IL_0034: ldloc 1 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003a: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_003a: stloc 88 (out-of-bounds)*/;
			if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((/*Error near IL_0040: Stack underflow*/ & (/*Error near IL_003f: Stack underflow*/ % /*Error near IL_003f: Stack underflow*/)) <= /*Error near IL_0040: ldloc 49 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_004c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004e: Stack underflow*/ <= /*Error near IL_004e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_004e;
		});
		for (int num = 0; num < kDLGHKPDNJI.Count; num++)
		{
			APCLOBJFFFJ aPCLOBJFFFJ = new APCLOBJFFFJ(UnityEngine.Object.Instantiate(KAJIADBBMCL.childItem, KAJIADBBMCL.transform));
			int jFDBEBMJNEE = num;
			if (dictionary.ContainsKey(kDLGHKPDNJI.get_Item(num).JKBFIAPPDKF.IHCHOJFOAAJ))
			{
				jFDBEBMJNEE = dictionary.get_Item(kDLGHKPDNJI.get_Item(num).JKBFIAPPDKF.IHCHOJFOAAJ);
			}
			aPCLOBJFFFJ.PKBKGFGNFBL(kDLGHKPDNJI.get_Item(num), jFDBEBMJNEE);
			JGDFAHDBPHK.Add(aPCLOBJFFFJ);
		}
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0002: Invalid comparison between Unknown and F4
			//IL_001e: Invalid comparison between Unknown and Obj
			if ((float)/*Error near IL_0004: Stack underflow*/ < *(float*)7)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0018: Stack underflow*/ <= /*Error near IL_0015: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0018: stloc 28 (out-of-bounds)*/;
			if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = ((object[])/*Error near IL_001e: Stack underflow*/)[7];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0020: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error: End of method reached without returning.*/;
		};
	}

	[CompilerGenerated]
	private unsafe void IJAEPBBINJO(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and F4
		//IL_001e: Invalid comparison between Unknown and Obj
		if ((float)/*Error near IL_0004: Stack underflow*/ < *(float*)7)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0015: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ <= /*Error near IL_0015: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0018: stloc 28 (out-of-bounds)*/;
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = ((object[])/*Error near IL_001e: Stack underflow*/)[7];
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0020: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (APCLOBJFFFJ item in JGDFAHDBPHK)
		{
			item.MHEEICBDOEE();
		}
		JGDFAHDBPHK.Clear();
		base.FALCDMCOLAO();
	}
}
