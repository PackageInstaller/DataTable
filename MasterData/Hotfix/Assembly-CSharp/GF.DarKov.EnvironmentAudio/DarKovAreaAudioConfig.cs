using System;
using System.Collections.Generic;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovAreaAudioConfig
{
	public string id = string.Empty;

	public int audioId;

	public int priority;

	public List<DarKovAudioBoxConfig> boxes = new List<DarKovAudioBoxConfig>();

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
		if (boxes == null)
		{
			boxes = new List<DarKovAudioBoxConfig>();
		}
		for (int i = 0; i < boxes.Count; i++)
		{
			boxes.get_Item(i)?.EnsureDefaults();
		}
	}
}
