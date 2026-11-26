using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ETargetType
{
	[InspectorName("敌人")]
	Enemy = 1,
	[InspectorName("友军")]
	Ally,
	[InspectorName("所有")]
	Any,
	[InspectorName("自己")]
	Self
}
