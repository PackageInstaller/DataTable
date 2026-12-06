using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DarkSpace;

public class MoveLineMono : MonoBehaviour
{
	private LineRenderer PAFKJFGCDFD;

	public void NKCGFOKCLAK(IList<Vector3> MJKKFAGFKPA, bool JLDANEKNAAH = true, string JOGNMDDPJAE = "CarPointLine_252")
	{
		if (PAFKJFGCDFD == null)
		{
			MKILGDCCFLL(JOGNMDDPJAE);
		}
		PAFKJFGCDFD.positionCount = MJKKFAGFKPA.Count;
		for (int i = 0; i < MJKKFAGFKPA.Count; i++)
		{
			PAFKJFGCDFD.SetPosition(i, MJKKFAGFKPA.get_Item(i));
			PAFKJFGCDFD.startColor = (JLDANEKNAAH ? Color.white : Color.gray);
			PAFKJFGCDFD.endColor = (JLDANEKNAAH ? Color.white : Color.gray);
		}
	}

	public MoveLineMono()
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

	private void MKILGDCCFLL(string JOGNMDDPJAE)
	{
		PAFKJFGCDFD = gameObject.AddComponent<LineRenderer>();
		PAFKJFGCDFD.alignment = LineAlignment.Local;
		PAFKJFGCDFD.transform.eulerAngles = new Vector3(90f, 0f, 0f);
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/Materials/ArrowLine/" + JOGNMDDPJAE + ".mat";
		PAFKJFGCDFD.material = CKABOMNFOLJ.EOOJPPCBNLE<Material>(lJOKKHADJFE);
		PAFKJFGCDFD.widthMultiplier = 0.06f;
		PAFKJFGCDFD.startColor = Color.white;
		PAFKJFGCDFD.endColor = Color.white;
		PAFKJFGCDFD.shadowCastingMode = ShadowCastingMode.Off;
		PAFKJFGCDFD.receiveShadows = false;
		PAFKJFGCDFD.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		PAFKJFGCDFD.sortingOrder = 999;
		PAFKJFGCDFD.numCornerVertices = 3;
	}
}
