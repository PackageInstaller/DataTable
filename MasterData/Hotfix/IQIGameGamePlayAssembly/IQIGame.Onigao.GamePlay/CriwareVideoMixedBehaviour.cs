using CriWare.CriTimeline.Mana;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class CriwareVideoMixedBehaviour : CriManaMixerBehaviour
{
	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		double time = m_PlayableDirector.time;
		TimelineClip timelineClip = null;
		TimelineClip[] clips = m_clips;
		foreach (TimelineClip timelineClip2 in clips)
		{
			if (time >= timelineClip2.start && time < timelineClip2.end)
			{
				timelineClip = timelineClip2;
			}
			else if (time >= timelineClip2.start - CriManaMixerBehaviour.cPreloadTimeSec && time <= timelineClip2.start)
			{
				timelineClip = timelineClip2;
			}
		}
		if (m_movieMixerState == MovieMixerState.Playing && timelineClip != null && timelineClip.asset as CriManaClipBase is CriwareVideoClip { alpha: not null } criwareVideoClip)
		{
			float num = criwareVideoClip.alpha.Evaluate((float)(time - timelineClip.start));
			CanvasGroup canvasGroup = null;
			canvasGroup = Singleton<CommonVideoPlayManager>.Instance.rawAlpha;
			if (canvasGroup != null && num > 0f)
			{
				canvasGroup.alpha = num;
			}
		}
		base.ProcessFrame(playable, info, playerData);
	}

	protected override void ProcessFrameOnSeeking(TimelineClip activeClip, CriManaClipBase clip, double frameTime)
	{
		base.ProcessFrameOnSeeking(activeClip, clip, frameTime);
		if (clip is CriwareVideoClip { alpha: not null } criwareVideoClip)
		{
			float alpha = criwareVideoClip.alpha.Evaluate((float)(frameTime - activeClip.start));
			Singleton<CommonVideoPlayManager>.Instance.rawAlpha.alpha = alpha;
		}
	}
}
