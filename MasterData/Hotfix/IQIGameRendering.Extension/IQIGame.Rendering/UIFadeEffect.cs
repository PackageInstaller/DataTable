using System;
using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("IQIGame/UI Effects/UIFadeEffect")]
public sealed class UIFadeEffect : UIEffectBase
{
	[Range(0f, 1f)]
	[InspectorName("Angle")]
	[Tooltip("围绕原图自身中心旋转一圈：0/1 向右、0.25 向上、0.5 向左、0.75 向下。投影自动继承同样的渐变。")]
	public float fadeDirection = 7f / 36f;

	[Range(0f, 1f)]
	[Tooltip("开始淡出的位置；0.5 为网格中心，以最长边为单位。")]
	public float fadeStart = 0.7f;

	[Range(0f, 1f)]
	[Tooltip("完全透明的位置。与起点相同为硬切，交换起止值可反转渐变。")]
	public float fadeEnd = 1f;

	private static readonly int DirectionId = Shader.PropertyToID("_FadeDirection");

	private static readonly int RangeId = Shader.PropertyToID("_FadeRange");

	protected override string EffectKeyword => "IQI_UI_FADE";

	protected override bool IsEffectEnabled => true;

	protected override void ApplyEffectProperties(Material material)
	{
		float f = fadeDirection * ((float)Math.PI * 2f);
		material.SetVector(DirectionId, new Vector4(Mathf.Cos(f), Mathf.Sin(f), 0f, 0f));
		material.SetVector(RangeId, new Vector4(fadeStart, fadeEnd, 0f, 0f));
	}
}
