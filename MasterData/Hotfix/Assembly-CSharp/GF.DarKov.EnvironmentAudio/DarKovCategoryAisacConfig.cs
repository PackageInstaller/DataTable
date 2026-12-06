using System;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovCategoryAisacConfig
{
	public string categoryName = string.Empty;

	public string controlName = string.Empty;

	public void EnsureDefaults()
	{
		if (categoryName == null)
		{
			categoryName = string.Empty;
		}
		if (controlName == null)
		{
			controlName = string.Empty;
		}
	}
}
