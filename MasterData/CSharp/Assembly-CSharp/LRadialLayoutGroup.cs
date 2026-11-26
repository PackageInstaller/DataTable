using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class LRadialLayoutGroup : LayoutGroup
{
	public enum DistributionMode
	{
		EvenlySpaced,
		FixedStep
	}

	public enum RotationMode
	{
		None,
		AlongPath,
		FaceCenter,
		FaceOutward
	}

	[Header("Ellipse")]
	[SerializeField]
	private float radiusX = 100f;

	[SerializeField]
	private float radiusY = 100f;

	[Tooltip("相对于对齐基点的中心偏移")]
	[SerializeField]
	private Vector2 centerOffset = Vector2.zero;

	[Header("Distribution")]
	[SerializeField]
	private DistributionMode distributionMode;

	[Tooltip("起始角度（度）")]
	[SerializeField]
	private float startAngle = 90f;

	[Tooltip("结束角度（度），仅 EvenlySpaced 生效")]
	[SerializeField]
	private float endAngle = 450f;

	[Tooltip("固定步进角度（度），仅 FixedStep 生效")]
	[SerializeField]
	private float angleStep = 30f;

	[Tooltip("整体角度偏移（度）")]
	[SerializeField]
	private float angleOffset;

	[Tooltip("闭环均匀分布时，是否避免最后一个元素与第一个元素重合")]
	[SerializeField]
	private bool avoidLastOverlap = true;

	[Tooltip("是否反转排列顺序")]
	[SerializeField]
	private bool reverseArrangement;

	[Header("Child Control")]
	[SerializeField]
	private bool controlChildWidth;

	[SerializeField]
	private bool controlChildHeight;

	[SerializeField]
	private float childWidth = 100f;

	[SerializeField]
	private float childHeight = 100f;

	[Header("Rotation")]
	[SerializeField]
	private RotationMode rotationMode;

	[Tooltip("额外旋转偏移（度）")]
	[SerializeField]
	private float rotationOffset;

	private readonly List<RectTransform> _children = new List<RectTransform>();

	private readonly List<ILayoutIgnorer> _ignoreCache = new List<ILayoutIgnorer>();

	public override void CalculateLayoutInputHorizontal()
	{
		base.CalculateLayoutInputHorizontal();
		CollectChildren();
		SetLayoutInputForAxis(padding.horizontal, Mathf.Max(padding.horizontal, rectTransform.rect.width), -1f, 0);
	}

	public override void CalculateLayoutInputVertical()
	{
		CollectChildren();
		SetLayoutInputForAxis(padding.vertical, Mathf.Max(padding.vertical, rectTransform.rect.height), -1f, 1);
	}

	public override void SetLayoutHorizontal()
	{
		SetChildrenAlongCircle();
	}

	public override void SetLayoutVertical()
	{
		SetChildrenAlongCircle();
	}

	private void CollectChildren()
	{
		_children.Clear();
		for (int i = 0; i < base.rectTransform.childCount; i++)
		{
			RectTransform rectTransform = base.rectTransform.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy && !ShouldIgnoreChild(rectTransform))
			{
				_children.Add(rectTransform);
			}
		}
	}

	private bool ShouldIgnoreChild(RectTransform child)
	{
		_ignoreCache.Clear();
		child.GetComponents(_ignoreCache);
		for (int i = 0; i < _ignoreCache.Count; i++)
		{
			if (_ignoreCache.get_Item(i) != null && _ignoreCache.get_Item(i).ignoreLayout)
			{
				return true;
			}
		}
		return false;
	}

	private void SetChildrenAlongCircle()
	{
		CollectChildren();
		m_Tracker.Clear();
		int count = _children.Count;
		if (count == 0)
		{
			return;
		}
		Vector2 alignedCenter = GetAlignedCenter();
		for (int i = 0; i < count; i++)
		{
			int index = (reverseArrangement ? (count - 1 - i) : i);
			RectTransform rectTransform = _children.get_Item(index);
			float angleDeg = GetAngleForIndex(i, count) + angleOffset;
			Vector2 childPos = alignedCenter + EvaluatePosition(angleDeg);
			Vector2 childSize = GetChildSize(rectTransform);
			DrivenTransformProperties drivenTransformProperties = DrivenTransformProperties.AnchoredPosition;
			if (controlChildWidth)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaX;
			}
			if (controlChildHeight)
			{
				drivenTransformProperties |= DrivenTransformProperties.SizeDeltaY;
			}
			if (rotationMode != RotationMode.None || Mathf.Abs(rotationOffset) > Mathf.Epsilon)
			{
				drivenTransformProperties |= DrivenTransformProperties.Rotation;
			}
			m_Tracker.Add(this, rectTransform, drivenTransformProperties);
			SetChildAlongAxis(rectTransform, 0, childPos.x - childSize.x * rectTransform.pivot.x, childSize.x);
			SetChildAlongAxis(rectTransform, 1, childPos.y - childSize.y * rectTransform.pivot.y, childSize.y);
			if ((drivenTransformProperties & DrivenTransformProperties.Rotation) != 0)
			{
				float childRotation = GetChildRotation(angleDeg, childPos, alignedCenter);
				rectTransform.localRotation = Quaternion.Euler(0f, 0f, childRotation);
			}
		}
	}

	private Vector2 GetAlignedCenter()
	{
		Rect rect = rectTransform.rect;
		float num = Mathf.Max(0f, rect.width - (float)padding.horizontal);
		float num2 = Mathf.Max(0f, rect.height - (float)padding.vertical);
		float alignmentOnAxis = GetAlignmentOnAxis(0);
		float alignmentOnAxis2 = GetAlignmentOnAxis(1);
		float x = (float)padding.left + num * alignmentOnAxis;
		float y = (float)padding.bottom + num2 * alignmentOnAxis2;
		return new Vector2(x, y) + centerOffset;
	}

	private float GetAngleForIndex(int index, int count)
	{
		if (distributionMode == DistributionMode.FixedStep)
		{
			return startAngle + (float)index * angleStep;
		}
		if (count <= 1)
		{
			return startAngle;
		}
		if (avoidLastOverlap)
		{
			return Mathf.Lerp(startAngle, endAngle, (float)index / (float)count);
		}
		return Mathf.Lerp(startAngle, endAngle, (float)index / (float)(count - 1));
	}

	private Vector2 EvaluatePosition(float angleDeg)
	{
		float f = angleDeg * (MathF.PI / 180f);
		return new Vector2(radiusX * Mathf.Cos(f), radiusY * Mathf.Sin(f));
	}

	private Vector2 GetTangent(float angleDeg)
	{
		float f = angleDeg * (MathF.PI / 180f);
		Vector2 vector = new Vector2((0f - radiusX) * Mathf.Sin(f), radiusY * Mathf.Cos(f));
		if (vector.sqrMagnitude < 1E-06f)
		{
			return Vector2.right;
		}
		return vector.normalized;
	}

	private float GetChildRotation(float angleDeg, Vector2 childPos, Vector2 center)
	{
		switch (rotationMode)
		{
		case RotationMode.None:
			return rotationOffset;
		case RotationMode.AlongPath:
		{
			Vector2 tangent = GetTangent(angleDeg);
			return Mathf.Atan2(tangent.y, tangent.x) * 57.29578f + rotationOffset;
		}
		case RotationMode.FaceCenter:
		{
			Vector2 vector2 = center - childPos;
			if (vector2.sqrMagnitude < 1E-06f)
			{
				vector2 = Vector2.up;
			}
			return Mathf.Atan2(vector2.y, vector2.x) * 57.29578f + rotationOffset;
		}
		case RotationMode.FaceOutward:
		{
			Vector2 vector = childPos - center;
			if (vector.sqrMagnitude < 1E-06f)
			{
				vector = Vector2.up;
			}
			return Mathf.Atan2(vector.y, vector.x) * 57.29578f + rotationOffset;
		}
		default:
			return rotationOffset;
		}
	}

	private Vector2 GetChildSize(RectTransform child)
	{
		float num = (controlChildWidth ? childWidth : LayoutUtility.GetPreferredSize(child, 0));
		float num2 = (controlChildHeight ? childHeight : LayoutUtility.GetPreferredSize(child, 1));
		if (num <= 0f)
		{
			num = child.rect.width;
		}
		if (num2 <= 0f)
		{
			num2 = child.rect.height;
		}
		return new Vector2(num, num2);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		SetDirty();
	}

	protected override void OnDisable()
	{
		m_Tracker.Clear();
		LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		base.OnDisable();
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		SetDirty();
	}

	protected override void OnTransformChildrenChanged()
	{
		base.OnTransformChildrenChanged();
		SetDirty();
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		SetDirty();
	}

	protected new void SetDirty()
	{
		if (IsActive())
		{
			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}
}
