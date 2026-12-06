using System.Collections.Generic;

public class JCEKMGPHHEN<T> where T : new()
{
	public static List<T> HGMDDOOFKFH = new List<T>();

	public static T GMBACJEEACH()
	{
		if (HGMDDOOFKFH.Count == 0)
		{
			return new T();
		}
		T result = HGMDDOOFKFH.get_Item(HGMDDOOFKFH.Count - 1);
		HGMDDOOFKFH.RemoveAt(HGMDDOOFKFH.Count - 1);
		return result;
	}

	public JCEKMGPHHEN()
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

	public static void NBFPIDFMGGD(List<T> JPFCMHEDDEJ)
	{
		HGMDDOOFKFH.AddRange(JPFCMHEDDEJ);
		JPFCMHEDDEJ.Clear();
	}

	public static void GBCNPCHKCBF(T GIANBBJADPH)
	{
		HGMDDOOFKFH.Add(GIANBBJADPH);
	}
}
