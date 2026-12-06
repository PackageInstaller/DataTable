using System;
using System.Reflection;
using System.Runtime.CompilerServices;

public class EMLMLEBKBKL
{
	[CompilerGenerated]
	private static AppDomain FFMDKKADJDH__BackingField;

	[CompilerGenerated]
	private static Assembly CMONNBDNFHM__BackingField;

	public static AppDomain KGLLAFCFAAL
	{
		[CompilerGenerated]
		get
		{
			return FFMDKKADJDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFMDKKADJDH__BackingField = value;
		}
	}

	public static Assembly PCJPFNDJAMD
	{
		[CompilerGenerated]
		get
		{
			return CMONNBDNFHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMONNBDNFHM__BackingField = value;
		}
	}

	public EMLMLEBKBKL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static void NPDMGKJOMDO()
	{
		KGLLAFCFAAL = AppDomain.CurrentDomain;
		PCJPFNDJAMD = Assembly.GetExecutingAssembly();
		Type[] exportedTypes = PCJPFNDJAMD.GetExportedTypes();
		for (int i = 0; i < exportedTypes.Length; i++)
		{
			MethodInfo[] methods = exportedTypes[i].GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.GetCustomAttribute<NKFBBPGJLCA>() != null && methodInfo.GetParameters().Length == 0)
				{
					methodInfo.Invoke(null, null);
				}
			}
		}
	}
}
