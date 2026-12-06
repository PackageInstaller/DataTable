using UnityEngine;

public class UIEmBattlePositionHelper : MonoBehaviour
{
	public int x;

	public int y;

	public float Radius;

	public int Offset;

	public float RadiusScale;

	public float OffsetScale;

	public bool UseHelperData;

	public bool DrawCircle;

	public bool DrawCenter;

	public void Update()
	{
		x = Screen.width;
		y = Screen.height;
		if (RadiusScale > 0f)
		{
			Radius = (int)((float)Screen.height * RadiusScale);
		}
		if (OffsetScale > 0f)
		{
			Offset = (int)((float)Screen.height * OffsetScale);
		}
	}

	public UIEmBattlePositionHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
