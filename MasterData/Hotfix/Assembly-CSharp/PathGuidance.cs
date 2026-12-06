using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PathGuidance : MonoBehaviour
{
	private LineRenderer PAFKJFGCDFD;

	private void Awake()
	{
		PAFKJFGCDFD = gameObject.AddComponent<LineRenderer>();
		PAFKJFGCDFD.alignment = LineAlignment.Local;
		PAFKJFGCDFD.transform.eulerAngles = new Vector3(90f, 0f, 0f);
		PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eMoveLine);
		PAFKJFGCDFD.widthMultiplier = 0.5f;
		PAFKJFGCDFD.startColor = Color.white;
		PAFKJFGCDFD.endColor = Color.white;
		PAFKJFGCDFD.shadowCastingMode = ShadowCastingMode.Off;
		PAFKJFGCDFD.receiveShadows = false;
		PAFKJFGCDFD.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		PAFKJFGCDFD.sortingOrder = 999;
	}

	public PathGuidance()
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

	public void OMHNIADLJKC(IList<Vector3> MJKKFAGFKPA, HNLEPPBJLBO IAFAJMMPIFE, bool JLDANEKNAAH = true)
	{
		PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(IAFAJMMPIFE);
		PAFKJFGCDFD.positionCount = MJKKFAGFKPA.Count;
		for (int i = 0; i < MJKKFAGFKPA.Count; i++)
		{
			PAFKJFGCDFD.SetPosition(i, MJKKFAGFKPA.get_Item(i));
			PAFKJFGCDFD.startColor = (JLDANEKNAAH ? Color.white : Color.gray);
			PAFKJFGCDFD.endColor = (JLDANEKNAAH ? Color.white : Color.gray);
		}
	}

	public void LPGHBBNLIFA(IList<Vector3> MJKKFAGFKPA, HNLEPPBJLBO IAFAJMMPIFE)
	{
		PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(IAFAJMMPIFE);
		List<Vector3> list = AJOOKCLJMAP.BFFCPFJKDBG(MJKKFAGFKPA, 10, 1.8f);
		PAFKJFGCDFD.positionCount = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			PAFKJFGCDFD.SetPosition(i, list.get_Item(i));
		}
	}
}
