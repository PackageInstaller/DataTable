using UnityEngine.Playables;
using UnityEngine.Video;

namespace UnityEngine.Timeline;

public class VideoPlayableBehaviour : PlayableBehaviour
{
	public VideoPlayer videoPlayer;

	public VideoClip videoClip;

	public bool mute;

	public bool loop = true;

	public double preloadTime = 0.3;

	public double clipInTime;

	private bool playedOnce;

	private bool preparing;

	public void PrepareVideo()
	{
		if (videoPlayer == null || videoClip == null)
		{
			return;
		}
		videoPlayer.targetCameraAlpha = 0f;
		if (videoPlayer.clip != videoClip)
		{
			StopVideo();
		}
		if (videoPlayer.isPrepared || preparing)
		{
			return;
		}
		videoPlayer.source = VideoSource.VideoClip;
		videoPlayer.clip = videoClip;
		videoPlayer.playOnAwake = false;
		videoPlayer.waitForFirstFrame = true;
		videoPlayer.isLooping = loop;
		for (ushort num = 0; num < videoClip.audioTrackCount; num++)
		{
			if (videoPlayer.audioOutputMode == VideoAudioOutputMode.Direct)
			{
				videoPlayer.SetDirectAudioMute(num, mute || !Application.isPlaying);
			}
			else if (videoPlayer.audioOutputMode == VideoAudioOutputMode.AudioSource)
			{
				AudioSource targetAudioSource = videoPlayer.GetTargetAudioSource(num);
				if (targetAudioSource != null)
				{
					targetAudioSource.mute = mute || !Application.isPlaying;
				}
			}
		}
		videoPlayer.loopPointReached += LoopPointReached;
		videoPlayer.time = clipInTime;
		videoPlayer.Prepare();
		preparing = true;
	}

	private void LoopPointReached(VideoPlayer p1)
	{
		playedOnce = !loop;
	}

	public override void PrepareFrame(Playable p1, FrameData p2)
	{
		if (!(videoPlayer == null) && !(videoClip == null))
		{
			videoPlayer.timeReference = (Application.isPlaying ? VideoTimeReference.ExternalTime : VideoTimeReference.Freerun);
			if (videoPlayer.isPlaying && Application.isPlaying)
			{
				videoPlayer.externalReferenceTime = p1.GetTime();
			}
			else if (!Application.isPlaying)
			{
				SyncVideoToPlayable(p1);
			}
		}
	}

	public override void OnBehaviourPlay(Playable p1, FrameData p2)
	{
		if (!(videoPlayer == null) && !playedOnce)
		{
			PlayVideo();
			SyncVideoToPlayable(p1);
		}
	}

	public override void OnBehaviourPause(Playable p1, FrameData p2)
	{
		if (!(videoPlayer == null))
		{
			if (Application.isPlaying)
			{
				PauseVideo();
			}
			else
			{
				StopVideo();
			}
		}
	}

	public override void ProcessFrame(Playable p1, FrameData p2, object p3)
	{
		if (videoPlayer == null || videoPlayer.clip == null)
		{
			return;
		}
		videoPlayer.targetCameraAlpha = p2.weight;
		if (!Application.isPlaying)
		{
			return;
		}
		for (ushort num = 0; num < videoPlayer.clip.audioTrackCount; num++)
		{
			if (videoPlayer.audioOutputMode == VideoAudioOutputMode.Direct)
			{
				videoPlayer.SetDirectAudioVolume(num, p2.weight);
			}
			else if (videoPlayer.audioOutputMode == VideoAudioOutputMode.AudioSource)
			{
				AudioSource targetAudioSource = videoPlayer.GetTargetAudioSource(num);
				if (targetAudioSource != null)
				{
					targetAudioSource.volume = p2.weight;
				}
			}
		}
	}

	public override void OnGraphStart(Playable p1)
	{
		playedOnce = false;
	}

	public override void OnGraphStop(Playable p1)
	{
		if (!Application.isPlaying)
		{
			StopVideo();
		}
	}

	public override void OnPlayableDestroy(Playable p1)
	{
		StopVideo();
	}

	public void PlayVideo()
	{
		if (!(videoPlayer == null))
		{
			videoPlayer.Play();
			preparing = false;
			if (!Application.isPlaying)
			{
				PauseVideo();
			}
		}
	}

	public void PauseVideo()
	{
		if (!(videoPlayer == null))
		{
			videoPlayer.Pause();
			preparing = false;
		}
	}

	public void StopVideo()
	{
		if (!(videoPlayer == null))
		{
			playedOnce = false;
			videoPlayer.Stop();
			preparing = false;
		}
	}

	private void SyncVideoToPlayable(Playable p1)
	{
		if (!(videoPlayer == null) && !(videoPlayer.clip == null))
		{
			videoPlayer.time = (clipInTime + p1.GetTime() * (double)videoPlayer.playbackSpeed) % videoPlayer.clip.length;
		}
	}
}
