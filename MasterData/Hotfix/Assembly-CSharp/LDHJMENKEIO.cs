using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static class LDHJMENKEIO
{
	private struct KPLIGKGPFOO
	{
		public IntPtr BHMHGAJMIDD;

		public IntPtr KFKEFDPBKBO;
	}

	[CompilerGenerated]
	private static List<KPLIGKGPFOO> CMNHENBPMGH__BackingField;

	private static List<KPLIGKGPFOO> LNBJINGOBBK
	{
		[CompilerGenerated]
		get
		{
			return CMNHENBPMGH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CMNHENBPMGH__BackingField = value;
		}
	}

	private static bool ACELHNDIOOC
	{
		get
		{
			if (LNBJINGOBBK != null)
			{
				return LNBJINGOBBK.Count > 0;
			}
			return false;
		}
	}

	public static void NFAHFFNLBGI(IntPtr GIJLMKJHGBB)
	{
		if (!ACELHNDIOOC)
		{
			return;
		}
		for (int i = 0; i < LNBJINGOBBK.Count; i++)
		{
			if (!(LNBJINGOBBK.get_Item(i).KFKEFDPBKBO != GIJLMKJHGBB))
			{
				Marshal.FreeHGlobal(LNBJINGOBBK.get_Item(i).BHMHGAJMIDD);
				LNBJINGOBBK.RemoveAt(i);
				break;
			}
		}
	}

	public static void KKOFLOEDLCF(byte[] IMJEPJKHLDA, IntPtr DCPJCKFKKAP)
	{
		Marshal.Copy(IMJEPJKHLDA, 0, DCPJCKFKKAP, IMJEPJKHLDA.Length);
	}

	public static IntPtr OJKCKCMPBDL(int MICLJJNHJEA, int AFFHHDKCOLM)
	{
		if (LNBJINGOBBK == null)
		{
			LNBJINGOBBK = new List<KPLIGKGPFOO>();
		}
		IntPtr intPtr = Marshal.AllocHGlobal(MICLJJNHJEA + AFFHHDKCOLM);
		long num = intPtr.ToInt64() & (AFFHHDKCOLM - 1);
		IntPtr intPtr2 = ((num != 0L) ? new IntPtr(intPtr.ToInt64() + AFFHHDKCOLM - num) : intPtr);
		LNBJINGOBBK.Add(new KPLIGKGPFOO
		{
			BHMHGAJMIDD = intPtr,
			KFKEFDPBKBO = intPtr2
		});
		return intPtr2;
	}
}
