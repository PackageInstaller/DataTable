using System;
using UnityEngine;

namespace Azur.Gameplay.Task;

[Flags]
public enum ETaskPlayerInputMask
{
	[InspectorName("无")]
	None = 0,
	[InspectorName("攻击")]
	Attack = 1,
	[InspectorName("技能")]
	Skill = 2,
	[InspectorName("闪避")]
	Dodge = 4,
	[InspectorName("跳跃")]
	Jump = 8,
	[InspectorName("整体移动")]
	Move = 0x10,
	[InspectorName("转向")]
	Rotate = 0x20,
	[InspectorName("全部")]
	All = Attack | Skill | Dodge | Jump | Move | Rotate
}
