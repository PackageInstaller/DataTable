using System;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemFadeInOutSimpleActionConfig : WorldItemSimpleActionConfigBase
{
	public bool isFadeIn;

	public float duration = 1f;

	public const float C_DEFAULT_DURATION = 1f;

	private void OnDurationChanged()
	{
		if (duration <= 0f)
		{
			duration = 1f;
		}
	}
}
