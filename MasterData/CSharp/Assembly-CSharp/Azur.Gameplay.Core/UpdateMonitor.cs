using System.Diagnostics;

namespace Azur.Gameplay.Core;

public class UpdateMonitor
{
	private bool _complete;

	public bool logicFramerateEnabled;

	public uint logicFramerateActiveRound;

	public bool logicFramerateWaitingCompletionCredit;

	public bool logicFramerateRoundFinished;

	public long logicFramerateRoundCostTicks;

	private Stopwatch _watch;

	public long ExecutableTicks { get; internal set; }

	public long RunningTicks => _watch.ElapsedTicks;

	public bool complete
	{
		get
		{
			return _complete;
		}
		set
		{
			_complete = value;
		}
	}

	public UpdateMonitor()
	{
		_watch = new Stopwatch();
	}

	internal void StartUpdateMonitor()
	{
		_watch.Reset();
		_watch.Restart();
	}

	internal void StopUpdateMonitor()
	{
		_watch.Stop();
	}

	internal void ResetLogicFramerateContext(bool enabled, uint activeRound, bool waitingCompletionCredit)
	{
		logicFramerateEnabled = enabled;
		logicFramerateActiveRound = activeRound;
		logicFramerateWaitingCompletionCredit = waitingCompletionCredit;
		logicFramerateRoundFinished = false;
		logicFramerateRoundCostTicks = 0L;
	}
}
