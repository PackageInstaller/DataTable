using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public enum EPlayableParamOverrideMode
{
	[InspectorName("默认")]
	Default,
	[InspectorName("覆盖")]
	Override,
	[InspectorName("共存")]
	Coexist
}
