using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementInheritType
{
	[InspectorName("不继承")]
	None,
	[InspectorName("以自身为添加者继承")]
	Self,
	[InspectorName("以源添加者继承")]
	Source
}
