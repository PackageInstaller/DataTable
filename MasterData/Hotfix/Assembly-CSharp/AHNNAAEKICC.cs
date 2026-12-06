using System.Collections.Generic;

public static class AHNNAAEKICC
{
	public static object BDCJABPHONE(this Dictionary<KGCNKMIJKON, object> BLBAOLKJKLI, KGCNKMIJKON PAPJDGEPNMB)
	{
		if (BLBAOLKJKLI != null && BLBAOLKJKLI.ContainsKey(PAPJDGEPNMB))
		{
			return BLBAOLKJKLI.get_Item(PAPJDGEPNMB);
		}
		return null;
	}

	public static int MMPJNFPPMGJ(this Dictionary<KGCNKMIJKON, object> BLBAOLKJKLI, KGCNKMIJKON PAPJDGEPNMB)
	{
		object obj = BLBAOLKJKLI.BDCJABPHONE(PAPJDGEPNMB);
		if (obj != null)
		{
			return int.Parse(obj.ToString());
		}
		return 0;
	}
}
