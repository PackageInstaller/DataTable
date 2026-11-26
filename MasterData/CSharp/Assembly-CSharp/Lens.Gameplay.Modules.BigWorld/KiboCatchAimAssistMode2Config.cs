using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class KiboCatchAimAssistMode2Config
{
	[Tooltip("牵引的最外圈半径，屏幕像素。准星离怪超过这个距离就完全不牵引")]
	public float outerRadiusPx = 200f;

	[Tooltip("强牵引圈半径，屏幕像素。落在这一圈以内牵引力变强，介于本值和外圈之间则用弱牵引")]
	public float strongRadiusPx = 100f;

	[Tooltip("命中圈半径，屏幕像素。准星进到这一圈以内，牵引力开始快速衰减到 0，避免贴脸时镜头黏在怪身上甩不动")]
	public float hitRadiusPx = 30f;

	[Tooltip("外圈到强牵引圈之间的牵引强度。数值越大镜头被拽得越快")]
	public float weakStrength = 2f;

	[Tooltip("强牵引圈内的牵引强度。通常明显大于弱牵引，让准星靠近后更快贴上去")]
	public float strongStrength = 8f;

	[Tooltip("命中圈内牵引力衰减的急缓。1 ＝线性衰减，越大则越靠近中心掉得越快、贴脸时几乎不牵引")]
	public float hitFalloffPower = 2f;
}
