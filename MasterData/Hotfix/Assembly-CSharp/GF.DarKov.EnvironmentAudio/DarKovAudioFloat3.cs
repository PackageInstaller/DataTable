using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public struct DarKovAudioFloat3(float x, float y, float z)
{
	public float x = x;

	public float y = y;

	public float z = z;
}
