namespace Lens.Gameplay.Tools;

public struct TimelineShakeData
{
	public const float FREQ_SCALE = 10f;

	public const float STRENGTH_SCALE = 10f;

	public float strength;

	public float vibrato;

	public bool random;

	public float pitchStrength;

	public float pitchVibrato;

	public bool pitchRandom;

	public float yawStrength;

	public float yawVibarto;

	public bool yawRandom;

	public float rollStrength;

	public float rollVibarto;

	public bool rollRandom;

	public float fovStrength;

	public float fovVibarto;

	public bool fovRandom;

	public float fadeValue;

	public static TimelineShakeData CopyFrom(DoShakeAsset asset)
	{
		return new TimelineShakeData
		{
			strength = asset.strength / 10f,
			vibrato = (float)asset.vibrato / 10f,
			pitchStrength = asset.pitchStrength / 10f,
			pitchVibrato = asset.pitchVibrato / 10f,
			pitchRandom = asset.pitchRandom,
			yawStrength = asset.yawStrength / 10f,
			yawVibarto = asset.yawVibarto / 10f,
			yawRandom = asset.yawRandom,
			rollStrength = asset.rollStrength / 10f,
			rollVibarto = asset.rollVibarto / 10f,
			rollRandom = asset.rollRandom,
			fovStrength = asset.fovStrength / 10f,
			fovVibarto = asset.fovVibarto / 10f,
			fovRandom = asset.fovRandom
		};
	}
}
