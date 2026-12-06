using UnityEngine;

namespace GF2.Battle.Mono;

public class LineBindEffect : MonoBehaviour
{
	private Transform NECHLKGKKIF;

	private Transform LGKOGNDNHKN;

	private LineRenderer[] GDJLJGJDDMK;

	public void NPDMGKJOMDO(Transform CONEILLICCH, Transform JCECOLIPJCB, LineRenderer[] AJIMMKEHFMD)
	{
		NECHLKGKKIF = CONEILLICCH;
		LGKOGNDNHKN = JCECOLIPJCB;
		GDJLJGJDDMK = AJIMMKEHFMD;
	}

	private void LateUpdate()
	{
		if (GDJLJGJDDMK != null)
		{
			Vector3 position = NECHLKGKKIF.position;
			transform.position = position;
			Vector3 position2 = LGKOGNDNHKN.position;
			transform.forward = position2 - position;
			float num = Vector3.Distance(position, position2);
			LineRenderer[] gDJLJGJDDMK = GDJLJGJDDMK;
			foreach (LineRenderer lineRenderer in gDJLJGJDDMK)
			{
				lineRenderer.SetPosition(lineRenderer.positionCount - 1, new Vector3(0f, 0f, num / lineRenderer.transform.localScale.z));
			}
		}
	}

	public LineBindEffect()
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
