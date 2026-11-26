using UnityEngine;

namespace Lens.Gameplay.Story;

public enum EStoryBranchType
{
	[InspectorName("无")]
	Default,
	[InspectorName("置灰")]
	GreyOut,
	[InspectorName("消失")]
	Hidden
}
