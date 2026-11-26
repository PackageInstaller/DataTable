using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class PlayableAoiDisableConfig
{
	public EPlayableDisableAoiMode disableMode;

	public List<EAOICheckType> checkTypes = new List<EAOICheckType>();
}
