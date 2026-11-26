using System;
using System.Runtime.InteropServices;
using Unity.Profiling;

namespace Gameplay.Utility;

[StructLayout(LayoutKind.Sequential, Size = 1)]
[IgnoredByDeepProfiler]
public struct ProfilerScope : IDisposable
{
	public ProfilerScope(ProfilerMarker profilerMarker)
	{
	}

	public void Dispose()
	{
	}
}
