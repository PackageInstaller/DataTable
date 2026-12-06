using System;
using System.Collections.Generic;
using System.Reflection;
using XLuaBase;

internal class OFHNDDCDCBL
{
	internal delegate bool NGHCCEGKJEC(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, object BPNAMLNEDMJ, int JFDBEBMJNEE);

	internal delegate bool ACBKJLJDKPN(Type PAPJDGEPNMB, IntPtr KAMIBMCMPJA, BOBHLFMFMNG AMAAGLKOCEL, object BPNAMLNEDMJ, int DAGEPNKOHOH, int GLHDKJJPPAO);

	internal static volatile NGHCCEGKJEC PMBALEGBJBL = null;

	internal static volatile ACBKJLJDKPN MMCPKPHAKFE = null;

	internal static volatile OJGKPBGMKKC PNINNEGPDHM = new OJGKPBGMKKC();

	internal static volatile int MFGJCEJJJIE = -10000;

	internal static volatile Dictionary<string, string> LPLHBNAEFCO = new Dictionary<string, string>
	{
		{ "op_Addition", "__add" },
		{ "op_Subtraction", "__sub" },
		{ "op_Multiply", "__mul" },
		{ "op_Division", "__div" },
		{ "op_Equality", "__eq" },
		{ "op_UnaryNegation", "__unm" },
		{ "op_LessThan", "__lt" },
		{ "op_LessThanOrEqual", "__le" },
		{ "op_Modulus", "__mod" },
		{ "op_BitwiseAnd", "__band" },
		{ "op_BitwiseOr", "__bor" },
		{ "op_ExclusiveOr", "__bxor" },
		{ "op_OnesComplement", "__bnot" },
		{ "op_LeftShift", "__shl" },
		{ "op_RightShift", "__shr" }
	};

	internal static volatile Dictionary<Type, IEnumerable<MethodInfo>> NHKINGKHGLE = null;

	internal static volatile lua_CSFunction HLBCOPKNPMO = MHOBKLFLMNE.ODDLIICDIDL;

	public OFHNDDCDCBL()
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
}
