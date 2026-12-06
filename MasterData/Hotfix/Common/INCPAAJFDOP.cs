using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GF2.FixedMath;

public class INCPAAJFDOP
{
	public delegate object DEGCKMJEPLG(object BPNAMLNEDMJ, string IMBDBDFDNLH, char AOIBBJCJIFG = ',');

	public delegate string MBOBJAOBHCK(object BPNAMLNEDMJ, char AOIBBJCJIFG = ',');

	private static IDictionary<Type, DEGCKMJEPLG> BJGHMFOFLBL;

	private static IDictionary<Type, DEGCKMJEPLG> LIJPFIDOPOM;

	private static IDictionary<Type, IList<KeyValuePair<IMPBNENJNEI, FieldInfo>>> ALICFGDECAA;

	private static IDictionary<Type, MCJLECHBOOB> EPFICHKAONB;

	private static IDictionary<Type, MBOBJAOBHCK> LCOIFPCLOJA;

	private static bool[] IKJFCJHAGBI;

	private static void MCJIKJFDIIN(object IEELGIJIDAL, string[] JDHENPMAECB, Type PAPJDGEPNMB)
	{
		IList<KeyValuePair<IMPBNENJNEI, FieldInfo>> list = KHIKHGLLNNA(PAPJDGEPNMB);
		int count = list.Count;
		PCOPPNECEDJ(count);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (num > JDHENPMAECB.Length)
			{
				break;
			}
			FieldInfo value = list.get_Item(i).Value;
			IMPBNENJNEI key = list.get_Item(i).Key;
			int bEGGJMADLDC = list.get_Item(i).Key.BEGGJMADLDC;
			if (bEGGJMADLDC <= JDHENPMAECB.Length && !IKJFCJHAGBI[i])
			{
				string iMBDBDFDNLH = JDHENPMAECB[bEGGJMADLDC];
				MEEPENMNMBE(IEELGIJIDAL, value, iMBDBDFDNLH, key.IGMPICKPFEM);
				num++;
				IKJFCJHAGBI[i] = true;
			}
		}
	}

	private static MCJLECHBOOB PENGPAHBKFI(Type PAPJDGEPNMB)
	{
		if (!EPFICHKAONB.TryGetValue(PAPJDGEPNMB, out var value))
		{
			value = PAPJDGEPNMB.GetCustomAttributes(typeof(MCJLECHBOOB), inherit: true).FirstOrDefault() as MCJLECHBOOB;
			EPFICHKAONB.set_Item(PAPJDGEPNMB, value);
		}
		return value;
	}

	public static bool MCJIKJFDIIN(object IEELGIJIDAL, string BLBAOLKJKLI, char CAEFKJLJIJH = ':')
	{
		if (IEELGIJIDAL == null || string.IsNullOrEmpty(BLBAOLKJKLI))
		{
			return false;
		}
		Type type = IEELGIJIDAL.GetType();
		char c = PENGPAHBKFI(type)?.IGMPICKPFEM ?? CAEFKJLJIJH;
		string[] jDHENPMAECB = BLBAOLKJKLI.Split(c);
		MCJIKJFDIIN(IEELGIJIDAL, jDHENPMAECB, type);
		return true;
	}

	static INCPAAJFDOP()
	{
		IKJFCJHAGBI = new bool[20];
		BJGHMFOFLBL = new Dictionary<Type, DEGCKMJEPLG>();
		LCOIFPCLOJA = new Dictionary<Type, MBOBJAOBHCK>();
		LIJPFIDOPOM = new Dictionary<Type, DEGCKMJEPLG>();
		ALICFGDECAA = new Dictionary<Type, IList<KeyValuePair<IMPBNENJNEI, FieldInfo>>>();
		EPFICHKAONB = new Dictionary<Type, MCJLECHBOOB>();
		BOFAPBFOOOH();
		CGBDBJPGFDI();
	}

	public static bool MCJIKJFDIIN(object IEELGIJIDAL, string[] MPHDDMCCFNN)
	{
		if (IEELGIJIDAL == null || MPHDDMCCFNN == null || MPHDDMCCFNN.Length == 0)
		{
			return false;
		}
		Type type = IEELGIJIDAL.GetType();
		MCJIKJFDIIN(IEELGIJIDAL, MPHDDMCCFNN, type);
		return true;
	}

	private static void PCOPPNECEDJ(int NNCCABNHDEN)
	{
		if (NNCCABNHDEN > IKJFCJHAGBI.Length)
		{
			IKJFCJHAGBI = new bool[NNCCABNHDEN];
		}
		int num = IKJFCJHAGBI.Length;
		for (int i = 0; i < num; i++)
		{
			IKJFCJHAGBI[i] = false;
		}
	}

	private static IList<KeyValuePair<IMPBNENJNEI, FieldInfo>> KHIKHGLLNNA(Type PAPJDGEPNMB)
	{
		if (!ALICFGDECAA.ContainsKey(PAPJDGEPNMB))
		{
			ALICFGDECAA.set_Item(PAPJDGEPNMB, (IList<KeyValuePair<IMPBNENJNEI, FieldInfo>>)new List<KeyValuePair<IMPBNENJNEI, FieldInfo>>());
			List<FieldInfo> list = (from field in PAPJDGEPNMB.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
				where field.IsDefined(typeof(IMPBNENJNEI), inherit: true)
				select field).ToList();
			int num = Enumerable.Count(list);
			for (int num2 = 0; num2 < num; num2++)
			{
				FieldInfo fieldInfo = list.get_Item(num2);
				IMPBNENJNEI iMPBNENJNEI = fieldInfo.GetCustomAttributes(typeof(IMPBNENJNEI), inherit: false).FirstOrDefault() as IMPBNENJNEI;
				_ = iMPBNENJNEI.BEGGJMADLDC;
				ALICFGDECAA.get_Item(PAPJDGEPNMB).Add(new KeyValuePair<IMPBNENJNEI, FieldInfo>(iMPBNENJNEI, fieldInfo));
			}
		}
		return ALICFGDECAA.get_Item(PAPJDGEPNMB);
	}

	private static void BOFAPBFOOOH()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public static void MNPGGLJHGHF<T>(DEGCKMJEPLG DPGLHDBHOEK)
	{
		MNPGGLJHGHF(typeof(T), DPGLHDBHOEK);
	}

	public INCPAAJFDOP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	private static void CGBDBJPGFDI()
	{
		BJGHMFOFLBL.set_Item(typeof(int), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.BGEHJPHGIKO()));
		BJGHMFOFLBL.set_Item(typeof(long), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.AAFLHNFCGGB()));
		BJGHMFOFLBL.set_Item(typeof(bool), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.EHIHNJMAGPN()));
		BJGHMFOFLBL.set_Item(typeof(string), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value));
		BJGHMFOFLBL.set_Item(typeof(float), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.PEJFEFKAJNC()));
		BJGHMFOFLBL.set_Item(typeof(uint), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.KBPCOLMMOPB()));
		BJGHMFOFLBL.set_Item(typeof(ulong), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.LKCGGLIAAHO()));
		BJGHMFOFLBL.set_Item(typeof(fix64), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.IGBABKOKKKD()));
		BJGHMFOFLBL.set_Item(typeof(fixV3), (DEGCKMJEPLG)((object obj, string value, char splitSymbol) => value.CIGJEDMOMGH()));
	}

	private static object MEEPENMNMBE(object BPNAMLNEDMJ, FieldInfo DOIGCMCAHHE, string IMBDBDFDNLH, char HBIKELOAAAK = ':')
	{
		Type fieldType = DOIGCMCAHHE.FieldType;
		if (LIJPFIDOPOM.ContainsKey(fieldType) && LIJPFIDOPOM.get_Item(fieldType) != null)
		{
			DOIGCMCAHHE.SetValue(BPNAMLNEDMJ, LIJPFIDOPOM.get_Item(fieldType)(BPNAMLNEDMJ, IMBDBDFDNLH, HBIKELOAAAK));
		}
		else if (BJGHMFOFLBL.ContainsKey(fieldType) && BJGHMFOFLBL.get_Item(fieldType) != null)
		{
			DOIGCMCAHHE.SetValue(BPNAMLNEDMJ, BJGHMFOFLBL.get_Item(fieldType)(BPNAMLNEDMJ, IMBDBDFDNLH, HBIKELOAAAK));
		}
		else if (fieldType.IsEnum)
		{
			try
			{
				int num = Convert.ToInt32((Enum)Enum.Parse(DOIGCMCAHHE.FieldType, IMBDBDFDNLH));
				DOIGCMCAHHE.SetValue(BPNAMLNEDMJ, num);
				return num;
			}
			catch (Exception)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"[B_LOG]Not Support Type. [Enum] Name:[{DOIGCMCAHHE.Name}] Type:[{fieldType}]");
			}
		}
		else
		{
			if (fieldType != null && fieldType.IsArray)
			{
				Type elementType = fieldType.GetElementType();
				char c = HBIKELOAAAK;
				string[] array = IMBDBDFDNLH.Split(c);
				Array array2 = Array.CreateInstance(elementType, array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					if (elementType == typeof(string))
					{
						array2.SetValue(array[i], i);
						continue;
					}
					if (elementType.IsEnum)
					{
						int num2 = Convert.ToInt32((Enum)Enum.Parse(DOIGCMCAHHE.FieldType, array[i]));
						array2.SetValue(num2, i);
						continue;
					}
					object bPNAMLNEDMJ = Activator.CreateInstance(elementType);
					if (BJGHMFOFLBL.TryGetValue(elementType, out var value) && value != null)
					{
						bPNAMLNEDMJ = value(bPNAMLNEDMJ, array[i]);
						array2.SetValue(bPNAMLNEDMJ, i);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC($"[B_LOG]Not Support Type. Name:[{DOIGCMCAHHE.Name}] Type:[{fieldType}] elementType:[{elementType}]");
					}
				}
				DOIGCMCAHHE.SetValue(BPNAMLNEDMJ, array2);
				return array2;
			}
			if (fieldType != null && fieldType.GetInterface("System.Collections.IList") != null)
			{
				Type type = fieldType.GetGenericArguments()[0];
				IMPBNENJNEI obj = DOIGCMCAHHE.GetCustomAttributes(typeof(IMPBNENJNEI), inherit: false).FirstOrDefault() as IMPBNENJNEI;
				IList list = null;
				char iGMPICKPFEM = obj.IGMPICKPFEM;
				string[] array3 = IMBDBDFDNLH.Split(iGMPICKPFEM);
				list = (IList)Activator.CreateInstance(fieldType);
				string[] array4 = array3;
				foreach (string text in array4)
				{
					if (type == typeof(string))
					{
						list.Add(text);
						continue;
					}
					if (type.IsEnum)
					{
						int num3 = Convert.ToInt32((Enum)Enum.Parse(DOIGCMCAHHE.FieldType, text));
						list.Add(num3);
						continue;
					}
					object obj2 = Activator.CreateInstance(type);
					if (BJGHMFOFLBL.TryGetValue(type, out var value2) && value2 != null)
					{
						obj2 = value2(obj2, text);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC($"[B_LOG]Not Support Type. Name:[{DOIGCMCAHHE.Name}] Type:[{fieldType}]");
					}
					try
					{
						list.Add(obj2);
					}
					catch
					{
					}
				}
				DOIGCMCAHHE.SetValue(BPNAMLNEDMJ, list);
				return list;
			}
			NKPCJIMOOLG.HCACLDKOOCC($"[B_LOG]Not Support Type. Name:[{DOIGCMCAHHE.Name}] Type:[{fieldType}]");
		}
		return null;
	}

	public static void KMBBFKBNJAM(Type PAPJDGEPNMB)
	{
		if (LIJPFIDOPOM.ContainsKey(PAPJDGEPNMB))
		{
			LIJPFIDOPOM.Remove(PAPJDGEPNMB);
		}
	}

	public static void MNPGGLJHGHF(Type PAPJDGEPNMB, DEGCKMJEPLG DPGLHDBHOEK)
	{
		LIJPFIDOPOM.set_Item(PAPJDGEPNMB, DPGLHDBHOEK);
	}
}
