using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PlayableInteractOverrideConfig
{
	public bool blockDefaultInteract;

	public List<PlayableInteractOverrideEntry> additionalInteracts;

	public bool IsDefault
	{
		get
		{
			if (blockDefaultInteract)
			{
				if (additionalInteracts != null)
				{
					return additionalInteracts.Count == 0;
				}
				return true;
			}
			return false;
		}
	}
}
