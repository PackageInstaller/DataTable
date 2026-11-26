using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Flags]
public enum EAIErrorCode
{
	NONE = 0,
	[InspectorName("没有AI目标")]
	NO_AI_TARGET = 1,
	[InspectorName("没有技能锁定目标")]
	NO_LOCK_TARGET = 2,
	[InspectorName("超出技能释放距离")]
	OUT_OF_SKILL_CAST_RANGE = 4,
	[InspectorName("技能在全局CD中")]
	SKILL_IN_GLOBAL_COOLDOWN = 8,
	[InspectorName("Skill正在CD")]
	SKILL_IN_CD = 0x10,
	[InspectorName("技能条件未满足")]
	SKILL_CONDITION_NOT_MATCH = 0x20,
	[InspectorName("正在释放技能")]
	CASTING_SKILL = 0x40,
	[InspectorName("技能不存在")]
	SKILL_NOT_EXIST = 0x80,
	[InspectorName("不能释放技能")]
	CONTROLLED_CANT_CAST_SKILL = 0x100,
	[InspectorName("技能Token不足")]
	SKILL_TOKEN_NOT_ENOUGH = 0x400,
	[InspectorName("没有AI锁定地点")]
	NO_AI_TARGET_POSITION = 0x800,
	[InspectorName("动画资源未加载")]
	SKILL_ANIMATION_CLIP_UNLOADED = 0x1000
}
