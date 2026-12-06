namespace UnityEngine.UI;

public class GFGridLayoutGroup : GridLayoutGroup
{
	public override void SetLayoutVertical()
	{
		BFIAHEIFIKF(1);
		if (controlChild)
		{
			CalculateCellSize();
		}
	}

	public override void SetLayoutHorizontal()
	{
		BFIAHEIFIKF(0);
	}

	public GFGridLayoutGroup()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	private void BFIAHEIFIKF(int AINAKKLMPEA)
	{
		if (AINAKKLMPEA == 0)
		{
			for (int i = 0; i < rectChildren.Count; i++)
			{
				RectTransform rectTransform = rectChildren.get_Item(i);
				m_Tracker.Add(this, rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.SizeDelta);
				rectTransform.anchorMin = Vector2.up;
				rectTransform.anchorMax = Vector2.up;
				rectTransform.sizeDelta = cellSize;
			}
			return;
		}
		float x = base.rectTransform.rect.size.x;
		float y = base.rectTransform.rect.size.y;
		int num = 1;
		int num2 = 1;
		if (m_Constraint == Constraint.FixedColumnCount)
		{
			num = m_ConstraintCount;
			if (rectChildren.Count > num)
			{
				num2 = rectChildren.Count / num + ((rectChildren.Count % num > 0) ? 1 : 0);
			}
		}
		else if (m_Constraint != Constraint.FixedRowCount)
		{
			num = ((!(cellSize.x + spacing.x <= 0f)) ? Mathf.Max(1, Mathf.FloorToInt((x - (float)padding.horizontal + spacing.x + 0.001f) / (cellSize.x + spacing.x))) : int.MaxValue);
			num2 = ((!(cellSize.y + spacing.y <= 0f)) ? Mathf.Max(1, Mathf.FloorToInt((y - (float)padding.vertical + spacing.y + 0.001f) / (cellSize.y + spacing.y))) : int.MaxValue);
		}
		else
		{
			num2 = m_ConstraintCount;
			if (rectChildren.Count > num2)
			{
				num = rectChildren.Count / num2 + ((rectChildren.Count % num2 > 0) ? 1 : 0);
			}
		}
		int num3 = (int)startCorner % 2;
		int num4 = (int)startCorner / 2;
		int num5;
		int num6;
		int num7;
		if (startAxis == Axis.Horizontal)
		{
			num5 = num;
			num6 = Mathf.Clamp(num, 1, rectChildren.Count);
			num7 = Mathf.Clamp(num2, 1, Mathf.CeilToInt((float)rectChildren.Count / (float)num5));
			num6 = (((int)childAlignment % 3 == 1) ? Mathf.Max(num6, num) : num6);
		}
		else
		{
			num5 = num2;
			num7 = Mathf.Clamp(num2, 1, rectChildren.Count);
			num6 = Mathf.Clamp(num, 1, Mathf.CeilToInt((float)rectChildren.Count / (float)num5));
			num7 = (((int)childAlignment / 3 == 1) ? Mathf.Max(num7, num2) : num7);
		}
		Vector2 vector = new Vector2((float)num6 * cellSize.x + (float)(num6 - 1) * spacing.x, (float)num7 * cellSize.y + (float)(num7 - 1) * spacing.y);
		Vector2 vector2 = new Vector2(GetStartOffset(0, vector.x), GetStartOffset(1, vector.y));
		for (int j = 0; j < rectChildren.Count; j++)
		{
			int num8;
			int num9;
			if (startAxis == Axis.Horizontal)
			{
				num8 = j % num5;
				num9 = j / num5;
			}
			else
			{
				num8 = j / num5;
				num9 = j % num5;
			}
			if (num3 == 1)
			{
				num8 = num6 - 1 - num8;
			}
			if (num4 == 1)
			{
				num9 = num7 - 1 - num9;
			}
			SetChildAlongAxis(rectChildren.get_Item(j), 0, vector2.x + (cellSize.get_Item(0) + spacing.get_Item(0)) * (float)num8, cellSize.get_Item(0));
			SetChildAlongAxis(rectChildren.get_Item(j), 1, vector2.y + (cellSize.get_Item(1) + spacing.get_Item(1)) * (float)num9, cellSize.get_Item(1));
		}
	}
}
