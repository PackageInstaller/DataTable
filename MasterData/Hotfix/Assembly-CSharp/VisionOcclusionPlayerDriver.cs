using System;
using UnityEngine;

[ExecuteInEditMode]
public class VisionOcclusionPlayerDriver : MonoBehaviour
{
	private const float NKNKHDOEGAJ = 359f;

	[Header("Vision Shape")]
	public float AlwaysVisibleRadius = 2f;

	public float SpotRadius = 12f;

	[Range(0f, 360f)]
	public float SpotAngleDeg = 90f;

	public float HeightOffset;

	public bool SpotEnable = true;

	public float VisionForwardMaxDegPerSec = 1800f;

	[HideInInspector]
	public Transform OverlaySpotLightTransform;

	[HideInInspector]
	public bool EnableOverlaySpotLight;

	[HideInInspector]
	[Range(1f, 179f)]
	public float OverlaySpotLightAngleDeg = 45f;

	[HideInInspector]
	[Range(0.1f, 50f)]
	public float OverlaySpotLightRadius = 10f;

	[Range(0f, 10f)]
	[HideInInspector]
	public float OverlaySpotLightRadiusFalloff = 2f;

	[Range(0f, 2f)]
	[HideInInspector]
	public float OverlaySpotLightIntensity = 0.8f;

	[HideInInspector]
	[Range(0f, 1f)]
	public float OverlaySpotLightCookieStrength = 0.25f;

	[HideInInspector]
	public bool EnableOverlaySpotLightCookie;

	[Header("XZ Plane Only")]
	public bool flattenToXZ = true;

	[Header("Gizmos Settings")]
	public Color alwaysRadiusColor = new Color(0f, 1f, 0f, 0.2f);

	public Color sectorColor = new Color(1f, 0f, 0f, 0.1f);

	public Color aabbColor = Color.blue;

	public int sectorSmoothness = 32;

	private Vector4 MHHAOKBGIGL;

	private Vector3 LLAGFDLDHGF;

	private Vector3 NCAJNAKLKCL;

	private static VisionOcclusionPlayerDriver HGGBFIJECCL;

	private static readonly int JEPGADBJJID = Shader.PropertyToID("_PlayerPosWS");

	private static readonly int PFLBOMNJAAN = Shader.PropertyToID("_PlayerGroundPlane");

	private static readonly int EENFEDNLBCJ = Shader.PropertyToID("_PlayerForwardWS");

	private static readonly int NJAEMHDIBMF = Shader.PropertyToID("_AlwaysRadius");

	private static readonly int PHGBJFMNDLG = Shader.PropertyToID("_SpotRadius");

	private static readonly int FDKHCANLCKD = Shader.PropertyToID("_SpotAngleDeg");

	private static readonly int HLCHGLDDDDN = Shader.PropertyToID("_SectorAABB");

	public float FKJEGBFOGGG()
	{
		return AlwaysVisibleRadius;
	}

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying)
		{
			Vector3 position = transform.position;
			Vector3 forward = transform.forward;
			if (flattenToXZ)
			{
				forward.y = 0f;
				if (forward.sqrMagnitude < 1E-06f)
				{
					forward = Vector3.forward;
				}
				forward.Normalize();
			}
			MHHAOKBGIGL = JFOBCBMBCJM(position, forward, PGDGABEHHCK(), JABGEKNNHNI());
			LLAGFDLDHGF = position;
			NCAJNAKLKCL = forward;
		}
		Gizmos.color = alwaysRadiusColor;
		Gizmos.DrawSphere(LLAGFDLDHGF, FKJEGBFOGGG());
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(LLAGFDLDHGF, FKJEGBFOGGG());
		LBLFENMEOAN(LLAGFDLDHGF, NCAJNAKLKCL, PGDGABEHHCK(), JABGEKNNHNI());
		JGILFAHKNKO(MHHAOKBGIGL);
	}

	private void OnEnable()
	{
		if (HGGBFIJECCL == null)
		{
			Shader.SetGlobalVector(PFLBOMNJAAN, Vector4.zero);
		}
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCC*/;
		}
	}

	private void JGILFAHKNKO(Vector4 BMIAACKDMFK)
	{
		float x = BMIAACKDMFK.x;
		float y = BMIAACKDMFK.y;
		float z = BMIAACKDMFK.z;
		float w = BMIAACKDMFK.w;
		Vector3 vector = new Vector3(x, LLAGFDLDHGF.y, y);
		Vector3 vector2 = new Vector3(z, LLAGFDLDHGF.y, y);
		Vector3 vector3 = new Vector3(z, LLAGFDLDHGF.y, w);
		Vector3 vector4 = new Vector3(x, LLAGFDLDHGF.y, w);
		Gizmos.color = aabbColor;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector);
	}

	public float PGDGABEHHCK()
	{
		if (SpotEnable)
		{
			return SpotRadius;
		}
		return 0.01f;
	}

	private Vector4 JFOBCBMBCJM(Vector3 OEKBDIEELED, Vector3 KJHBGFCCFCE, float KKLLNAOJDIL, float KDFNOABNCMA)
	{
		KDFNOABNCMA = Mathf.Clamp(KDFNOABNCMA, 0f, 360f);
		if (KDFNOABNCMA <= 0f)
		{
			return new Vector4(OEKBDIEELED.x, OEKBDIEELED.z, OEKBDIEELED.x, OEKBDIEELED.z);
		}
		KKLLNAOJDIL = Mathf.Max(0f, KKLLNAOJDIL);
		if (IKKMPKFDKPD(KDFNOABNCMA))
		{
			return new Vector4(OEKBDIEELED.x - KKLLNAOJDIL, OEKBDIEELED.z - KKLLNAOJDIL, OEKBDIEELED.x + KKLLNAOJDIL, OEKBDIEELED.z + KKLLNAOJDIL);
		}
		Vector3 vector = new Vector3(KJHBGFCCFCE.x, 0f, KJHBGFCCFCE.z).normalized;
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.forward;
		}
		float num = KDFNOABNCMA * 0.5f;
		float num2 = Mathf.Cos(num * ((float)Math.PI / 180f));
		Quaternion quaternion = Quaternion.Euler(0f, 0f - num, 0f);
		Quaternion quaternion2 = Quaternion.Euler(0f, num, 0f);
		Vector3 vector2 = quaternion * vector;
		Vector3 vector3 = quaternion2 * vector;
		Vector3 vector4 = OEKBDIEELED + vector2 * KKLLNAOJDIL;
		Vector3 vector5 = OEKBDIEELED + vector3 * KKLLNAOJDIL;
		Vector3 vector6 = OEKBDIEELED + vector * KKLLNAOJDIL;
		float num3 = Mathf.Min(OEKBDIEELED.x, Mathf.Min(vector4.x, Mathf.Min(vector5.x, vector6.x)));
		float num4 = Mathf.Min(OEKBDIEELED.z, Mathf.Min(vector4.z, Mathf.Min(vector5.z, vector6.z)));
		float num5 = Mathf.Max(OEKBDIEELED.x, Mathf.Max(vector4.x, Mathf.Max(vector5.x, vector6.x)));
		float num6 = Mathf.Max(OEKBDIEELED.z, Mathf.Max(vector4.z, Mathf.Max(vector5.z, vector6.z)));
		float[] array = new float[4] { 0f, 90f, 180f, 270f };
		for (int i = 0; i < array.Length; i++)
		{
			float f = array[i] * ((float)Math.PI / 180f);
			Vector3 vector7 = new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
			if (!(Vector3.Dot(vector, vector7) < num2 - 1E-05f))
			{
				Vector3 vector8 = OEKBDIEELED + vector7 * KKLLNAOJDIL;
				num3 = Mathf.Min(num3, vector8.x);
				num4 = Mathf.Min(num4, vector8.z);
				num5 = Mathf.Max(num5, vector8.x);
				num6 = Mathf.Max(num6, vector8.z);
			}
		}
		return new Vector4(num3, num4, num5, num6);
	}

	private void GCEKJMAJFIP(Vector3 OEKBDIEELED, Vector3 KJHBGFCCFCE, float KKLLNAOJDIL)
	{
		Gizmos.color = sectorColor;
		Vector3 vector = KJHBGFCCFCE;
		vector.y = 0f;
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.forward;
		}
		vector.Normalize();
		Vector3 vector2 = OEKBDIEELED + vector * KKLLNAOJDIL;
		for (int i = 1; i <= sectorSmoothness; i++)
		{
			float y = 360f * (float)i / (float)sectorSmoothness;
			Vector3 vector3 = Quaternion.Euler(0f, y, 0f) * vector;
			Vector3 vector4 = OEKBDIEELED + vector3 * KKLLNAOJDIL;
			Gizmos.DrawLine(vector2, vector4);
			vector2 = vector4;
		}
	}

	private float JABGEKNNHNI()
	{
		if (float.IsNaN(SpotAngleDeg) || float.IsInfinity(SpotAngleDeg))
		{
			return 0f;
		}
		return Mathf.Clamp(SpotAngleDeg, 0f, 360f);
	}

	private void DEKOLBPHDCM()
	{
		if (!(HGGBFIJECCL != this))
		{
			HGGBFIJECCL = null;
			Shader.SetGlobalVector(PFLBOMNJAAN, Vector4.zero);
		}
	}

	private static bool IKKMPKFDKPD(float KDFNOABNCMA)
	{
		return KDFNOABNCMA >= 359f;
	}

	private void LBLFENMEOAN(Vector3 OEKBDIEELED, Vector3 KJHBGFCCFCE, float KKLLNAOJDIL, float KDFNOABNCMA)
	{
		KDFNOABNCMA = Mathf.Clamp(KDFNOABNCMA, 0f, 360f);
		if (KDFNOABNCMA <= 0f)
		{
			return;
		}
		KKLLNAOJDIL = Mathf.Max(0f, KKLLNAOJDIL);
		if (IKKMPKFDKPD(KDFNOABNCMA))
		{
			GCEKJMAJFIP(OEKBDIEELED, KJHBGFCCFCE, KKLLNAOJDIL);
			return;
		}
		float num = KDFNOABNCMA * 0.5f;
		Vector3 vector = Quaternion.Euler(0f, 0f - num, 0f) * KJHBGFCCFCE;
		Vector3 vector2 = Quaternion.Euler(0f, num, 0f) * KJHBGFCCFCE;
		Gizmos.color = sectorColor;
		Gizmos.DrawLine(OEKBDIEELED, OEKBDIEELED + vector * KKLLNAOJDIL);
		Gizmos.DrawLine(OEKBDIEELED, OEKBDIEELED + vector2 * KKLLNAOJDIL);
		Vector3 vector3 = OEKBDIEELED + vector * KKLLNAOJDIL;
		for (int i = 1; i <= sectorSmoothness; i++)
		{
			float num2 = (float)i / (float)sectorSmoothness;
			float y = 0f - num + KDFNOABNCMA * num2;
			Vector3 vector4 = Quaternion.Euler(0f, y, 0f) * KJHBGFCCFCE;
			Vector3 vector5 = OEKBDIEELED + vector4 * KKLLNAOJDIL;
			Gizmos.DrawLine(vector3, vector5);
			vector3 = vector5;
		}
	}

	private void OnDestroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xCC*/;
		}
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		HGGBFIJECCL = this;
		Shader.SetGlobalVector(PFLBOMNJAAN, new Vector4(transform.position.y, 1f, 0f, 0f));
		Vector3 position = transform.position;
		position.y += HeightOffset;
		Vector3 forward = transform.forward;
		if (flattenToXZ)
		{
			forward.y = 0f;
			if (forward.sqrMagnitude < 1E-06f)
			{
				forward = Vector3.forward;
			}
			forward.Normalize();
		}
		Shader.SetGlobalVector(JEPGADBJJID, position);
		Shader.SetGlobalVector(EENFEDNLBCJ, forward);
		Shader.SetGlobalFloat(NJAEMHDIBMF, Mathf.Max(0f, FKJEGBFOGGG()));
		Shader.SetGlobalFloat(PHGBJFMNDLG, Mathf.Max(0f, PGDGABEHHCK()));
		float num = JABGEKNNHNI();
		Shader.SetGlobalFloat(FDKHCANLCKD, num);
		MHHAOKBGIGL = JFOBCBMBCJM(position, forward, PGDGABEHHCK(), num);
		LLAGFDLDHGF = position;
		NCAJNAKLKCL = forward;
		Shader.SetGlobalVector(HLCHGLDDDDN, MHHAOKBGIGL);
	}
}
