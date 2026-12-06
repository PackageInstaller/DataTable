using Common.Debug;

public class NKPCJIMOOLG
{
	private static ILogHelper CBGLJHLGFJA;

	public static LogLevel EGOFJPIGMAM = LogLevel.Debug | LogLevel.Info | LogLevel.Warn | LogLevel.Error;

	public const LogLevel FIFIIGIJPMD = LogLevel.Debug | LogLevel.Info | LogLevel.Warn | LogLevel.Error;

	public static void NHADPLDNKPF(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Warn))
		{
			CBGLJHLGFJA?.Log(LogLevel.Warn, ANEJHEJJLBM.MHNDHHHNDFB(BBKGLKJHKAJ, FJOHFBDLKDH));
		}
	}

	public static void HCACLDKOOCC(string GFNKLLBLKLK)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Error))
		{
			CBGLJHLGFJA?.Log(LogLevel.Error, GFNKLLBLKLK);
		}
	}

	public NKPCJIMOOLG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static void GNFCOGGNDKE(string GFNKLLBLKLK)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Info))
		{
			CBGLJHLGFJA?.Log(LogLevel.Info, GFNKLLBLKLK);
		}
	}

	public static void CKHGCCLDHFA(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Debug))
		{
			CBGLJHLGFJA?.Log(LogLevel.Debug, ANEJHEJJLBM.MHNDHHHNDFB(BBKGLKJHKAJ, FJOHFBDLKDH));
		}
	}

	public static void HCACLDKOOCC(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Error))
		{
			CBGLJHLGFJA?.Log(LogLevel.Error, ANEJHEJJLBM.MHNDHHHNDFB(BBKGLKJHKAJ, FJOHFBDLKDH));
		}
	}

	public static void NHADPLDNKPF(string GFNKLLBLKLK)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Warn))
		{
			CBGLJHLGFJA?.Log(LogLevel.Warn, GFNKLLBLKLK);
		}
	}

	public static void CKHGCCLDHFA(string GFNKLLBLKLK)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Debug))
		{
			CBGLJHLGFJA?.Log(LogLevel.Debug, GFNKLLBLKLK);
		}
	}

	public static void GNFCOGGNDKE(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		if (EGOFJPIGMAM.HasFlag(LogLevel.Info))
		{
			CBGLJHLGFJA?.Log(LogLevel.Info, ANEJHEJJLBM.MHNDHHHNDFB(BBKGLKJHKAJ, FJOHFBDLKDH));
		}
	}

	public static void LCNLKAGEKPK(ILogHelper JFENADMJAHN)
	{
		CBGLJHLGFJA = JFENADMJAHN;
	}
}
