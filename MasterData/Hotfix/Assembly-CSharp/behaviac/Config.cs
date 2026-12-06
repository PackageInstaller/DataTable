namespace behaviac;

public static class Config
{
	private static bool m_bProfiling = false;

	private static bool m_bIsLogging = false;

	private static bool m_bIsLoggingFlush = false;

	private static bool m_bIsSocketing = false;

	private static bool m_bIsSocketBlocking = false;

	private static ushort m_socketPort = 60636;

	private static bool m_bIsHotReload = true;

	private static bool m_bIsSuppressingNonPublicWarning;

	private static bool m_bPreloadBehaviors = true;

	public static bool IsProfiling
	{
		get
		{
			return m_bProfiling;
		}
		set
		{
			_ = m_bProfiling;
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
			return m_bIsLogging;
		}
		set
		{
			_ = m_bIsLogging;
		}
	}

	public static bool IsLoggingFlush
	{
		get
		{
			return m_bIsLoggingFlush;
		}
		set
		{
			_ = m_bIsLoggingFlush;
		}
	}

	public static bool IsSocketing
	{
		get
		{
			return m_bIsSocketing;
		}
		set
		{
			_ = m_bIsLogging;
		}
	}

	public static bool IsSocketBlocking
	{
		get
		{
			return m_bIsSocketBlocking;
		}
		set
		{
			m_bIsSocketBlocking = value;
		}
	}

	public static ushort SocketPort
	{
		get
		{
			return m_socketPort;
		}
		set
		{
			m_socketPort = value;
		}
	}

	public static bool IsHotReload
	{
		get
		{
			return m_bIsHotReload;
		}
		set
		{
			m_bIsHotReload = value;
		}
	}

	public static bool IsSuppressingNonPublicWarning
	{
		get
		{
			return m_bIsSuppressingNonPublicWarning;
		}
		set
		{
			m_bIsSuppressingNonPublicWarning = value;
		}
	}

	public static bool PreloadBehaviors
	{
		get
		{
			return m_bPreloadBehaviors;
		}
		set
		{
			m_bPreloadBehaviors = value;
		}
	}

	public static void LogInfo()
	{
	}
}
