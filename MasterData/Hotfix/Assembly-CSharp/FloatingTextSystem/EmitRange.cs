using System;
using UnityEngine;

namespace FloatingTextSystem;

[Serializable]
public class EmitRange
{
	public IGDGPOBHPPE type;

	public Vector2 size;

	public Vector2 offset;

	public Vector2 EPDMBBHCJCJ()
	{
		switch (type)
		{
		case IGDGPOBHPPE.Circle:
		{
			int num5 = UnityEngine.Random.Range(0, 360);
			float num6 = UnityEngine.Random.Range(0f, size.x);
			return offset + new Vector2(Mathf.Sin((float)num5 * ((float)Math.PI / 180f)), Mathf.Cos((float)num5 * ((float)Math.PI / 180f))) * num6;
		}
		case IGDGPOBHPPE.Rectangle:
		{
			float num3 = size.x * 0.5f;
			float num4 = size.y * 0.5f;
			return offset + new Vector2(UnityEngine.Random.Range(0f - num3, num3), UnityEngine.Random.Range(0f - num4, num4));
		}
		case IGDGPOBHPPE.Sector:
		{
			float num = UnityEngine.Random.Range(0f, size.x);
			int num2 = UnityEngine.Random.Range(90 - (int)(size.y / 2f), 90 + (int)(size.y / 2f));
			return offset + new Vector2(Mathf.Sin((float)num2 * ((float)Math.PI / 180f)), Mathf.Cos((float)num2 * ((float)Math.PI / 180f))) * num;
		}
		default:
			return offset;
		}
	}

	public EmitRange()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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
