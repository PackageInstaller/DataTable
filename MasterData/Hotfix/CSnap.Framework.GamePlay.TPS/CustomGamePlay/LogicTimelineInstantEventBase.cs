using CSnap.Core;

namespace CustomGamePlay;

public class LogicTimelineInstantEventBase : LogicTimelineEventBase
{
	public int ExecuteFrame;

	private bool bIsExecute;

	public sealed override void Init(World world, ref LogicTimelineEventInitArgs initArgs)
	{
		base.Init(world, ref initArgs);
		if (initArgs is LogicTimelineInstantEventArgs e)
		{
			ExecuteFrame = e.ExecuteFrame;
			OnInit(world, e);
		}
		CommonObjectPool.Instance().RecycleToPool(ref initArgs);
	}

	public override void OnResetPlayState()
	{
		bIsExecute = false;
	}

	public sealed override void Execute(float curFrameIndex)
	{
		base.Execute(curFrameIndex);
		if (!bIsExecute)
		{
			OnExecute(curFrameIndex);
			bIsExecute = true;
		}
	}

	public sealed override LogicTimelineEventBase CopyLogicTimelineEventBase()
	{
		LogicTimelineInstantEventBase logicTimelineInstantEventBase = OnCopyLogicTimelineEventBase();
		logicTimelineInstantEventBase.ExecuteFrame = ExecuteFrame;
		return logicTimelineInstantEventBase;
	}

	protected virtual void OnExecute(float curFrameIndex)
	{
	}

	protected virtual void OnInit(World world, LogicTimelineInstantEventArgs instantArgs)
	{
	}

	public override bool ShouldDoExecute(float curFrameIndex)
	{
		return (float)ExecuteFrame <= curFrameIndex;
	}

	public override int GetEndFrameIndex()
	{
		return ExecuteFrame;
	}

	public override void OnReset()
	{
		base.OnReset();
		bIsExecute = false;
		ExecuteFrame = 0;
	}

	protected virtual LogicTimelineInstantEventBase OnCopyLogicTimelineEventBase()
	{
		return null;
	}
}
