using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovRoomVoiceAisacConfig
{
	public string controlName = string.Empty;

	public void EnsureDefaults()
	{
		if (controlName == null)
		{
			controlName = string.Empty;
		}
	}
}
