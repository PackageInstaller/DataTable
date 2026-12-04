using UnityEngine;

namespace CustomGamePlay;

public enum EFlowEventNodeType
{
	[InspectorName("等待被激活")]
	WaitingActive,
	[InspectorName("全局节点")]
	Global
}
