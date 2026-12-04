#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using Newtonsoft.Json;

namespace CustomGamePlay;

public class LogicTimeLineBase : IResetable, ILogicTimeLineBase
{
	public bool isRemoveTag;

	public int FrameRate = 30;

	public float ExecuteSpeed = 1f;

	public ELogicTimelineAdvanceType LogicTimelineAdvanceType;

	private int _endFrameIndex;

	private bool _bIsActive;

	private float _currentTime;

	public List<LogicTimelineTrackBase> AllTracks = new List<LogicTimelineTrackBase>();

	protected List<OnLogicTimelineStart> OnStart = new List<OnLogicTimelineStart>();

	protected List<OnLogicTimelineCancel> OnCancel = new List<OnLogicTimelineCancel>();

	protected List<OnLogicTimelineComplete> OnComplete = new List<OnLogicTimelineComplete>();

	private World OwnerWorld;

	[JsonIgnore]
	public float CurFrameIndex => _currentTime * (float)FrameRate;

	public float Length
	{
		get
		{
			if (_endFrameIndex == 0)
			{
				RefreshEndFrame();
			}
			return (float)_endFrameIndex * (1f / (float)FrameRate);
		}
	}

	public LogicTimeLineBase CopyTimeline()
	{
		LogicTimeLineBase oneObject = CommonObjectPool.Instance().GetOneObject<LogicTimeLineBase>();
		for (int i = 0; i < AllTracks.Count; i++)
		{
			oneObject.AddLogicTimelineTrack(AllTracks.get_Item(i).CopyLogicTimelineTrackBase());
		}
		oneObject.isRemoveTag = false;
		return oneObject;
	}

	ILogicTimeLineBase ILogicTimeLineBase.CopyTimeline()
	{
		return CopyTimeline();
	}

	public virtual void BindingContext(World world, FTimelineContext timelineContext, AbilityPhase abilityPhase)
	{
		OwnerWorld = world;
		for (int i = 0; i < AllTracks.Count; i++)
		{
			AllTracks.get_Item(i).BindingContext(world, timelineContext);
		}
	}

	public void SetExecuteSpeed(float speed)
	{
		ExecuteSpeed = speed;
	}

	public void AddLogicTimelineTrack(LogicTimelineTrackBase logicTimelineTrackBase)
	{
		AllTracks.Add(logicTimelineTrackBase);
		logicTimelineTrackBase.SetTimeLine(this);
		RefreshEndFrame();
	}

	public void RemoveLogicTimelineTrack(LogicTimelineTrackBase logicTimelineTrackBase)
	{
		if (AllTracks.Remove(logicTimelineTrackBase))
		{
			logicTimelineTrackBase.SetTimeLine(null);
			RefreshEndFrame();
		}
	}

	public void Execute(World world)
	{
		if (_bIsActive && LogicTimelineAdvanceType == ELogicTimelineAdvanceType.LogicExecute)
		{
			RealExecute(world, world.CurrentFrameCommandFrameInterval);
		}
	}

	public void MonoUpdateExecute(World world, float deltaTime)
	{
		if (_bIsActive && LogicTimelineAdvanceType == ELogicTimelineAdvanceType.MonoUpdate)
		{
			RealExecute(world, deltaTime);
		}
	}

	public int GetEndFrame()
	{
		return _endFrameIndex;
	}

	public void RefreshEndFrame()
	{
		_endFrameIndex = 0;
		for (int i = 0; i < AllTracks.Count; i++)
		{
			if (AllTracks.get_Item(i).GetEndFrameIndex() > _endFrameIndex)
			{
				_endFrameIndex = AllTracks.get_Item(i).GetEndFrameIndex();
			}
		}
	}

	public virtual void SetRunnerContext(EventRunnerContext context)
	{
		for (int i = 0; i < AllTracks.Count; i++)
		{
			AllTracks.get_Item(i).SetEventRunnerContext(context);
		}
	}

	private void Play(World world)
	{
		_bIsActive = true;
		isRemoveTag = false;
		world.GetSingletonComponent<TimelineHandleComponent>().Add(this);
		for (int i = 0; i < OnStart.Count; i++)
		{
			if (OnStart.get_Item(i) != null)
			{
				OnStart.get_Item(i)(default);
			}
		}
	}

	public void PlayFromStart(World world)
	{
		_currentTime = 0f;
		ResetPlayState();
		Play(world);
	}

	public void ResetPlayState()
	{
		for (int i = 0; i < AllTracks.Count; i++)
		{
			AllTracks.get_Item(i).ResetPlayState();
		}
		ExecuteSpeed = 1f;
	}

	public void Pause(World world)
	{
		_bIsActive = false;
	}

	public void Stop(World world)
	{
		for (int i = 0; i < OnCancel.Count; i++)
		{
			if (OnCancel.get_Item(i) != null)
			{
				OnCancel.get_Item(i)(default);
			}
		}
		OwnerWorld.GetSingletonComponent<TimelineHandleComponent>().Remove(this);
		TrackFinish(world);
	}

	private void PlayComplete(World world)
	{
		_bIsActive = false;
		for (int i = 0; i < OnComplete.Count; i++)
		{
			if (OnComplete.get_Item(i) != null)
			{
				OnComplete.get_Item(i)(default);
			}
		}
		TrackFinish(world);
	}

	public void TrackFinish(World world)
	{
		for (int i = 0; i < AllTracks.Count; i++)
		{
			LogicTimelineTrackBase logicTimelineTrackBase = AllTracks.get_Item(i);
			if ((logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.Server || !world.IsRunningClient()) && (logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.ClientOnly || !world.IsRunningDedicatedServer()) && logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.NoRunning)
			{
				AllTracks.get_Item(i).DoFinish();
			}
		}
		isRemoveTag = true;
	}

	public bool IsPlaying()
	{
		return _bIsActive;
	}

	private void RealExecute(World world, float deltaTime)
	{
		for (int i = 0; i < AllTracks.Count; i++)
		{
			LogicTimelineTrackBase logicTimelineTrackBase = AllTracks.get_Item(i);
			if ((logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.Server || !world.IsRunningClient()) && (logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.ClientOnly || !world.IsRunningDedicatedServer()) && logicTimelineTrackBase.LogicTimelineExecuteType != ELogicTimelineExecuteType.NoRunning)
			{
				AllTracks.get_Item(i).DoExecute(CurFrameIndex);
			}
		}
		if (CurFrameIndex > (float)_endFrameIndex)
		{
			_bIsActive = false;
			PlayComplete(world);
		}
		_currentTime += deltaTime * ExecuteSpeed;
	}

	public void Reset()
	{
		_currentTime = 0f;
		LogicTimelineAdvanceType = ELogicTimelineAdvanceType.LogicExecute;
		_endFrameIndex = 0;
		_bIsActive = false;
		ExecuteSpeed = 1f;
		CommonObjectPool.Instance().RecycleContainerAllToPool(AllTracks);
		AllTracks.Clear();
	}

	public void RegisterOnStartEvent(OnLogicTimelineStart onStart)
	{
		if (onStart != null && !OnStart.Contains(onStart))
		{
			OnStart.Add(onStart);
		}
		else
		{
			Log.Warning("[Timeline]Multi Event Register OR Event is null!!OnStartEvent:" + onStart?.Method.Name);
		}
	}

	public void UnRegisterOnStartEvent(OnLogicTimelineStart onStart)
	{
		if (onStart != null && OnStart.Contains(onStart))
		{
			OnStart.Remove(onStart);
		}
	}

	public void RegisterOnCancelEvent(OnLogicTimelineCancel onCancel)
	{
		if (onCancel != null && !OnCancel.Contains(onCancel))
		{
			OnCancel.Add(onCancel);
		}
		else
		{
			Log.Warning("[Timeline]Multi Event Register OR Event is null!!onCancelEvent:" + onCancel?.Method.Name);
		}
	}

	public void UnRegisterOnCancelEvent(OnLogicTimelineCancel onCancel)
	{
		if (onCancel != null && OnCancel.Contains(onCancel))
		{
			OnCancel.Remove(onCancel);
		}
	}

	public void RegisterOnCompleteEvent(OnLogicTimelineComplete onComplete)
	{
		if (onComplete != null && !OnComplete.Contains(onComplete))
		{
			OnComplete.Add(onComplete);
		}
		else
		{
			Log.Warning("[Timeline]Multi Event Register OR Event is null!!onCompleteEvent:" + onComplete?.Method.Name);
		}
	}

	public void UnRegisterOnCompleteEvent(OnLogicTimelineComplete onComplete)
	{
		if (onComplete != null && OnComplete.Contains(onComplete))
		{
			OnComplete.Remove(onComplete);
		}
	}
}
