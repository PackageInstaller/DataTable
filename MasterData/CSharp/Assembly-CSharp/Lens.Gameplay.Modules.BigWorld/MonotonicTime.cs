using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Lens.Gameplay.Modules.BigWorld;

public static class MonotonicTime
{
	private static readonly double InvFreq = 1.0 / (double)Stopwatch.Frequency;

	[MethodImpl((MethodImplOptions)256)]
	public static double NowSeconds()
	{
		return (double)Stopwatch.GetTimestamp() * InvFreq;
	}
}
