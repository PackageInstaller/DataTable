using UnityEngine;
using UnityEngine.UI;

public class GridLayoutGroupAutoSize : GridLayoutGroup
{
	public GridLayoutGroupAutoSize()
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

	protected override void Start()
	{
		IMGCFDJHIDC();
		base.Start();
	}

	private void IMGCFDJHIDC()
	{
		switch (constraint)
		{
		case Constraint.FixedColumnCount:
		{
			int num3 = ((startCorner == Corner.LowerLeft || startCorner == Corner.UpperLeft) ? padding.left : padding.right);
			float num4 = Mathf.Abs(rectTransform.rect.width - (float)num3) / (float)constraintCount;
			float y = num4 * cellSize.y / cellSize.x;
			cellSize = new Vector2(num4, y);
			break;
		}
		case Constraint.FixedRowCount:
		{
			int num = ((startCorner == Corner.UpperLeft || startCorner == Corner.UpperRight) ? padding.top : padding.bottom);
			float num2 = Mathf.Abs(rectTransform.rect.height - (float)num) / (float)constraintCount;
			float x = num2 * cellSize.x / cellSize.y;
			cellSize = new Vector2(x, num2);
			break;
		}
		}
	}

	protected override void OnEnable()
	{
		IMGCFDJHIDC();
		base.OnEnable();
	}
}
