using System;
using CustomGamePlay;
using UnityEngine;

namespace Flux;

[Serializable]
[Obsolete]
public class XCEvent
{
	public static bool IsDebugMode;

	public XCRange range;

	public string eName;

	public bool isLocalTrueOnly;

	[NonSerialized]
	public SkillOwner skillOwner;

	[NonSerialized]
	public XCEventsTrack eventTrack;

	[NonSerialized]
	private bool _hasTriggered;

	[NonSerialized]
	protected bool _hasFinished;

	public EContextEventBehavior ContextEventBehavior;

	public Transform OwnerTF => skillOwner.EventOwnerTF;

	public IAISkillRunner SelfRunner => eventTrack.selfRunner;

	public bool HasTriggered => _hasTriggered;

	public bool HasFinished => _hasFinished;

	public int Start
	{
		get
		{
			return range.Start;
		}
		set
		{
			range.Start = value;
		}
	}

	public int End
	{
		get
		{
			return range.End;
		}
		set
		{
			range.End = value;
		}
	}

	public float StartTime => (float)range.Start * XCSetting.FrameInterval;

	public float EndTime => (float)range.End * XCSetting.FrameInterval;

	public float LengthTime => (float)range.Length * XCSetting.FrameInterval;

	public XCEvent()
	{
	}

	public XCEvent(XCRange range)
	{
		this.range = range;
	}

	public void SetFinished()
	{
		_hasFinished = true;
		_hasTriggered = true;
	}

	public virtual void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		_hasTriggered = true;
		_hasFinished = false;
	}

	public virtual void OnFinish()
	{
		SetFinished();
	}

	public virtual void OnUpdateEvent(int frame, float timeSinceTrigger)
	{
	}

	public virtual void OnReset()
	{
		_hasFinished = false;
		_hasTriggered = false;
	}

	public void UpdateEvent(int frame, float timeSinceTrigger)
	{
		OnUpdateEvent(frame, timeSinceTrigger);
		if (range.End <= frame)
		{
			_hasFinished = true;
			OnFinish();
		}
	}

	public virtual void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		skillOwner = owner;
		eventTrack = eventOwner;
		_hasFinished = false;
		_hasTriggered = false;
	}
}
