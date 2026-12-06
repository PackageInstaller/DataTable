using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovAudioBoxConfig
{
	public string id = string.Empty;

	public DarKovAudioFloat3 center;

	public DarKovAudioFloat3 size = new DarKovAudioFloat3(10f, 4f, 10f);

	public DarKovAudioFloat3 rotationEuler;

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
	}
}
