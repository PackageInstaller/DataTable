using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public enum EStoryAction
{
	[InspectorName("不变")]
	Hold,
	[InspectorName("移动")]
	Move,
	[InspectorName("淡入淡出")]
	Fade,
	[InspectorName("震动")]
	Shake,
	[InspectorName("大小缩放")]
	Scale,
	[InspectorName("动画")]
	Animation,
	[InspectorName("队列")]
	Queue,
	[InspectorName("并行")]
	Parallel,
	[InspectorName("L2D动画")]
	L2DAnimation,
	[InspectorName("翻转")]
	Flip,
	[InspectorName("L2D局部隐藏")]
	L2DHidePart,
	[InspectorName("L2D表情")]
	L2DExpression,
	[InspectorName("L2D特效")]
	L2DEffect,
	[InspectorName("自由移动")]
	MoveFree,
	[InspectorName("特效")]
	Effect,
	[InspectorName("旋转")]
	Rotate,
	[InspectorName("旋转动画")]
	RotateAnim,
	[InspectorName("缩放动画")]
	ScaleAnim,
	[InspectorName("XY缩放动画")]
	ScaleXYAnim
}
