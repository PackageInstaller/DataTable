using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class StoryBlackScreenNewBehaviour : TimelineSpanBehaviour, IStoryFragmentLifecycle
{
	public float FadeInTime = 1f;

	public float FadeOutTime = 1f;

	public Color color = Color.black;

	[NonSerialized]
	private float startFadeOutTime;

	public override void OnActionStart()
	{
		StoryManager.StoryScreenNewMaskOn();
		StoryManager.SetStoryScreenNewMaskColor(color);
		StoryManager.SetStoryScreenNewMaskColorAlpha(0f);
		startFadeOutTime = (float)(m_duration - (double)FadeOutTime);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		float num = (float)playable.GetTime();
		if (num < FadeInTime)
		{
			StoryManager.SetStoryScreenNewMaskColorAlpha(Mathf.Lerp(0f, 1f, num / FadeInTime));
		}
		else if (num > startFadeOutTime)
		{
			StoryManager.SetStoryScreenNewMaskColorAlpha(Mathf.Lerp(0f, 1f, 1f - (num - startFadeOutTime) / FadeOutTime));
		}
		else
		{
			StoryManager.SetStoryScreenNewMaskColorAlpha(1f);
		}
	}

	public override void OnActionStop()
	{
		StoryManager.StoryScreenNewMaskOff();
		StoryManager.SetStoryScreenNewMaskColorAlpha(0f);
	}
}
