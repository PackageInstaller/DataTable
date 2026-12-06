using System;
using System.Text;
using System.Threading;

public class ANEJHEJJLBM
{
	private static readonly ThreadLocal<StringBuilder> IAFJAMBKHOI = new ThreadLocal<StringBuilder>(() => new StringBuilder(1024));

	public static string HKJKAEANGEH(Type PAPJDGEPNMB, string LOFOELMBDBM)
	{
		if (PAPJDGEPNMB == null)
		{
			throw new ArgumentException("type");
		}
		string fullName = PAPJDGEPNMB.FullName;
		if (!string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return MHNDHHHNDFB("{0}.{1}", fullName, LOFOELMBDBM);
		}
		return fullName;
	}

	public ANEJHEJJLBM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static string MHNDHHHNDFB(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		IAFJAMBKHOI.Value.Length = 0;
		IAFJAMBKHOI.Value.AppendFormat(BBKGLKJHKAJ, FJOHFBDLKDH);
		return IAFJAMBKHOI.ToString();
	}

	public static string HKJKAEANGEH<T>(string LOFOELMBDBM)
	{
		return HKJKAEANGEH(typeof(T), LOFOELMBDBM);
	}
}
