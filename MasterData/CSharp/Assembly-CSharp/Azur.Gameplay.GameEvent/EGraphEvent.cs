using UnityEngine;

namespace Azur.Gameplay.GameEvent;

public enum EGraphEvent
{
	[InspectorName("蓝图向行为树发送消息")]
	OnSendToBevTreeEvt = 10000,
	[InspectorName("行为树向蓝图发送消息")]
	OnSendToBlueprintEvt,
	[InspectorName("随机事件蓝图向行为树发送消息")]
	OnRandomEvtSendToBevTreeEvt,
	[InspectorName("随机事件行为树向蓝图发送消息")]
	OnRandomEvtSendToBlueprintEvt,
	[InspectorName("随机事件超时")]
	OnRandomEvtOvertime,
	[InspectorName("寻路移动失败卡住")]
	OnMoveFailStuck
}
