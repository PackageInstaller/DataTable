using System;
using System.Collections.Generic;
using UnityEngine;

public class BBHMDCAMHIJ
{
	private static Dictionary<uint, List<Tuple<uint, uint, uint>>> KBBAKMGPGEM = new Dictionary<uint, List<Tuple<uint, uint, uint>>>();

	public static Tuple<uint, uint, uint> LONNIGPOFDL(CAFIHAANNGN KBAKKPNEIKO, uint BJCIDJFDBED)
	{
		if (KBAKKPNEIKO == null)
		{
			return null;
		}
		if (KBBAKMGPGEM.TryGetValue(KBAKKPNEIKO.HPICMCINAHB, out var value))
		{
			foreach (Tuple<uint, uint, uint> item4 in value)
			{
				if (item4.Item1 == BJCIDJFDBED)
				{
					return item4;
				}
			}
			return null;
		}
		string[] array = KBAKKPNEIKO.POMDFPFOHMK.Replace(";", string.Empty).Split(FOLNGIKNDAM.DLOCGCPIOLD);
		List<Tuple<uint, uint, uint>> list = new List<Tuple<uint, uint, uint>>();
		Tuple<uint, uint, uint> result = null;
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array3 = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					uint num = Convert.ToUInt32(array3[0]);
					uint item = Convert.ToUInt32(array3[0]);
					uint item2 = Convert.ToUInt32(array3[1]);
					uint item3 = Convert.ToUInt32(array3[2]);
					Tuple<uint, uint, uint> tuple = new Tuple<uint, uint, uint>(item, item2, item3);
					if (num == BJCIDJFDBED)
					{
						result = tuple;
					}
					list.Add(tuple);
				}
			}
			catch (Exception)
			{
				Debug.LogError(" 配置错粗");
			}
		}
		KBBAKMGPGEM.Add(KBAKKPNEIKO.HPICMCINAHB, list);
		return result;
	}

	public BBHMDCAMHIJ()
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

	public static void GCOIBHGFMOC()
	{
		KBBAKMGPGEM.Clear();
	}

	public static Tuple<uint, uint, uint> COEAHEMCBCP(CAFIHAANNGN KBAKKPNEIKO)
	{
		if (KBBAKMGPGEM.TryGetValue(KBAKKPNEIKO.HPICMCINAHB, out var value))
		{
			if (value.Count > 0)
			{
				return value.get_Item(value.Count - 1);
			}
		}
		else
		{
			string[] array = KBAKKPNEIKO.POMDFPFOHMK.Replace(";", string.Empty).Split(FOLNGIKNDAM.DLOCGCPIOLD);
			List<Tuple<uint, uint, uint>> list = new List<Tuple<uint, uint, uint>>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array3 = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					uint item = Convert.ToUInt32(array3[0]);
					uint item2 = Convert.ToUInt32(array3[1]);
					uint item3 = Convert.ToUInt32(array3[2]);
					Tuple<uint, uint, uint> item4 = new Tuple<uint, uint, uint>(item, item2, item3);
					list.Add(item4);
				}
			}
			KBBAKMGPGEM.Add(KBAKKPNEIKO.HPICMCINAHB, list);
			if (list.Count > 0)
			{
				return value.get_Item(value.Count - 1);
			}
		}
		return null;
	}
}
