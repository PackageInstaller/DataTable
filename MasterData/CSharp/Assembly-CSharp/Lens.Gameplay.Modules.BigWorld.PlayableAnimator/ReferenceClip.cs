using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class ReferenceClip
{
	public int overrideTypeId;

	public int stateId;

	public long referenceId;

	public List<string> clipPaths;
}
