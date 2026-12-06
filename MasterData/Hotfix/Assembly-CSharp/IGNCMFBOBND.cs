using System.Collections.Generic;

public static class IGNCMFBOBND
{
	public static T OEAKDHDOBMI<T>(this List<T> JPFCMHEDDEJ)
	{
		T result = default;
		int num = JPFCMHEDDEJ.Count - 1;
		if (num >= 0)
		{
			result = JPFCMHEDDEJ.get_Item(num);
			JPFCMHEDDEJ.RemoveAt(num);
			return result;
		}
		return result;
	}
}
