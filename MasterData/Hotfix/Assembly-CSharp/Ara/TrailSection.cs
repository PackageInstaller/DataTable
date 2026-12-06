using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ara;

[CreateAssetMenu(menuName = "Ara Trails/Trail Section")]
public class TrailSection : ScriptableObject
{
	[HideInInspector]
	public List<Vector2> vertices;

	public int snapX;

	public int snapY;

	public int Segments => vertices.Count - 1;

	public static int CFNMHOGNGOA(float AANCOLACKNB, int MMMGBIDHJBL, int FFJNBOFAEKN)
	{
		int num = (int)AANCOLACKNB;
		if (MMMGBIDHJBL <= 0)
		{
			return num;
		}
		int num2 = Mathf.FloorToInt(AANCOLACKNB / (float)MMMGBIDHJBL) * MMMGBIDHJBL;
		int num3 = num2 + MMMGBIDHJBL;
		if (num - num2 < FFJNBOFAEKN)
		{
			return num2;
		}
		if (num3 - num < FFJNBOFAEKN)
		{
			return num3;
		}
		return num;
	}

	public void OnEnable()
	{
		if (vertices == null)
		{
			vertices = new List<Vector2>();
			GGEJKAICBED(8);
		}
	}

	public TrailSection()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GGEJKAICBED(int IHFJDBBJPDI)
	{
		vertices.Clear();
		for (int i = 0; i <= IHFJDBBJPDI; i++)
		{
			float f = (float)Math.PI * 2f / (float)IHFJDBBJPDI * (float)i;
			vertices.Add(Mathf.Cos(f) * Vector2.right + Mathf.Sin(f) * Vector2.up);
		}
	}
}
