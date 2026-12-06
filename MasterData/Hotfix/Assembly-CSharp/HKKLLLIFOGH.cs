using CommonFrameWork;
using UnityEngine;

public class HKKLLLIFOGH
{
	private const string PGHNJKDHIPD = "Story/ChapterLine.prefab";

	public HKKLLLIFOGH()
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

	public static GameObject AHCAMGIGAHB(Vector3 POKFJLBOOIH, Vector3 NLOLHHHJNAJ, Transform NMMILDIJDLE)
	{
		POKFJLBOOIH += new Vector3(0f, 0f, -1f);
		NLOLHHHJNAJ += new Vector3(0f, 0f, -1f);
		Vector3 vector = (POKFJLBOOIH + NLOLHHHJNAJ) / 2f;
		float num = ((NLOLHHHJNAJ.y < POKFJLBOOIH.y) ? 1 : (-1));
		Vector3 vector2 = new Vector3(1f, num * 1f, 0f);
		if (Mathf.Abs(POKFJLBOOIH.y - NLOLHHHJNAJ.y) < 0.01f)
		{
			vector2 = Vector3.zero;
		}
		Vector3 vector3 = (1.5f * POKFJLBOOIH + 0.5f * vector) / 2f + vector2 * (vector - POKFJLBOOIH).magnitude * 0.25f;
		Vector3 vector4 = (0.5f * vector + 1.5f * NLOLHHHJNAJ) / 2f - vector2 * (vector - NLOLHHHJNAJ).magnitude * 0.25f;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Story/ChapterLine.prefab");
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		gameObject.transform.localScale = Vector3.one;
		LineRenderer component = gameObject.GetComponent<LineRenderer>();
		component.positionCount = 200;
		int num2 = component.positionCount / 2;
		float num3 = 0f;
		Vector3 vector5 = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < num2; i++)
		{
			vector5 = (1f - num3) * (1f - num3) * POKFJLBOOIH + 2f * (1f - num3) * num3 * vector3 + num3 * num3 * vector;
			component.SetPosition(i, vector5);
			num3 += 1f / (float)num2;
		}
		num3 = 0f;
		vector5 = new Vector3(0f, 0f, 0f);
		for (int j = num2; j < component.positionCount; j++)
		{
			vector5 = (1f - num3) * (1f - num3) * vector + 2f * (1f - num3) * num3 * vector4 + num3 * num3 * NLOLHHHJNAJ;
			component.SetPosition(j, vector5);
			num3 += 1f / (float)num2;
		}
		return gameObject;
	}
}
