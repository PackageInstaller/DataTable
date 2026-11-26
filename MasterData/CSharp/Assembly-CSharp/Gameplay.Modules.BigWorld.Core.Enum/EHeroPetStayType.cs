using UnityEngine;

namespace Gameplay.Modules.BigWorld.Core.Enum;

public enum EHeroPetStayType
{
	[InspectorName("主控")]
	Control,
	[InspectorName("非主控")]
	NotControl,
	[InspectorName("在场")]
	Stay,
	[InspectorName("不在场")]
	NotStay
}
