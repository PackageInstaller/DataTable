using System;

namespace CSnap.Client;

[Serializable]
public class CameraShakePositionSettings
{
	public bool usePerlinNoiseShake;

	public PerlinNoiseSetting perlinNoiseSetting;

	public bool useFollowShake;

	public FollowShakeSetting followShakeSetting;

	public bool useSinFuncShake;

	public SinFuncNoiseSetting sinFuncNoiseSetting;
}
