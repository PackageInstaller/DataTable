using UnityEngine;

namespace LunarConsolePluginInternal;

public static class LunarConsoleConfig
{
	public static readonly bool consoleEnabled;

	public static readonly bool consoleSupported;

	public static readonly bool freeVersion;

	public static readonly bool fullVersion;

	public static bool actionsEnabled
	{
		get
		{
			if (consoleSupported && consoleEnabled)
			{
				return Application.platform == RuntimePlatform.Android;
			}
			return false;
		}
	}

	static LunarConsoleConfig()
	{
		consoleEnabled = false;
		consoleSupported = true;
		freeVersion = true;
		fullVersion = false;
	}
}
