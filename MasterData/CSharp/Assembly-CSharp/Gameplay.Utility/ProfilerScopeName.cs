using System;
using System.Runtime.InteropServices;
using Unity.Profiling;

namespace Gameplay.Utility;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[IgnoredByDeepProfiler]
public struct ProfilerScopeName : IDisposable
{
	public static bool m_enable;

	public static void Open()
	{
		m_enable = true;
	}

	public static void Close()
	{
		m_enable = false;
	}

	public ProfilerScopeName(string str)
	{
	}

	public void Dispose()
	{
	}
}
