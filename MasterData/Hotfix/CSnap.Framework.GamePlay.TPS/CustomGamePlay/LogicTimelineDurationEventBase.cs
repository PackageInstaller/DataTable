using CSnap.Core;
using Newtonsoft.Json;

namespace CustomGamePlay;

public class LogicTimelineDurationEventBase : LogicTimelineEventBase
{
	public int StartFrame;

	public int EndFrame;

	[JsonIgnore]
	private bool _hasTriggered;

	[JsonIgnore]
	protected bool _hasFinished;

	public int Duration
	{
		get
		{
			if (EndFrame - StartFrame <= 0)
			{
				return 0;
			}
			return EndFrame - StartFrame;
		}
	}

	[JsonIgnore]
	public bool HasTriggered => _hasTriggered;

	[JsonIgnore]
	public bool HasFinished => _hasFinished;

	protected virtual void OnInit(World world, LogicTimelineDurationEventArgs durationEventArgs)
	{
	}

	protected virtual void OnTrigger(float curFrameIndex)
	{
	}

	protected virtual void OnExecute(float curFrameIndex)
	{
	}

	protected virtual void OnFinish()
	{
	}

	protected virtual LogicTimelineDurationEventBase OnCopyLogicTimelineEventBase()
	{
		return null;
	}

	private void SetFinished()
	{
		_hasFinished = true;
		_hasTriggered = true;
	}

	public sealed override void Init(World world, ref LogicTimelineEventInitArgs initArgs)
	{
		base.Init(world, ref initArgs);
		_hasFinished = false;
		_hasTriggered = false;
		if (initArgs is LogicTimelineDurationEventArgs e)
		{
			StartFrame = e.StartFrame;
			EndFrame = e.EndFrame;
			OnInit(world, e);
		}
		CommonObjectPool.Instance().RecycleToPool(ref initArgs);
	}

	public sealed override LogicTimelineEventBase CopyLogicTimelineEventBase()
	{
		LogicTimelineDurationEventBase logicTimelineDurationEventBase = OnCopyLogicTimelineEventBase();
		logicTimelineDurationEventBase.StartFrame = StartFrame;
		logicTimelineDurationEventBase.EndFrame = EndFrame;
		return logicTimelineDurationEventBase;
	}

	public override void OnResetPlayState()
	{
		base.OnResetPlayState();
		if (HasTriggered && !HasFinished)
		{
			Finish();
		}
		_hasFinished = false;
		_hasTriggered = false;
	}

	public sealed override void Execute(float curFrameIndex)
	{
		base.Execute(curFrameIndex);
		if (!HasTriggered)
		{
			OnTrigger(curFrameIndex);
			_hasTriggered = true;
		}
		OnExecute(curFrameIndex);
		if ((float)GetEndFrameIndex() <= curFrameIndex)
		{
			Finish();
		}
	}

	public override bool ShouldDoExecute(float curFrameIndex)
	{
		if (curFrameIndex >= (float)StartFrame)
		{
			return curFrameIndex <= (float)EndFrame;
		}
		return false;
	}

	public override int GetEndFrameIndex()
	{
		return EndFrame;
	}

	public override void OnReset()
	{
		base.OnReset();
		_hasFinished = false;
		_hasTriggered = false;
		StartFrame = 0;
		EndFrame = 0;
	}

	public void Finish()
	{
		SetFinished();
		OnFinish();
	}
}
