using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovPointAudioConfig
{
	public string id = string.Empty;

	public string sourceHierarchyPath = string.Empty;

	public DarKovAudioFloat3 position;

	public void EnsureDefaults()
	{
		if (id == null)
		{
			id = string.Empty;
		}
		if (sourceHierarchyPath == null)
		{
			sourceHierarchyPath = string.Empty;
		}
	}
}
