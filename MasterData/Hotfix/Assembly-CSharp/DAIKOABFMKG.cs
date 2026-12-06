using UnityEngine;
using UnityEngine.UI;

internal class DAIKOABFMKG
{
	public Vector2 GFHFCBKAKOG;

	public Color DEMILDDLMBN;

	public float FGCMPAFPBJP;

	public float KLCPEBDGJAM;

	public DAIKOABFMKG()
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

	public void CFMCIMDBIND(VertexHelper IMKMEEMFBJP, Vector4 GOKNMDIDKNB)
	{
		int currentVertCount = IMKMEEMFBJP.currentVertCount;
		IMKMEEMFBJP.AddVert(new Vector3(GFHFCBKAKOG.x, GFHFCBKAKOG.y), DEMILDDLMBN, new Vector2(GOKNMDIDKNB.x, GOKNMDIDKNB.y));
		IMKMEEMFBJP.AddVert(new Vector3(GFHFCBKAKOG.x, GFHFCBKAKOG.y + KLCPEBDGJAM), DEMILDDLMBN, new Vector2(GOKNMDIDKNB.x, GOKNMDIDKNB.w));
		IMKMEEMFBJP.AddVert(new Vector3(GFHFCBKAKOG.x + FGCMPAFPBJP, GFHFCBKAKOG.y + KLCPEBDGJAM), DEMILDDLMBN, new Vector2(GOKNMDIDKNB.z, GOKNMDIDKNB.w));
		IMKMEEMFBJP.AddVert(new Vector3(GFHFCBKAKOG.x + FGCMPAFPBJP, GFHFCBKAKOG.y), DEMILDDLMBN, new Vector2(GOKNMDIDKNB.z, GOKNMDIDKNB.y));
		IMKMEEMFBJP.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		IMKMEEMFBJP.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}
}
