using System.Collections.Generic;

public static class NPEKNFFHIEK
{
	public static bool GGGBDIJMKJM(this List<GJPCONOGLHH> LPAGBDHPLJP, out GJPCONOGLHH IEELGIJIDAL)
	{
		if (LPAGBDHPLJP == null)
		{
			IEELGIJIDAL = default;
			return true;
		}
		foreach (GJPCONOGLHH item in LPAGBDHPLJP)
		{
			if (!item.GGGBDIJMKJM())
			{
				IEELGIJIDAL = item;
				return false;
			}
		}
		IEELGIJIDAL = default;
		return true;
	}
}
