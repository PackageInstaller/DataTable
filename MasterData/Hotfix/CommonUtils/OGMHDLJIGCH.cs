using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public static class OGMHDLJIGCH
{
	private static class GNFBBEPMDPM<T> where T : struct
	{
		[ThreadStatic]
		private static Dictionary<string, T?> GOFMGBOHNGO;

		public static bool FOAONKGEGFK(string NNMIBIDBDNI, out T IMBDBDFDNLH)
		{
			Dictionary<string, T?> dictionary = GOFMGBOHNGO;
			if (dictionary == null)
			{
				dictionary = (GOFMGBOHNGO = new Dictionary<string, T?>());
			}
			if (dictionary.TryGetValue(NNMIBIDBDNI, out var value))
			{
				if (value.HasValue)
				{
					IMBDBDFDNLH = value.Value;
					return true;
				}
				IMBDBDFDNLH = default;
				return false;
			}
			bool flag = Enum.TryParse<T>(NNMIBIDBDNI.OGDHPKOKGOO(), out IMBDBDFDNLH);
			dictionary.set_Item(NNMIBIDBDNI, flag ? new T?(IMBDBDFDNLH) : ((T?)null));
			return flag;
		}
	}

	public class PDLDPGJKMDJ
	{
		[CompilerGenerated]
		private string NBNJEDMLMBM__BackingField;

		public string MOFNCABNIKN
		{
			[CompilerGenerated]
			get
			{
				return NBNJEDMLMBM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NBNJEDMLMBM__BackingField = value;
			}
		}

		public PDLDPGJKMDJ()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		public static bool GOKKJMOGEDI(string ILNNHDBMNMF)
		{
			if (string.IsNullOrEmpty(ILNNHDBMNMF))
			{
				return false;
			}
			int num = ((ILNNHDBMNMF.get_Chars(0) == '+' || ILNNHDBMNMF.get_Chars(0) == '-') ? 1 : 0);
			if (num == ILNNHDBMNMF.Length)
			{
				return false;
			}
			for (int i = num; i < ILNNHDBMNMF.Length; i++)
			{
				if (ILNNHDBMNMF.get_Chars(i) < '0' || ILNNHDBMNMF.get_Chars(i) > '9')
				{
					return false;
				}
			}
			return true;
		}

		[SpecialName]
		public static short MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (short.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0;
		}

		[SpecialName]
		public static bool MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			return PDLDPGJKMDJ.MEKONCAOKFG(ACCGGGPIHAM) == 1;
		}

		[SpecialName]
		public static int MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (int.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0;
		}

		public void NDOOMPLEEBK(string FCMKJABEDAA)
		{
			MOFNCABNIKN = FCMKJABEDAA;
		}

		[SpecialName]
		public static ulong MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (ulong.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0uL;
		}

		[SpecialName]
		public static uint MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (uint.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0u;
		}

		public string JFEOEMLMMAB()
		{
			return "字段" + MOFNCABNIKN;
		}

		[SpecialName]
		public static ushort MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (ushort.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0;
		}

		[SpecialName]
		public static string MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			return ACCGGGPIHAM.MOFNCABNIKN;
		}

		private static void KFJLCHENEGE(string ILNNHDBMNMF)
		{
			if (GOKKJMOGEDI(ILNNHDBMNMF))
			{
				NKPCJIMOOLG.HCACLDKOOCC("ArgConvertor integer out of range: " + ILNNHDBMNMF);
			}
		}

		[SpecialName]
		public static byte MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (byte.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0;
		}

		[SpecialName]
		public static long MEKONCAOKFG(PDLDPGJKMDJ ACCGGGPIHAM)
		{
			if (long.TryParse(ACCGGGPIHAM.MOFNCABNIKN, out var result))
			{
				return result;
			}
			KFJLCHENEGE(ACCGGGPIHAM.MOFNCABNIKN);
			return 0L;
		}
	}

	[ThreadStatic]
	private static PDLDPGJKMDJ NFOENHOJLNM;

	public static void ADOPLMCLILI<T>(this IList<T> JPFCMHEDDEJ)
	{
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		for (int i = 0; i < JPFCMHEDDEJ.Count - 1; i++)
		{
			T x = JPFCMHEDDEJ.get_Item(i);
			for (int num = JPFCMHEDDEJ.Count - 1; num > i; num--)
			{
				if (equalityComparer.Equals(x, JPFCMHEDDEJ.get_Item(num)))
				{
					JPFCMHEDDEJ.RemoveAt(num);
				}
			}
		}
	}

	public static bool LBMBGMFECEM<T>(this string NNMIBIDBDNI, out T LCCMBHOPEGO) where T : struct
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsEnum)
		{
			throw new Exception($"Type : {typeFromHandle} not a EnumType review your code plz");
		}
		return GNFBBEPMDPM<T>.FOAONKGEGFK(NNMIBIDBDNI, out LCCMBHOPEGO);
	}

	public static T CDDOOMEOCPC<T>(this string NNMIBIDBDNI) where T : struct
	{
		Type typeFromHandle = typeof(T);
		if (int.TryParse(NNMIBIDBDNI, out var result))
		{
			return Unsafe.As<int, T>(ref result);
		}
		if (!typeFromHandle.IsEnum)
		{
			throw new Exception($"Type : {typeFromHandle} not a EnumType review your code plz");
		}
		if (GNFBBEPMDPM<T>.FOAONKGEGFK(NNMIBIDBDNI, out var IMBDBDFDNLH))
		{
			return IMBDBDFDNLH;
		}
		throw new Exception($"convert 2 enum {typeof(T)} failed, string enum is : {NNMIBIDBDNI}");
	}

	public static string OGDHPKOKGOO(this string EFBNCCHMFCE)
	{
		if (string.IsNullOrEmpty(EFBNCCHMFCE))
		{
			return EFBNCCHMFCE;
		}
		char[] array = new char[EFBNCCHMFCE.Length];
		bool flag = true;
		int length = 0;
		for (int i = 0; i < EFBNCCHMFCE.Length; i++)
		{
			char c = EFBNCCHMFCE.get_Chars(i);
			if (c == '/' || c == ' ' || c == '_' || c == '.')
			{
				flag = true;
				continue;
			}
			array[length++] = (flag ? char.ToUpperInvariant(c) : char.ToLowerInvariant(c));
			flag = false;
		}
		return new string(array, 0, length);
	}

	public static PDLDPGJKMDJ BBIDCLOJABF(this string NNMIBIDBDNI)
	{
		if (NFOENHOJLNM == null)
		{
			NFOENHOJLNM = new PDLDPGJKMDJ();
		}
		NFOENHOJLNM.NDOOMPLEEBK(NNMIBIDBDNI);
		return NFOENHOJLNM;
	}
}
