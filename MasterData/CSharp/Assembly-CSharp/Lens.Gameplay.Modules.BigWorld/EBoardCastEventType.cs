using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EBoardCastEventType
{
	PetSkillFire,
	CastSkill,
	[InspectorName("宠物解密技能物件命中")]
	PetSkillHit,
	[InspectorName("玩家指挥技能释放关键帧")]
	PlayerCommandSkillTake,
	[InspectorName("家园技能生效帧")]
	PlayerHomeSkillEffect,
	[InspectorName("设置目标行为树黑板值")]
	SetBehaviorTreeBlackValue,
	[InspectorName("技能结束")]
	OnSkillEnd,
	[InspectorName("死亡行为开始")]
	OnDeadBehaviourStart,
	[InspectorName("死亡行为结束")]
	OnDeadBehaviourEnd,
	[InspectorName("触发器技能帧事件")]
	TriggerElementSKillFrame,
	[InspectorName("显示系统弹窗")]
	TriggerSystemFlyMsg,
	[InspectorName("向副本发送讯息")]
	TriggerDungeonMsg
}
