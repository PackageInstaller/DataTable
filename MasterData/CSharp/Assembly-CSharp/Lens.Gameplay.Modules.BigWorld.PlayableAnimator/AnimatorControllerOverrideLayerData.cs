using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class AnimatorControllerOverrideLayerData
{
	public int layerIndex;

	public AnimatorControllerOverrideData stateOverride = new AnimatorControllerOverrideData();
}
