using System;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[Serializable]
public class ReferenceClipGroup
{
	public long referenceId;

	public int clipIndex;

	public ReferenceClipGroup DeepCopy()
	{
		return new ReferenceClipGroup
		{
			referenceId = referenceId,
			clipIndex = clipIndex
		};
	}

	public ReferenceClipGroup Copy()
	{
		return new ReferenceClipGroup
		{
			referenceId = referenceId
		};
	}
}
