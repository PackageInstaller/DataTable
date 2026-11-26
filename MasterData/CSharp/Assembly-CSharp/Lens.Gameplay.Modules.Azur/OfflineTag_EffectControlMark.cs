using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class OfflineTag_EffectControlMark : MonoBehaviour, IOfflineTag
{
	public bool splitEffectControl = true;

	public bool requiresFrameAlignment;

	public bool ShouldSplit()
	{
		return splitEffectControl;
	}
}
