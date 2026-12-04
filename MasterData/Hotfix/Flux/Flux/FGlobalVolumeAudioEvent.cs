using UnityEngine;

namespace Flux;

public class FGlobalVolumeAudioEvent : FTweenEvent<FTweenFloat>
{
	protected override void ApplyProperty(float t)
	{
		AudioListener.volume = _tween.GetValue(t);
	}

	protected override void SetDefaultValues()
	{
		_tween = new FTweenFloat(0f, 1f);
	}
}
