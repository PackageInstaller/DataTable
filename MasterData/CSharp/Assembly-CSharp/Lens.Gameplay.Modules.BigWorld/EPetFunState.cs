using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EPetFunState
{
	[InspectorName("宠物未处于任何功能")]
	None,
	[InspectorName("宠物处于解密功能状态")]
	Puzzle,
	[InspectorName("宠物处于仅释放技能状态")]
	SkillOnly,
	[InspectorName("宠物处于解谜功能状态但是没有目标")]
	PuzzleNoTarget
}
