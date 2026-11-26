using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CharacterFadeMixer : PlayableBehaviour
{
	private PlayableDirector director;

	private IEnumerable<TimelineClip> clips;

	private CharacterFadeGroup binding;

	public void Initialize(PlayableDirector director, IEnumerable<TimelineClip> clips, CharacterFadeGroup binding)
	{
		this.director = director;
		this.clips = clips;
		this.binding = binding;
	}

	public override void OnPlayableCreate(Playable playable)
	{
	}

	public override void OnPlayableDestroy(Playable playable)
	{
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!binding)
		{
			return;
		}
		float num = 0f;
		int num2 = 0;
		bool flag = false;
		foreach (TimelineClip clip in clips)
		{
			if (((ScriptPlayable<CharacterFadeBehaviour>)playable.GetInput(num2)).GetBehaviour() != null)
			{
				CharacterFadeClip characterFadeClip = clip.asset as CharacterFadeClip;
				float inputWeight = playable.GetInputWeight(num2);
				if (inputWeight > 0f && characterFadeClip.fadeMode != CharacterFadeClip.FadeMode.None)
				{
					flag = true;
					num += characterFadeClip.targetVisibility * inputWeight;
				}
				num2++;
			}
		}
		if (flag)
		{
			binding.visibility = num;
		}
	}
}
