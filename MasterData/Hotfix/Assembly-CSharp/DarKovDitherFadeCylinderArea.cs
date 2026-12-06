using System;
using UnityEngine;

[ExecuteInEditMode]
public sealed class DarKovDitherFadeCylinderArea : MonoBehaviour
{
	private static readonly int[] DDFOPJOKEOL = new int[4]
	{
		Shader.PropertyToID("_DitherFadeCylinderOriginRadius1"),
		Shader.PropertyToID("_DitherFadeCylinderOriginRadius2"),
		Shader.PropertyToID("_DitherFadeCylinderOriginRadius3"),
		Shader.PropertyToID("_DitherFadeCylinderOriginRadius4")
	};

	private static readonly int[] HIEFJCPPHAE = new int[4]
	{
		Shader.PropertyToID("_DitherFadeCylinderDirInner1"),
		Shader.PropertyToID("_DitherFadeCylinderDirInner2"),
		Shader.PropertyToID("_DitherFadeCylinderDirInner3"),
		Shader.PropertyToID("_DitherFadeCylinderDirInner4")
	};

	[Range(1f, 4f)]
	public int index = 1;

	public float innerRadius = 10f;

	public float outerRadius = 15f;

	public float gizmoLength = 40f;

	public bool drawGizmos = true;

	[Range(16f, 128f)]
	public int gizmoSegments = 48;

	public Color outerColor = new Color(1f, 0.45f, 0.1f, 0.9f);

	public Color innerColor = new Color(0.1f, 0.8f, 1f, 0.9f);

	private void IFGLOALKJAM(Vector3 OEKBDIEELED, Vector3 KOKKONFAHHP, Vector3 PDOJHIHOJKC, float KKLLNAOJDIL)
	{
		Vector3 vector = OEKBDIEELED + KOKKONFAHHP * KKLLNAOJDIL;
		for (int i = 1; i <= gizmoSegments; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / (float)gizmoSegments;
			Vector3 vector2 = OEKBDIEELED + KOKKONFAHHP * (Mathf.Cos(f) * KKLLNAOJDIL) + PDOJHIHOJKC * (Mathf.Sin(f) * KKLLNAOJDIL);
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
	}

	private void Update()
	{
		IKDALHBFDMJ();
	}

	private static void KDOIMPPAICI(Vector3 AINAKKLMPEA, out Vector3 KOKKONFAHHP, out Vector3 PDOJHIHOJKC)
	{
		Vector3 lhs = ((Mathf.Abs(Vector3.Dot(AINAKKLMPEA, Vector3.up)) > 0.95f) ? Vector3.right : Vector3.up);
		KOKKONFAHHP = Vector3.Cross(lhs, AINAKKLMPEA).normalized;
		PDOJHIHOJKC = Vector3.Cross(AINAKKLMPEA, KOKKONFAHHP).normalized;
	}

	private void OnDrawGizmos()
	{
		if (drawGizmos)
		{
			FGBOKALLJKN(innerRadius, innerColor);
			FGBOKALLJKN(outerRadius, outerColor);
		}
	}

	public void CAKBEDDDAKG(float LNGFPOLKLOJ, float GCDPFPAPGKE)
	{
		outerRadius = Mathf.Max(0.01f, GCDPFPAPGKE);
		innerRadius = Mathf.Clamp(LNGFPOLKLOJ, 0f, outerRadius);
		IKDALHBFDMJ();
	}

	private void IKDALHBFDMJ()
	{
		int num = Mathf.Clamp(index, 1, 4) - 1;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		if (forward.sqrMagnitude < 1E-06f)
		{
			forward = Vector3.forward;
		}
		forward.Normalize();
		Shader.SetGlobalVector(DDFOPJOKEOL[num], new Vector4(position.x, position.y, position.z, outerRadius));
		Shader.SetGlobalVector(HIEFJCPPHAE[num], new Vector4(forward.x, forward.y, forward.z, innerRadius));
	}

	private void FGBOKALLJKN(float KKLLNAOJDIL, Color DEMILDDLMBN)
	{
		if (!(KKLLNAOJDIL <= 0f))
		{
			Vector3 forward = transform.forward;
			if (forward.sqrMagnitude < 1E-06f)
			{
				forward = Vector3.forward;
			}
			forward.Normalize();
			Vector3 position = transform.position;
			Vector3 vector = forward * (gizmoLength * 0.5f);
			Vector3 vector2 = position - vector;
			Vector3 vector3 = position + vector;
			KDOIMPPAICI(forward, out var KOKKONFAHHP, out var PDOJHIHOJKC);
			Gizmos.color = DEMILDDLMBN;
			IFGLOALKJAM(vector2, KOKKONFAHHP, PDOJHIHOJKC, KKLLNAOJDIL);
			IFGLOALKJAM(vector3, KOKKONFAHHP, PDOJHIHOJKC, KKLLNAOJDIL);
			int num = Mathf.Max(1, gizmoSegments / 8);
			for (int i = 0; i < gizmoSegments; i += num)
			{
				float f = (float)Math.PI * 2f * (float)i / (float)gizmoSegments;
				Vector3 vector4 = KOKKONFAHHP * (Mathf.Cos(f) * KKLLNAOJDIL) + PDOJHIHOJKC * (Mathf.Sin(f) * KKLLNAOJDIL);
				Gizmos.DrawLine(vector2 + vector4, vector3 + vector4);
			}
		}
	}

	private void OnValidate()
	{
		index = Mathf.Clamp(index, 1, 4);
		outerRadius = Mathf.Max(0.01f, outerRadius);
		innerRadius = Mathf.Clamp(innerRadius, 0f, outerRadius);
		gizmoLength = Mathf.Max(0.01f, gizmoLength);
		gizmoSegments = Mathf.Clamp(gizmoSegments, 16, 128);
		IKDALHBFDMJ();
	}
}
