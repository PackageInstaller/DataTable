using System;
using System.Runtime.InteropServices;

namespace Lens.RenderPipeline.Profiling;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ProfilingScope : IDisposable
{
	public ProfilingScope(string name)
	{
	}

	public void Dispose()
	{
	}
}
