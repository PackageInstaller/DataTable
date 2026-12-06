using System;
using System.Collections.Generic;
using System.ComponentModel;

public class CMGGOFEDIIJ<T> where T : Enum
{
	private static readonly Dictionary<T, string> LCLGAIOEOFM = new Dictionary<T, string>(32);

	public CMGGOFEDIIJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static string AOGICOKKCMM(T EAOPJFCIMPM)
	{
		if (LCLGAIOEOFM.TryGetValue(EAOPJFCIMPM, out var value))
		{
			return value;
		}
		if (EAOPJFCIMPM.GetType().GetField(EAOPJFCIMPM.ToString())?.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false) is DescriptionAttribute[] array && array.Length != 0)
		{
			value = array[0].Description;
		}
		value = value ?? EAOPJFCIMPM.ToString();
		LCLGAIOEOFM.Add(EAOPJFCIMPM, value);
		return value;
	}
}
