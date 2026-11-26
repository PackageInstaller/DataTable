using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public enum EPlayableDisableAoiMode
{
	[InspectorName("无")]
	None,
	[InspectorName("全部类型全场屏蔽")]
	WholeSceneAll,
	[InspectorName("依照类型全场屏蔽")]
	WholeSceneWithCheckType
}
