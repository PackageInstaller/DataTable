using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("IQIGame/UI Effects/UIShadowEffect")]
public sealed class UIShadowEffect : UIEffectBase
{
	[Range(0f, 1f)]
	[Tooltip("本地 UI 平面旋转一圈：0/1 向右，0.25 向上，0.5 向左，0.75 向下。")]
	public float direction = 0.875f;

	[Min(0f)]
	[Tooltip("投影偏移距离，单位为本地 UI 单位。")]
	public float distance = 10f;

	public Color shadowColor = new Color(0f, 0f, 0f, 0.5f);

	[HideInInspector]
	public float fadeDirection = 7f / 36f;

	[HideInInspector]
	public float fadeStart = 0.7f;

	[HideInInspector]
	public float fadeEnd = 1f;

	private static readonly int ColorId = Shader.PropertyToID("_ShadowColor");

	private static readonly int OffsetId = Shader.PropertyToID("_ShadowOffset");

	private readonly List<UIVertex> _vertices = new List<UIVertex>();

	private Vector2 _shadowOffset;

	protected override string EffectKeyword => "IQI_UI_SHADOW";

	protected override bool IsEffectEnabled => true;

	protected override bool UpdateEffectState()
	{
		float f = direction * ((float)Math.PI * 2f);
		Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * Mathf.Max(0f, distance);
		bool result = vector != _shadowOffset;
		_shadowOffset = vector;
		return result;
	}

	protected override void ApplyEffectProperties(Material material)
	{
		material.SetColor(ColorId, shadowColor);
		material.SetVector(OffsetId, new Vector4(_shadowOffset.x, _shadowOffset.y, 0f, 0f));
	}

	protected override Rect ExpandEffectBounds(Rect rect)
	{
		Vector2 vector = rect.min + Vector2.Min(Vector2.zero, _shadowOffset);
		Vector2 vector2 = rect.max + Vector2.Max(Vector2.zero, _shadowOffset);
		return Rect.MinMaxRect(vector.x, vector.y, vector2.x, vector2.y);
	}

	protected override void ModifyEffectMesh(VertexHelper vh)
	{
		_vertices.Clear();
		vh.GetUIVertexStream(_vertices);
		int count = _vertices.Count;
		if (count <= 32499 && count != 0)
		{
			if (_vertices.Capacity < count * 2)
			{
				_vertices.Capacity = count * 2;
			}
			for (int i = 0; i < count; i++)
			{
				UIVertex uIVertex = _vertices.get_Item(i);
				_vertices.Add(uIVertex);
				UIVertex value = uIVertex;
				value.position.x += _shadowOffset.x;
				value.position.y += _shadowOffset.y;
				value.uv0.z += 2f;
				_vertices.set_Item(i, value);
			}
			vh.Clear();
			vh.AddUIVertexTriangleStream(_vertices);
		}
	}
}
