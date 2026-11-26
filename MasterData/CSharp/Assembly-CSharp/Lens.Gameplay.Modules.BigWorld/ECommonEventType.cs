using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ECommonEventType
{
	GraphInteractEvent = 100,
	[InspectorName("UI 开启")]
	UIOpenEvent = 105,
	[InspectorName("UI 关闭")]
	UICloseEvent = 106,
	SuccessResultEvent = 107,
	FailedResultEvent = 108
}
