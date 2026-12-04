using CSnap.Core;
using Entitas;
using Newtonsoft.Json;

namespace CustomGamePlay;

public class LogicTimelineEventBase : IResetable, IAluxTrack
{
	private LogicTimelineTrackBase _track;

	public AluxTrackData LocalBB { get; }

	[JsonIgnore]
	public LogicTimelineTrackBase Track => _track;

	[JsonIgnore]
	public World OwnerWorld { get; private set; }

	[JsonIgnore]
	public uint OwnerEntityID { get; private set; }

	[JsonIgnore]
	public uint CasterEntityID { get; private set; }

	[JsonIgnore]
	protected int AbilityID { get; private set; }

	public virtual void Init(World world, ref LogicTimelineEventInitArgs initArgs)
	{
	}

	internal void SetTrack(LogicTimelineTrackBase track)
	{
		_track = track;
	}

	public void ResetPlayState()
	{
		OnResetPlayState();
	}

	public virtual void OnResetPlayState()
	{
	}

	public virtual LogicTimelineEventBase? CopyLogicTimelineEventBase()
	{
		return null;
	}

	public void BindingContext(World world, FTimelineContext timelineContext)
	{
		OwnerWorld = world;
		OwnerEntityID = timelineContext.OwnerEntityID;
		CasterEntityID = timelineContext.CasterEntityID;
		AbilityID = timelineContext.AbilityID;
		OnBindingContext(world, timelineContext);
	}

	protected virtual void OnBindingContext(World world, FTimelineContext timelineContext)
	{
	}

	public virtual bool ShouldDoExecute(float curFrameIndex)
	{
		return true;
	}

	public virtual int GetEndFrameIndex()
	{
		return 0;
	}

	public virtual void Execute(float curFrameIndex)
	{
	}

	public virtual void SetEventRunnerContext(EventRunnerContext context)
	{
	}

	public virtual void OnReset()
	{
	}

	public void Reset()
	{
		OnReset();
		_track = null;
		OwnerWorld = null;
		OwnerEntityID = 0u;
		CasterEntityID = 0u;
		AbilityID = 0;
	}
}
