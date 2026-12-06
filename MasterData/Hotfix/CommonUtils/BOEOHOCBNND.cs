using System;
using System.Collections.Generic;

public static class BOEOHOCBNND
{
	[ThreadStatic]
	private static Stack<(int start, int end)> KLAPBPDELBA;

	public static void BMFMGKKPNFG<T>(List<T> JPFCMHEDDEJ, Comparison<T> LLBGNGJDNEP)
	{
		if (JPFCMHEDDEJ == null || LLBGNGJDNEP == null)
		{
			throw new ArgumentNullException();
		}
		KHEDGJIJGKE(JPFCMHEDDEJ, LLBGNGJDNEP);
	}

	private static void GPGPDIFGAPJ<T>(List<T> JPFCMHEDDEJ, int CONEILLICCH, int JCECOLIPJCB, Comparison<T> LLBGNGJDNEP)
	{
		for (int i = CONEILLICCH + 1; i <= JCECOLIPJCB; i++)
		{
			T val = JPFCMHEDDEJ.get_Item(i);
			int num = i - 1;
			while (num >= CONEILLICCH && LLBGNGJDNEP(JPFCMHEDDEJ.get_Item(num), val) > 0)
			{
				JPFCMHEDDEJ.set_Item(num + 1, JPFCMHEDDEJ.get_Item(num));
				num--;
			}
			JPFCMHEDDEJ.set_Item(num + 1, val);
		}
	}

	private static void KHEDGJIJGKE<T>(List<T> JPFCMHEDDEJ, Comparison<T> LLBGNGJDNEP)
	{
		KLAPBPDELBA = KLAPBPDELBA ?? new Stack<(int, int)>();
		KLAPBPDELBA.Clear();
		KLAPBPDELBA.Push((0, JPFCMHEDDEJ.Count - 1));
		while (KLAPBPDELBA.Count > 0)
		{
			var (num, num2) = KLAPBPDELBA.Pop();
			if (num >= num2)
			{
				continue;
			}
			if (num2 - num <= 16)
			{
				GPGPDIFGAPJ(JPFCMHEDDEJ, num, num2, LLBGNGJDNEP);
				continue;
			}
			int num3 = num + (num2 - num) / 2;
			int index2;
			List<T> list;
			int index;
			T val2;
			T val;
			T val3;
			if (LLBGNGJDNEP(JPFCMHEDDEJ.get_Item(num), JPFCMHEDDEJ.get_Item(num3)) > 0)
			{
				index = num;
				list = JPFCMHEDDEJ;
				index2 = num3;
				val = JPFCMHEDDEJ.get_Item(num3);
				val2 = JPFCMHEDDEJ.get_Item(num);
				JPFCMHEDDEJ.set_Item(index, val3 = val);
				list.set_Item(index2, val3 = val2);
			}
			if (LLBGNGJDNEP(JPFCMHEDDEJ.get_Item(num), JPFCMHEDDEJ.get_Item(num2)) > 0)
			{
				index2 = num;
				list = JPFCMHEDDEJ;
				index = num2;
				val2 = JPFCMHEDDEJ.get_Item(num2);
				val = JPFCMHEDDEJ.get_Item(num);
				JPFCMHEDDEJ.set_Item(index2, val3 = val2);
				list.set_Item(index, val3 = val);
			}
			if (LLBGNGJDNEP(JPFCMHEDDEJ.get_Item(num3), JPFCMHEDDEJ.get_Item(num2)) > 0)
			{
				index = num3;
				list = JPFCMHEDDEJ;
				index2 = num2;
				val = JPFCMHEDDEJ.get_Item(num2);
				val2 = JPFCMHEDDEJ.get_Item(num3);
				JPFCMHEDDEJ.set_Item(index, val3 = val);
				list.set_Item(index2, val3 = val2);
			}
			T y = JPFCMHEDDEJ.get_Item(num3);
			index2 = num3;
			list = JPFCMHEDDEJ;
			index = num2;
			val2 = JPFCMHEDDEJ.get_Item(num2);
			val = JPFCMHEDDEJ.get_Item(num3);
			JPFCMHEDDEJ.set_Item(index2, val3 = val2);
			list.set_Item(index, val3 = val);
			int num4 = num - 1;
			for (int i = num; i < num2; i++)
			{
				if (LLBGNGJDNEP(JPFCMHEDDEJ.get_Item(i), y) <= 0)
				{
					num4++;
					index = num4;
					list = JPFCMHEDDEJ;
					index2 = i;
					val = JPFCMHEDDEJ.get_Item(i);
					val2 = JPFCMHEDDEJ.get_Item(num4);
					JPFCMHEDDEJ.set_Item(index, val3 = val);
					list.set_Item(index2, val3 = val2);
				}
			}
			index2 = num4 + 1;
			list = JPFCMHEDDEJ;
			index = num2;
			val2 = JPFCMHEDDEJ.get_Item(num2);
			val = JPFCMHEDDEJ.get_Item(num4 + 1);
			JPFCMHEDDEJ.set_Item(index2, val3 = val2);
			list.set_Item(index, val3 = val);
			num4++;
			if (num4 - num < num2 - num4)
			{
				KLAPBPDELBA.Push((num4 + 1, num2));
				KLAPBPDELBA.Push((num, num4 - 1));
			}
			else
			{
				KLAPBPDELBA.Push((num, num4 - 1));
				KLAPBPDELBA.Push((num4 + 1, num2));
			}
		}
	}
}
