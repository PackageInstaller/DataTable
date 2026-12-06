using System.Collections.Generic;

public class CDPOCEPJBCC
{
	public static List<object> KPFCCNAAIII;

	public static Dictionary<object, int> AAKGAJGOHFD;

	public static int KHPFIOEFFEP(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return 0;
		}
		int value = -1;
		if (AAKGAJGOHFD.TryGetValue(BPNAMLNEDMJ, out value))
		{
			return value;
		}
		value = KPFCCNAAIII.Count;
		KPFCCNAAIII.Add(BPNAMLNEDMJ);
		AAKGAJGOHFD.set_Item(BPNAMLNEDMJ, value);
		return value;
	}

	public static void KGMHJINBNED()
	{
		KPFCCNAAIII.Clear();
		AAKGAJGOHFD.Clear();
		KPFCCNAAIII.Add(null);
	}

	static CDPOCEPJBCC()
	{
		KPFCCNAAIII = new List<object>();
		AAKGAJGOHFD = new Dictionary<object, int>();
		KGMHJINBNED();
	}

	public CDPOCEPJBCC()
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

	public static object FFIDBACBGBP(int GLDGLGAHGKL)
	{
		if (GLDGLGAHGKL >= 0 && GLDGLGAHGKL < KPFCCNAAIII.Count)
		{
			return KPFCCNAAIII.get_Item(GLDGLGAHGKL);
		}
		return null;
	}
}
