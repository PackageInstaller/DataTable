public static class FDNIPANIJEO
{
	public static string FCKAEJNJMPD(this GPHNGNDLJBD MBGNAOPMGKG)
	{
		string text = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.Command, "");
		if (string.IsNullOrEmpty(text))
		{
			if (!KAODDDFDFKN.LNKLGJANIII(MBGNAOPMGKG, MINCEENPJJJ.Arg1))
			{
				return "Character";
			}
			if (!KAODDDFDFKN.PJMDAGLIIHO(MBGNAOPMGKG))
			{
				return "Text";
			}
			return null;
		}
		if (OGOMLNGJDIA(text))
		{
			text = "ScenarioLabel";
		}
		return text;
	}

	public static bool OGOMLNGJDIA(string EFBNCCHMFCE)
	{
		//IL_0003: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if ((float)/*Error near IL_0005: Stack underflow*/ > ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (byte)/*Error near IL_000f: Stack underflow*/ != 0;
		}
		/*Error near IL_001d: Read out of bounds.*/;
	}

	public static string CEDHCJMBJNH(this GPHNGNDLJBD MBGNAOPMGKG, MINCEENPJJJ LOFOELMBDBM)
	{
		if (!MBGNAOPMGKG.OJGFGHDKFFL(LOFOELMBDBM, out var GCIJEDLMMLL))
		{
			ICGIBJMKKJL.HCACLDKOOCC("ParseScenarioLabel Error");
		}
		return GCIJEDLMMLL;
	}

	public static bool OJGFGHDKFFL(this GPHNGNDLJBD MBGNAOPMGKG, MINCEENPJJJ KFFMELLHHDB, out string GCIJEDLMMLL)
	{
		string text = KAODDDFDFKN.HILPMNCFCDD<string>(MBGNAOPMGKG, KFFMELLHHDB);
		if (!OGOMLNGJDIA(text))
		{
			GCIJEDLMMLL = text;
			return false;
		}
		if (text.Length >= 3 && text.get_Chars(1) == '*')
		{
			GCIJEDLMMLL = MBGNAOPMGKG.BHHDFGNPJGE.GOPLCJDKLKP + "*" + text.Substring(2);
		}
		else
		{
			GCIJEDLMMLL = text.Substring(1);
		}
		return true;
	}

	public static bool CCBDNILAFIC(this GPHNGNDLJBD MBGNAOPMGKG)
	{
		string text = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.Command, "");
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (text == "Comment")
		{
			return true;
		}
		if (text.Length >= 2 && text.get_Chars(0) == '/' && text.get_Chars(1) == '/')
		{
			return true;
		}
		return false;
	}
}
