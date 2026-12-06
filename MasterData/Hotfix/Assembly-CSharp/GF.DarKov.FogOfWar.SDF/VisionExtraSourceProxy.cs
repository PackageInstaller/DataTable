using System;
using UnityEngine;

namespace GF.DarKov.FogOfWar.SDF;

[DisallowMultipleComponent]
public sealed class VisionExtraSourceProxy : MonoBehaviour
{
	private const int BFDEMLMDHIH = 0;

	private const int LIONBJDIKIP = 48;

	[Header("Source")]
	public VisionOcclusionSystem visionSystemOverride;

	public bool enableExtraVision = true;

	[Min(0f)]
	public float radius = 5f;

	private VisionOcclusionSystem LEACKGKPKHB;

	private int PBIKPFAHDPB;

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarg 226 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private static bool HPKKBOOJDJK(Vector3 AEEHMLBOOPB, float DEEFGCFFCMO)
	{
		if (KHJMECKLPGG(AEEHMLBOOPB.x) && KHJMECKLPGG(AEEHMLBOOPB.z) && KHJMECKLPGG(DEEFGCFFCMO))
		{
			return DEEFGCFFCMO > 0f;
		}
		return false;
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarga 226 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GFKKCOMKIPE()
	{
		if (LEACKGKPKHB != null && PBIKPFAHDPB != 0)
		{
			LEACKGKPKHB.OCMFCAJNBCA(PBIKPFAHDPB);
		}
		LEACKGKPKHB = null;
		PBIKPFAHDPB = 0;
	}

	private void NGPPALIPPFG()
	{
		Vector3 position = transform.position;
		VisionOcclusionSystem visionOcclusionSystem = JMAHBDDPNNI();
		DMKADGNKAHF dMKADGNKAHF = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.MFIOGNJJLCB;
		if (!enableExtraVision || visionOcclusionSystem == null || (dMKADGNKAHF != null && dMKADGNKAHF.JOKJKBCBJAG(8005) != 0) || !HPKKBOOJDJK(position, radius))
		{
			GFKKCOMKIPE();
			return;
		}
		if (LEACKGKPKHB != visionOcclusionSystem)
		{
			GFKKCOMKIPE();
		}
		if (PBIKPFAHDPB == 0)
		{
			if (visionOcclusionSystem.MHPJOIHAJAL(position, radius, out var CBFDFEGPHDG))
			{
				LEACKGKPKHB = visionOcclusionSystem;
				PBIKPFAHDPB = CBFDFEGPHDG;
			}
		}
		else if (!LEACKGKPKHB.HLFNMDJIFPD(PBIKPFAHDPB, position, radius))
		{
			LEACKGKPKHB = null;
			PBIKPFAHDPB = 0;
		}
	}

	private void Update()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarga 226 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private VisionOcclusionSystem JMAHBDDPNNI()
	{
		VisionOcclusionSystem visionOcclusionSystem = ((visionSystemOverride != null) ? visionSystemOverride : VisionOcclusionSystem.CPBCCELOMJJ);
		if (!(visionOcclusionSystem != null) || !visionOcclusionSystem.isActiveAndEnabled)
		{
			return null;
		}
		return visionOcclusionSystem;
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldarg 226 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OnDrawGizmosSelected()
	{
		if (KHJMECKLPGG(radius) && !(radius <= 0f))
		{
			Gizmos.color = (enableExtraVision ? new Color(1f, 0.86f, 0.2f, 1f) : new Color(0.45f, 0.45f, 0.45f, 0.85f));
			Vector3 position = transform.position;
			Vector3 vector = position + Vector3.right * radius;
			for (int i = 1; i <= 48; i++)
			{
				float f = (float)Math.PI * 2f * (float)i / 48f;
				Vector3 vector2 = position + new Vector3(Mathf.Cos(f) * radius, 0f, Mathf.Sin(f) * radius);
				Gizmos.DrawLine(vector, vector2);
				vector = vector2;
			}
		}
	}
}
