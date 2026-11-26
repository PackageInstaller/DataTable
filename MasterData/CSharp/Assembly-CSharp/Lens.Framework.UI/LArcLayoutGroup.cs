using System;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LArcLayoutGroup : HorizontalLayoutGroup
{
	[SerializeField]
	private bool useUpperArc = true;

	[SerializeField]
	public float constraintHeight;

	[SerializeField]
	public float constraintWidth;

	protected override void OnEnable()
	{
		base.OnEnable();
		UpdateLayout();
	}

	public override void SetLayoutHorizontal()
	{
		base.SetLayoutHorizontal();
		ApplyArcLayout();
	}

	public override void SetLayoutVertical()
	{
		base.SetLayoutVertical();
		ApplyArcLayout();
	}

	private void ApplyArcLayout()
	{
		if (constraintWidth <= 0f || constraintHeight <= 0f)
		{
			return;
		}
		int childCount = transform.childCount;
		if (childCount == 0)
		{
			return;
		}
		float num = constraintWidth;
		float num2 = constraintHeight;
		float semiMajorAxis = num / 2f;
		float semiMinorAxis = num2 / 2f;
		for (int i = 0; i < childCount; i++)
		{
			RectTransform rectTransform = transform.GetChild(i) as RectTransform;
			if (!(rectTransform == null))
			{
				float num3 = rectTransform.localPosition.x + num / 2f;
				float num4 = Mathf.Lerp(180f, 0f, num3 / num);
				Vector3 positionOnEllipse = GetPositionOnEllipse(num4, semiMajorAxis, semiMinorAxis);
				rectTransform.localPosition = positionOnEllipse;
				rectTransform.localRotation = Quaternion.Euler(0f, 0f, num4 - 90f);
			}
		}
	}

	private Vector3 GetPositionOnEllipse(float angle, float semiMajorAxis, float semiMinorAxis)
	{
		float f = MathF.PI / 180f * angle;
		float x = Mathf.Cos(f) * semiMajorAxis;
		float y = Mathf.Sin(f) * semiMinorAxis - semiMinorAxis;
		return new Vector3(x, y, 0f);
	}

	private void UpdateLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
	}
}
