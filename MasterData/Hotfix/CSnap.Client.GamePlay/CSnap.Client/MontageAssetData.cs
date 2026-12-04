using Entitas;

namespace CSnap.Client;

public class MontageAssetData : IResetable
{
	public string AnimationClipPath { get; private set; }

	public float FadeDuration { get; private set; }

	public float Speed { get; private set; }

	public byte AIMontageType { get; private set; }

	public float TimeSinceTrigger { get; private set; }

	public void Initializer(string animationClipPath, float fadeDuration, float speed, byte aiMontageType, float timeSinceTrigger)
	{
		AnimationClipPath = animationClipPath;
		FadeDuration = fadeDuration;
		Speed = speed;
		AIMontageType = aiMontageType;
		TimeSinceTrigger = timeSinceTrigger;
	}

	public void Reset()
	{
		AnimationClipPath = string.Empty;
		FadeDuration = 0f;
		Speed = 0f;
		AIMontageType = 0;
		TimeSinceTrigger = 0f;
	}
}
