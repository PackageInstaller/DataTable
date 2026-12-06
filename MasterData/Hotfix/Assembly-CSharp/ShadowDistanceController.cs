using Cinemachine;
using UnityEngine;

public class ShadowDistanceController : MonoBehaviour
{
	public bool debugMode;

	public float minTargetDistance = 5f;

	public float maxTargetDistance = 15f;

	public float minShadowDistance = 20f;

	public float maxShadowDistance = 30f;

	private const float FJPBLOOANLI = 5f;

	private const float KCBFCJMCDAD = 15f;

	private const float PODBLMKCNPC = 20f;

	private const float CLMBBBHDJGI = 30f;

	private CinemachineVirtualCamera AOJLJCHBIJM;

	public static float KODBICPPLJG(float IMBDBDFDNLH, float OILOJKCGGIM, float FPNGJEBOODP, float ECMJBBNOIIJ, float PMLJNOLGPFD)
	{
		return ECMJBBNOIIJ + (IMBDBDFDNLH - OILOJKCGGIM) * (PMLJNOLGPFD - ECMJBBNOIIJ) / (FPNGJEBOODP - OILOJKCGGIM);
	}

	private void LateUpdate()
	{
		if (AOJLJCHBIJM != null)
		{
			float num = (debugMode ? minTargetDistance : 5f);
			float num2 = (debugMode ? maxTargetDistance : 15f);
			float eCMJBBNOIIJ = (debugMode ? minShadowDistance : 20f);
			float pMLJNOLGPFD = (debugMode ? maxShadowDistance : 30f);
			FAACJNEEKPB.EJEGKPANDLI(KODBICPPLJG(Mathf.Clamp((AOJLJCHBIJM.transform.position - AOJLJCHBIJM.Follow.transform.position).magnitude, num, num2), num, num2, eCMJBBNOIIJ, pMLJNOLGPFD));
		}
	}

	private void Start()
	{
		AOJLJCHBIJM = GetComponentInChildren<CinemachineVirtualCamera>();
	}

	private void OnDisable()
	{
		/*Error: stloc 56 (out-of-bounds)*/;
		/*Error near IL_0002: Invalid branch target*/;
	}

	private void OnDestroy()
	{
		/*Error: stloc 56 (out-of-bounds)*/;
		/*Error near IL_0002: Invalid branch target*/;
	}
}
