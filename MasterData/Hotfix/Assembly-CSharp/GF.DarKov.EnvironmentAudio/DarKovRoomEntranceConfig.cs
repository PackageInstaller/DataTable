using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovRoomEntranceConfig
{
	public string id = string.Empty;

	public DarKovAudioFloat3 start;

	public DarKovAudioFloat3 end = new DarKovAudioFloat3(2f, 0f, 0f);

	public float transitionWidth = 2f;

	public float heightTolerance = 2f;

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
	}
}
