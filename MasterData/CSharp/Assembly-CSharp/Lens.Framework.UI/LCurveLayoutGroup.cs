using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LCurveLayoutGroup : LayoutGroup
{
	public enum LayoutMode
	{
		Hypodispersion,
		Sector
	}

	[Header("分布模式: Hypodispersion(圆形平均分布) Sector(扇形分布)")]
	public LayoutMode mode;

	[Header("半径")]
	public float radius = 100f;

	[Header("起始角度")]
	[Range(0f, 360f)]
	public float initAngle;

	[Header("是否保持弧度值不变")]
	public bool keepRadLen;

	[Header("弧度保持不变的值(keepRadLen为true时有效)")]
	public float keepRadLenVal;

	[Header("扇形分布范围")]
	[Range(0f, 360f)]
	public float sectorAngle = 90f;

	[Header("扇形分布时且keepRadLen为false时,是否中间对齐到扇形中心,否则两端对齐")]
	public bool sectorAlignCenter;

	[Header("扇形分布且sectorAlignCenter为false时,是否为逆时针")]
	public bool sectorClockwise = true;

	private const float PI = MathF.PI;

	private const float DEG2RAD = MathF.PI / 180f;

	public override void CalculateLayoutInputVertical()
	{
		CalculateRadial();
	}

	public override void SetLayoutHorizontal()
	{
		CalculateRadial();
	}

	public override void SetLayoutVertical()
	{
		CalculateRadial();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		CalculateRadial();
	}

	protected void CalculateRadial()
	{
		m_Tracker.Clear();
		if (transform.childCount != 0)
		{
			if (mode == LayoutMode.Hypodispersion)
			{
				Hypodispersion();
			}
			else if (mode == LayoutMode.Sector)
			{
				Sector();
			}
		}
	}

	private void Hypodispersion()
	{
		if (rectChildren.Count > 0)
		{
			float perRad = MathF.PI * 2f / (float)rectChildren.Count;
			float initRad = initAngle * (MathF.PI / 180f);
			SetLayout(initRad, perRad);
		}
	}

	private void Sector()
	{
		if (rectChildren.Count <= 0)
		{
			return;
		}
		float num = 0f;
		float num2 = initAngle * (MathF.PI / 180f);
		float num3 = sectorAngle * (MathF.PI / 180f);
		if (keepRadLen)
		{
			num = keepRadLenVal / radius;
			if (sectorAlignCenter)
			{
				num2 += (sectorClockwise ? (num3 * 0.5f) : ((0f - num3) * 0.5f));
				if (rectChildren.Count > 1)
				{
					float num4 = num * ((float)(rectChildren.Count - 1) * 0.5f);
					num2 -= (sectorClockwise ? num4 : (0f - num4));
				}
			}
		}
		else if (sectorAlignCenter)
		{
			num = num3 / (float)(rectChildren.Count + 1);
			num2 += (sectorClockwise ? num : (0f - num));
		}
		else
		{
			num = ((rectChildren.Count == 1) ? 0f : (num3 / (float)(rectChildren.Count - 1)));
		}
		if (!sectorClockwise)
		{
			num *= -1f;
		}
		SetLayout(num2, num);
	}

	private void SetLayout(float initRad, float perRad)
	{
		float num = 0f;
		float num2 = 0f;
		float totalFlexible = 0f;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		float num5 = float.MaxValue;
		float num6 = float.MinValue;
		for (int i = 0; i < rectChildren.Count; i++)
		{
			RectTransform rectTransform = rectChildren.get_Item(i);
			m_Tracker.Add(this, rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);
			Vector2 size = rectTransform.rect.size;
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
			rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
			size *= (Vector2)(0.5f * rectTransform.localScale);
			Vector3 localPosition = rectTransform.localPosition;
			float f = initRad + perRad * (float)i;
			localPosition.x = radius * Mathf.Cos(f);
			localPosition.y = radius * Mathf.Sin(f);
			rectTransform.localPosition = localPosition;
			float num7 = localPosition.x - size.x;
			if (num7 < num3)
			{
				num3 = num7;
			}
			float num8 = localPosition.x + size.x;
			if (num8 > num4)
			{
				num4 = num8;
			}
			float num9 = localPosition.y - size.y;
			if (num9 < num5)
			{
				num5 = num9;
			}
			float num10 = localPosition.y + size.y;
			if (num10 > num6)
			{
				num6 = num10;
			}
		}
		float num11 = Mathf.Abs(num4 - num3);
		float num12 = Mathf.Abs(num6 - num5);
		num = radius;
		num2 = num11;
		SetLayoutInputForAxis(num, num2, totalFlexible, 0);
		num2 = num12;
		SetLayoutInputForAxis(num, num2, totalFlexible, 1);
	}
}
