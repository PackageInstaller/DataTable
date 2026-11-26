using System.Diagnostics;

namespace Lens.Gameplay.Modules.BigWorld;

public class LiteStopwatch
{
	private readonly Stopwatch stopwatch = Stopwatch.StartNew();

	public long limitTimeTicks = _Milliseconds2Ticks(999.0);

	private long startTicks;

	public bool isRunning;

	private long stopElapsedTicks;

	public double limitTimeMs => _Ticks2Milliseconds(limitTimeTicks);

	public long elapsedTicks
	{
		get
		{
			if (!isRunning)
			{
				return stopElapsedTicks;
			}
			return stopwatch.ElapsedTicks - startTicks;
		}
	}

	public double elapsedMilliseconds => _Ticks2Milliseconds(elapsedTicks);

	public static double _Ticks2Milliseconds(long ticks)
	{
		return (double)ticks / (double)Stopwatch.Frequency * 1000.0;
	}

	public static long _Milliseconds2Ticks(double milliseconds)
	{
		return (long)(milliseconds * (double)Stopwatch.Frequency / 1000.0);
	}

	public void Start()
	{
		startTicks = stopwatch.ElapsedTicks;
		isRunning = true;
	}

	public bool Check()
	{
		bool flag = elapsedTicks >= limitTimeTicks;
		if (flag)
		{
			Stop();
		}
		return flag;
	}

	public void Stop()
	{
		stopElapsedTicks = elapsedTicks;
		isRunning = false;
	}
}
