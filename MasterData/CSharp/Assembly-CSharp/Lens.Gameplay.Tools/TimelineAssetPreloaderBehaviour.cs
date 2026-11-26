using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimelineAssetPreloaderBehaviour : PlayableBehaviour
{
	public TimelineType timelineType;

	[SerializeReference]
	public TimelinePreloaderBase[] preloaders;

	private const float AheadTimePreload = 15f;

	private const float AheadTimeCheckReady = 5f;

	public override void OnGraphStart(Playable playable)
	{
		for (int i = 0; i < preloaders.Length; i++)
		{
			TimelinePreloaderBase timelinePreloaderBase = preloaders[i];
			if (timelinePreloaderBase != null)
			{
				PlayableDirector director = playable.GetGraph().GetResolver() as PlayableDirector;
				if (timelinePreloaderBase is ITimelinePreloaderDirector timelinePreloaderDirector)
				{
					timelinePreloaderDirector.SetDirector(director);
				}
				if (timelinePreloaderBase is ITimelinePreloaderTimelineType timelinePreloaderTimelineType)
				{
					timelinePreloaderTimelineType.SetTimelineType(timelineType);
				}
			}
		}
	}

	public override void OnGraphStop(Playable playable)
	{
		for (int i = 0; i < preloaders.Length; i++)
		{
			preloaders[i]?.Dispose();
		}
	}

	public override void PrepareFrame(Playable playable, FrameData info)
	{
		double time = playable.GetTime();
		for (int i = 0; i < preloaders.Length; i++)
		{
			TimelinePreloaderBase timelinePreloaderBase = preloaders[i];
			if (timelinePreloaderBase == null)
			{
				continue;
			}
			double num = (double)timelinePreloaderBase.useTime - time;
			if (timelinePreloaderBase.status == ETimelinePreloadStatus.None)
			{
				if (num <= 15.0)
				{
					timelinePreloaderBase.Preload();
				}
			}
			else if (timelinePreloaderBase.status != ETimelinePreloadStatus.CheckReady && num <= 5.0)
			{
				timelinePreloaderBase.CheckReady();
			}
		}
	}
}
