using System;
using System.Collections.Generic;
using System.Reflection;

public static class CKHCGPJOLFB
{
	private static Dictionary<Type, FlagsAttribute> LNIDJHECFHD = new Dictionary<Type, FlagsAttribute>();

	public static int BJBJNGEPBIG<T>(this int JKDPOBFJOMH, T JJHIEGJDPCP) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return -1;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		return JKDPOBFJOMH | num;
	}

	public static bool IFJABGMAMOB<T>(this T JJHIEGJDPCP, T JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return false;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		int num2 = Convert.ToInt32(JKDPOBFJOMH);
		return (num & num2) != 0;
	}

	public static bool IFJABGMAMOB<T>(this int JJHIEGJDPCP, T JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JKDPOBFJOMH))
		{
			return false;
		}
		return (Convert.ToInt32(JKDPOBFJOMH) & JJHIEGJDPCP) != 0;
	}

	public static int BJBJNGEPBIG<T>(this T JJHIEGJDPCP, T JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return -1;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		return Convert.ToInt32(JKDPOBFJOMH) | num;
	}

	public static int PNLHGNNKLEH<T>(this int JJHIEGJDPCP, T JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JKDPOBFJOMH))
		{
			return -1;
		}
		int num = Convert.ToInt32(JKDPOBFJOMH);
		return JJHIEGJDPCP & num;
	}

	public static int BJBJNGEPBIG<T>(this T JJHIEGJDPCP, int JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return -1;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		return JKDPOBFJOMH | num;
	}

	public static int PNLHGNNKLEH<T>(this T JJHIEGJDPCP, int JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return -1;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		return JKDPOBFJOMH & num;
	}

	private static bool IJPBNGKKNBN<T>(T JJHIEGJDPCP) where T : Enum
	{
		if (!LNIDJHECFHD.TryGetValue(typeof(T), out var value))
		{
			value = JJHIEGJDPCP.GetType().GetCustomAttribute<FlagsAttribute>();
			if (value == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("Error: Compare targets were not attach [Flags] attribute, Plz attach first");
				return false;
			}
			LNIDJHECFHD.Add(typeof(T), value);
		}
		return true;
	}

	public static bool IFJABGMAMOB<T>(this T JJHIEGJDPCP, int JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return false;
		}
		return (Convert.ToInt32(JJHIEGJDPCP) & JKDPOBFJOMH) != 0;
	}

	public static int PNLHGNNKLEH<T>(this T JJHIEGJDPCP, T JKDPOBFJOMH) where T : Enum
	{
		if (!IJPBNGKKNBN(JJHIEGJDPCP))
		{
			return -1;
		}
		int num = Convert.ToInt32(JJHIEGJDPCP);
		return Convert.ToInt32(JKDPOBFJOMH) & num;
	}
}
