using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

public class StoryCharacterEyeLookAtMixer : PlayableBehaviour
{
	public CharacterActor characterActor;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (characterActor == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		if (inputCount < 0)
		{
			return;
		}
		for (int i = 0; i < inputCount; i++)
		{
			if (Mathf.Approximately(playable.GetInputWeight(i), 1f))
			{
				StoryCharacterEyeLookAtAsset behaviour = ((ScriptPlayable<StoryCharacterEyeLookAtAsset>)playable.GetInput(i)).GetBehaviour();
				ProcessEyeLookAt(behaviour);
				ProcessPupilSway(behaviour);
			}
		}
	}

	private void ProcessEyeLookAt(StoryCharacterEyeLookAtAsset input)
	{
		if (!(characterActor.control == null))
		{
			if (input.IsEnableEyeLookAt)
			{
				characterActor.control.SetEyeOffset(input.XMove, input.YMove, StoryCharacterAnimationControl.EEyeOffsetReason.EyeLookAtClip);
			}
			else
			{
				characterActor.control.CloseEyeOffset(StoryCharacterAnimationControl.EEyeOffsetReason.EyeLookAtClip);
			}
			if (input.IsEnableEyeBoneScale)
			{
				characterActor.control.SetEyeBoneScale(input.LeftEyeBoneScale, input.RightEyeBoneScale, isEnabled: true);
			}
			else
			{
				characterActor.control.CloseEyeBoneScale();
			}
		}
	}

	private void ProcessPupilSway(StoryCharacterEyeLookAtAsset input)
	{
		if (input.IsEnablePupilSway)
		{
			characterActor.SetPupilSway(input.SwayFrequency, input.SwayAmplitudeMin, input.SwayAmplitudeMax);
		}
		else
		{
			characterActor.ClosePupilSway();
		}
	}
}
