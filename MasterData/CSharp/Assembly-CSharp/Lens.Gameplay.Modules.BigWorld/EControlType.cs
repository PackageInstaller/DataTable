using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EControlType
{
	[InspectorName("无")]
	None = 0,
	[InspectorName("不能攻击")]
	CannotAttack = 1,
	[InspectorName("不能移动")]
	CannotMove = 2,
	[InspectorName("不能旋转")]
	CannotRotate = 4,
	[InspectorName("嘲讽")]
	Taunt = 8,
	[InspectorName("无法释放所有技能")]
	CannotSkill = 0x10,
	[InspectorName("不能使用技能1")]
	CannotSkillSlot1 = 0x20,
	[InspectorName("不能使用技能2")]
	CannotSkillSlot2 = 0x40,
	[InspectorName("不能使用技能3")]
	CannotSkillSlot3 = 0x80,
	[InspectorName("无法闪避")]
	CannotDodge = 0x100,
	[InspectorName("无法跳跃")]
	CannotJump = 0x200,
	[InspectorName("无法切人")]
	CannotSwitchHero = 0x400,
	[InspectorName("禁用技能位移")]
	CannotSkillDisplacement = 0x800,
	[InspectorName("禁用动作")]
	CannotAnimate = 0x1000,
	[InspectorName("禁用星结")]
	CannotPetCatch = 0x2000,
	[InspectorName("无法切出场")]
	CannotSwitchIn = 0x4000,
	[InspectorName("禁用弹反")]
	CannotRebound = 0x8000
}
