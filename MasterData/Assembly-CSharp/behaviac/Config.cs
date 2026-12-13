namespace behaviac;

public static class Config
{
	private static bool _0024rE = false;

	private static bool _0024RE = false;

	private static bool _0024sE = false;

	private static bool _0024SE = false;

	private static bool _0024tE = false;

	private static ushort _0024TE = 60636;

	private static bool _0024uE = true;

	private static bool _0024UE;

	private static bool _0024vE = true;

	public static bool IsProfiling
	{
		get
		{
			return _0024rE;
		}
		set
		{
			if (_0024rE)
			{
				Debug._0024tC("Profiling can't be enabled on Release! please don't define BEHAVIAC_RELEASE to enable it!\n");
			}
		}
	}

	public static bool IsLoggingOrSocketing
	{
		get
		{
			if (!IsLogging)
			{
				return IsSocketing;
			}
			return true;
		}
	}

	public static bool IsLogging
	{
		get
		{
			return _0024RE;
		}
		set
		{
			if (_0024RE)
			{
				Debug._0024tC("Logging can't be enabled on Release! please don't define BEHAVIAC_RELEASE to enable it!\n");
			}
		}
	}

	public static bool IsLoggingFlush
	{
		get
		{
			return _0024sE;
		}
		set
		{
			if (_0024sE)
			{
				Debug._0024tC("Logging can't be enabled on Release! please don't define BEHAVIAC_RELEASE to enable it!\n");
			}
		}
	}

	public static bool IsSocketing
	{
		get
		{
			return _0024SE;
		}
		set
		{
			if (_0024RE)
			{
				Debug._0024tC("Socketing can't be enabled on Release! please don't define BEHAVIAC_RELEASE to enable it!\n");
			}
		}
	}

	public static bool IsSocketBlocking
	{
		get
		{
			return _0024tE;
		}
		set
		{
			_0024tE = value;
		}
	}

	public static ushort SocketPort
	{
		get
		{
			return _0024TE;
		}
		set
		{
			_0024TE = value;
		}
	}

	public static bool IsHotReload
	{
		get
		{
			return _0024uE;
		}
		set
		{
			_0024uE = value;
		}
	}

	public static bool IsSuppressingNonPublicWarning
	{
		get
		{
			return _0024UE;
		}
		set
		{
			_0024UE = value;
		}
	}

	public static bool PreloadBehaviors
	{
		get
		{
			return _0024vE;
		}
		set
		{
			_0024vE = value;
		}
	}

	public static void _0024AE()
	{
	}
}
