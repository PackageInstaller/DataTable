using System.Collections.Generic;

public static class IOFIJNHKNEJ
{
	public static void BPHECINOEEH<T>(this Stack<T> KLAPBPDELBA, T OIAPNLFMIFI) where T : class
	{
		if (!KLAPBPDELBA.Contains(OIAPNLFMIFI))
		{
			return;
		}
		List<T> list = new List<T>();
		int count = KLAPBPDELBA.Count;
		for (int i = 0; i < count; i++)
		{
			T val = KLAPBPDELBA.Pop();
			if (val != OIAPNLFMIFI)
			{
				list.Add(val);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			KLAPBPDELBA.Push(list.get_Item(j));
		}
	}
}
