using System;
using UnityEngine;

namespace PostEffectAnimationNameSpace;

[Serializable]
public struct SplitScreenSetting
{
	[Tooltip("勾选 isEnabled 后控制 SplitScreen 的启用状态；未勾选时保留 Volume 中的状态。")]
	public BoolParam isActive;

	public FloatParam intensity;

	[Tooltip("左侧画面偏移百分比，(0, 0) 为默认取景；+X 向右，+Y 向上。按当前 Profile 的 Left Zoom 折算，满强度和满 Volume 权重时，1 表示全屏宽/高的 1%。")]
	public Vector2Param leftPan;

	[Tooltip("左侧放大倍数，最小为 1。未启用动画控制时，Pan 按 Profile 中的 Zoom 折算。")]
	public Vector1Param leftZoom;

	[Tooltip("右侧画面偏移百分比，(0, 0) 为默认取景；+X 向右，+Y 向上。按当前 Profile 的 Right Zoom 折算，满强度和满 Volume 权重时，1 表示全屏宽/高的 1%。")]
	public Vector2Param rightPan;

	[Tooltip("右侧放大倍数，最小为 1。未启用动画控制时，Pan 按 Profile 中的 Zoom 折算。")]
	public Vector1Param rightZoom;

	[Tooltip("分割线锚点百分比：X = 50 为水平中心，Y = 50 为垂直中心；(50, 50) 为屏幕中心。+X 向右，+Y 向上，允许超出 0～100 用于划屏。")]
	public Vector2Param splitPosition;

	[Tooltip("相对竖直方向的角度，范围 -89～89 度。正值使分割线顶部向左倾斜。")]
	public Vector1Param angle;

	[Tooltip("分割线完整宽度，单位为输出像素；0 隐藏分割线。")]
	public Vector1Param lineWidth;

	public ColorParam lineColor;

	[Tooltip("分割线额外柔边宽度，单位为输出像素。")]
	public Vector1Param feather;
}
