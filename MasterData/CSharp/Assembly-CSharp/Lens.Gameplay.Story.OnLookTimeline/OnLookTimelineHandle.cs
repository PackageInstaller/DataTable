using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story.OnLookTimeline;

public class OnLookTimelineHandle
{
	public long Id;

	public GameObject Instance;

	public PlayableDirector Director;

	public EOnLookTimelineState State;

	public bool AutoDestroy;

	public List<ResolvedTarget> DynamicBindingTarget = new List<ResolvedTarget>();

	public bool IsPlaying => State == EOnLookTimelineState.Playing;

	public event Action<OnLookTimelineHandle> OnReady;

	internal void RaiseReady()
	{
		OnReady?.Invoke(this);
	}
}
