using System;
using System.Collections.Generic;

public static class JNFIGCKNDKP
{
	private static Dictionary<Type, bool> GAKPIFJKCLO = new Dictionary<Type, bool>();

	private static Type[] KHELMHAPEBM = new Type[8]
	{
		typeof(int),
		typeof(uint),
		typeof(long),
		typeof(bool),
		typeof(byte),
		typeof(float),
		typeof(double),
		typeof(short)
	};

	public static bool MECLEDEDMPC(this Type PAPJDGEPNMB)
	{
		for (int i = 0; i < KHELMHAPEBM.Length; i++)
		{
			if (KHELMHAPEBM[i] == PAPJDGEPNMB)
			{
				return true;
			}
		}
		if (!GAKPIFJKCLO.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = PAPJDGEPNMB.IsValueType;
			GAKPIFJKCLO.set_Item(PAPJDGEPNMB, value);
		}
		return value;
	}
}
