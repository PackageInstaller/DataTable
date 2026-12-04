using System;
using UnityEngine;
using UnityEngine.Playables;

namespace CSnap.Client;

[Serializable]
public class WwiseEventBehaviour : PlayableBehaviour
{
	public string eventName;

	public GameObject owner;

	public GameObject targetObject;

	public SoundCategory soundCategory = SoundCategory.VFX;

	public bool stopOnEnd;

	private bool isPlaying;

	public uint playingId;

	public override void OnGraphStart(Playable playable)
	{
		isPlaying = false;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		if ((owner.transform.childCount <= 0 && owner.GetComponent<PlayableDirector>() != null) || isPlaying || string.IsNullOrEmpty(eventName))
		{
			return;
		}
		isPlaying = true;
		StopPlayingAudio();
		if (soundCategory == SoundCategory.TargetGameObject)
		{
			playingId = AudioManager.Instance.PostEvent(eventName, targetObject);
		}
		else if (soundCategory == SoundCategory.BGM)
		{
			playingId = AudioManager.Instance.PostBGMEvent(eventName);
		}
		else if (soundCategory == SoundCategory.VO)
		{
			playingId = AudioManager.Instance.PostVOXEvent(eventName);
		}
		else if (soundCategory == SoundCategory.LobbyRoleVO)
		{
			if (int.TryParse(eventName, out var result))
			{
				Signals.Get<PostRoleVOEventByVOCfgId>().Dispatch(result);
			}
			else
			{
				Signals.Get<PostRoleVOEventByEventName>().Dispatch(eventName);
			}
		}
		else if (soundCategory == SoundCategory.VFX)
		{
			playingId = AudioManager.Instance.PostVFXEvent(eventName);
		}
		else if (soundCategory == SoundCategory.AMB)
		{
			playingId = AudioManager.Instance.PostAMBEvent(eventName);
		}
		else
		{
			isPlaying = false;
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (isPlaying && stopOnEnd)
		{
			AudioManager.Instance.StopPlayingID(playingId);
			isPlaying = false;
		}
	}

	public void StopPlayingAudio()
	{
		if (playingId != 0)
		{
			AudioManager.Instance.StopPlayingID(playingId);
			playingId = 0u;
		}
	}
}
