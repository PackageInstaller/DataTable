using System;
using System.Collections.Generic;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovPointAudioGroupConfig
{
	public string id = string.Empty;

	public int audioId;

	public float startDistance = 30f;

	public float stopDistance = 40f;

	public List<DarKovPointAudioConfig> points = new List<DarKovPointAudioConfig>();

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
		if (points == null)
		{
			points = new List<DarKovPointAudioConfig>();
		}
		for (int i = 0; i < points.Count; i++)
		{
			points.get_Item(i)?.EnsureDefaults();
		}
	}
}
