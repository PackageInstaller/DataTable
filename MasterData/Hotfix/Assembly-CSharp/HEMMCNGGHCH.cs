using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HEMMCNGGHCH
{
	[CompilerGenerated]
	private sealed class DMEHONDHAPC
	{
		public Action<string, string> func1;

		public Action<string, string> func2;

		internal void PIDBCNCINCD(string condition, string stackTrace, LogType type)
		{
			if (FAMPJEBCJJJ(type))
			{
				func1?.Invoke(condition, stackTrace);
			}
			else
			{
				func2?.Invoke(condition, stackTrace);
			}
		}

		public DMEHONDHAPC()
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

	private static Application.LogCallback EHMBALBAIBB;

	public HEMMCNGGHCH()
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

	public static void APBNOPOMBLJ()
	{
		if (EHMBALBAIBB != null)
		{
			Application.logMessageReceived -= EHMBALBAIBB;
		}
	}

	public static string JCNEEEEHPJA()
	{
		return DateTime.Now.ToString();
	}

	public static Application.LogCallback PBOABAMAOFD(Action<string, string> AIGFACIOAEL, Action<string, string> FIMMMCCFJFN)
	{
		DMEHONDHAPC dMEHONDHAPC = new DMEHONDHAPC();
		dMEHONDHAPC.func1 = AIGFACIOAEL;
		dMEHONDHAPC.func2 = FIMMMCCFJFN;
		EHMBALBAIBB = (string condition, string stackTrace, LogType type) =>
		{
			if (FAMPJEBCJJJ(type))
			{
				dMEHONDHAPC.func1?.Invoke(condition, stackTrace);
			}
			else
			{
				dMEHONDHAPC.func2?.Invoke(condition, stackTrace);
			}
		};
		Application.logMessageReceived += EHMBALBAIBB;
		return EHMBALBAIBB;
	}

	public static bool FAMPJEBCJJJ(LogType GIANBBJADPH)
	{
		if (GIANBBJADPH == LogType.Error || GIANBBJADPH == LogType.Exception || GIANBBJADPH == LogType.Assert)
		{
			return true;
		}
		return false;
	}
}
