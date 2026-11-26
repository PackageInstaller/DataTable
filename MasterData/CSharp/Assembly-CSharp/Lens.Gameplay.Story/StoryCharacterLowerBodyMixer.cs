using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryCharacterLowerBodyMixer : PlayableBehaviour
{
	public StoryCharacterAnimationControl control;

	private bool m_IsPlay;

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		base.ProcessFrame(playable, info, playerData);
		OnRuntimeProcessFrame(playable, info, playerData);
	}

	private void OnRuntimeProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (control == null)
		{
			return;
		}
		playable.GetTime();
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = playable.GetInputWeight(i);
			ScriptPlayable<StoryCharacterLowerBodyAsset> clip = (ScriptPlayable<StoryCharacterLowerBodyAsset>)playable.GetInput(i);
			clip.GetBehaviour();
			if (Mathf.Approximately(inputWeight, 0f) && m_IsPlay)
			{
				RemovePlayingClip();
			}
			else if (Mathf.Approximately(inputWeight, 1f) && !m_IsPlay)
			{
				AddPlayingClip(clip);
			}
		}
	}

	private void AddPlayingClip(ScriptPlayable<StoryCharacterLowerBodyAsset> clip)
	{
		m_IsPlay = true;
		control.AddAdditiveClipToPlay(clip.GetBehaviour().clip, 6);
	}

	private void RemovePlayingClip()
	{
		m_IsPlay = false;
		control.DestroyAllStates(6, playEmptyClip: false);
	}
}
