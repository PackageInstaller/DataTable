using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EEventType
{
	None = -1,
	Pause = 1,
	Resume = 2,
	CastSkill = 3,
	Jump = 4,
	Move = 5,
	SwitchControlEntity = 6,
	SwitchHeroEntity = 7,
	SwitchHeroEntityEnd = 8,
	SwitchHeroEntityStart = 9,
	ProcessFSMReady = 440000,
	ProcessFSMStart = 440001,
	ProcessFSMCrucialNode = 440002,
	ProcessFSMStateEnd = 440003,
	ProcessFSMChange = 440004,
	ProcessFSMEnd = 440005,
	ForcePauseProcessFSM = 440006,
	ForceStopProcessFSM = 440007,
	[InspectorName("公开消息")]
	ChildCommonEvent = 450000,
	[InspectorName("子物件触发结束")]
	ChildTriggerOverEvent = 450001,
	[InspectorName("公开玩法失败消息")]
	TriggerCommonFailEvent = 450002,
	[InspectorName("公开玩法开始消息")]
	TriggerCommonStartEvent = 450003,
	[InspectorName("公开玩法结束消息")]
	TriggerCommonEndEvent = 450004,
	[InspectorName("触发型自定义消息")]
	TriggerCustomeEvent = 450005,
	TriggerElementPetAdd = 460000,
	TriggerElementPetRemove = 460001,
	TriggerElementHeroEnter = 460002,
	TriggerElementHeroLeave = 460003,
	TriggerSuccessCatchKibo = 470000,
	WorldItemSwitchGroupStateChange = 480000
}
