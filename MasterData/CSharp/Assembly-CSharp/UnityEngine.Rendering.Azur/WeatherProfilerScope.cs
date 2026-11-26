using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.Azur;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct WeatherProfilerScope : IDisposable
{
	public WeatherProfilerScope(string title)
	{
	}

	public void Dispose()
	{
	}
}
