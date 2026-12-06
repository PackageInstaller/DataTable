using System;
using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Polygonal")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
public class RotationLimitPolygonal : RotationLimit
{
	[Serializable]
	public class ReachCone
	{
		public Vector3[] tetrahedron;

		public float volume;

		public Vector3 S;

		public Vector3 B;

		public Vector3 o => tetrahedron[0];

		public Vector3 a => tetrahedron[1];

		public Vector3 b => tetrahedron[2];

		public Vector3 c => tetrahedron[3];

		public bool isValid => volume > 0f;

		public void AEFBLOOHDLJ()
		{
			Vector3 lhs = Vector3.Cross(a, b);
			volume = Vector3.Dot(lhs, c) / 6f;
			S = Vector3.Cross(a, b).normalized;
			B = Vector3.Cross(b, c).normalized;
		}

		public ReachCone(Vector3 KAOFDCKDJEA, Vector3 MHHIIMLBKMH, Vector3 CMNKBDMPANO, Vector3 KKAFPAHGAEO)
		{
			tetrahedron = new Vector3[4];
			tetrahedron[0] = KAOFDCKDJEA;
			tetrahedron[1] = MHHIIMLBKMH;
			tetrahedron[2] = CMNKBDMPANO;
			tetrahedron[3] = KKAFPAHGAEO;
			volume = 0f;
			S = Vector3.zero;
			B = Vector3.zero;
		}
	}

	[Serializable]
	public class LimitPoint
	{
		public Vector3 point;

		public float tangentWeight;

		public LimitPoint()
		{
			point = Vector3.forward;
			tangentWeight = 1f;
		}
	}

	[Range(0f, 180f)]
	public float twistLimit = 180f;

	[Range(0f, 3f)]
	public int smoothIterations;

	[HideInInspector]
	public LimitPoint[] points;

	[HideInInspector]
	public Vector3[] P;

	[HideInInspector]
	public ReachCone[] reachCones = new ReachCone[0];

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private Vector3 HGDMGJGPJLJ(Vector3 HFPNIAIPPMH, float JEOBKKJDPFE)
	{
		float num = Vector3.Dot(HFPNIAIPPMH - axis, HFPNIAIPPMH - axis);
		float num2 = 4f * JEOBKKJDPFE * JEOBKKJDPFE / (4f * JEOBKKJDPFE * JEOBKKJDPFE + num);
		return num2 * HFPNIAIPPMH + (1f - num2) * -axis;
	}

	private float JFAGEKNDHAD(int BEHMKEPMCJI)
	{
		if (BEHMKEPMCJI <= 3)
		{
			return 0.1667f;
		}
		return BEHMKEPMCJI switch
		{
			4 => 0.1036f, 
			5 => 0.085f, 
			6 => 0.0773f, 
			7 => 0.07f, 
			_ => 0.0625f, 
		};
	}

	public void NNMIKDKFHLD()
	{
		smoothIterations = Mathf.Clamp(smoothIterations, 0, 3);
		P = new Vector3[points.Length];
		for (int i = 0; i < points.Length; i++)
		{
			P[i] = points[i].point.normalized;
		}
		for (int j = 0; j < smoothIterations; j++)
		{
			P = LEKCPMFKEEL();
		}
		reachCones = new ReachCone[P.Length];
		for (int k = 0; k < reachCones.Length - 1; k++)
		{
			reachCones[k] = new ReachCone(Vector3.zero, axis.normalized, P[k], P[k + 1]);
		}
		reachCones[P.Length - 1] = new ReachCone(Vector3.zero, axis.normalized, P[P.Length - 1], P[0]);
		for (int l = 0; l < reachCones.Length; l++)
		{
			reachCones[l].AEFBLOOHDLJ();
		}
	}

	private Vector3[] LEKCPMFKEEL()
	{
		Vector3[] array = new Vector3[P.Length * 2];
		float num = JFAGEKNDHAD(P.Length);
		for (int i = 0; i < array.Length; i += 2)
		{
			array[i] = DOILOCLLKGB(P[i / 2], 1f);
		}
		for (int j = 1; j < array.Length; j += 2)
		{
			Vector3 vector = Vector3.zero;
			Vector3 zero = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			if (j > 1 && j < array.Length - 2)
			{
				vector = array[j - 2];
				vector2 = array[j + 1];
			}
			else if (j == 1)
			{
				vector = array[array.Length - 2];
				vector2 = array[j + 1];
			}
			else if (j == array.Length - 1)
			{
				vector = array[j - 2];
				vector2 = array[0];
			}
			zero = ((j >= array.Length - 1) ? array[0] : array[j + 1]);
			int num2 = array.Length / points.Length;
			array[j] = 0.5f * (array[j - 1] + zero) + num * points[j / num2].tangentWeight * (zero - vector) + num * points[j / num2].tangentWeight * (array[j - 1] - vector2);
		}
		for (int k = 0; k < array.Length; k++)
		{
			array[k] = HGDMGJGPJLJ(array[k], 1f);
		}
		return array;
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_polygonal.html");
	}

	private void Start()
	{
		if (points.Length < 3)
		{
			JJCAICPEMFB();
		}
		for (int i = 0; i < reachCones.Length; i++)
		{
			if (!reachCones[i].isValid)
			{
				if (smoothIterations <= 0)
				{
					int num = 0;
					num = ((i < reachCones.Length - 1) ? (i + 1) : 0);
					HAJCHPBDPMN("Reach Cone {point " + i + ", point " + num + ", Origin} has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex.");
				}
				else
				{
					HAJCHPBDPMN("One of the Reach Cones in the polygon has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex.");
				}
			}
		}
		axis = axis.normalized;
	}

	private Vector3 DOILOCLLKGB(Vector3 PDHMIFOADMN, float JEOBKKJDPFE)
	{
		float num = Vector3.Dot(axis, PDHMIFOADMN);
		float num2 = 2f * JEOBKKJDPFE * JEOBKKJDPFE / (JEOBKKJDPFE * JEOBKKJDPFE + num);
		return num2 * PDHMIFOADMN + (1f - num2) * -axis;
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private Quaternion DLEMKEOMNHO(Quaternion LLKOLAIIBDB)
	{
		if (LLKOLAIIBDB == Quaternion.identity)
		{
			return LLKOLAIIBDB;
		}
		Vector3 vector = LLKOLAIIBDB * axis;
		int num = JFDLMLHOCEM(vector);
		if (num == -1)
		{
			if (!FBGGNGGLJNB.CLKMPNNGKDJ)
			{
				HAJCHPBDPMN("RotationLimitPolygonal reach cones are invalid.");
			}
			return LLKOLAIIBDB;
		}
		if (Vector3.Dot(reachCones[num].B, vector) > 0f)
		{
			return LLKOLAIIBDB;
		}
		Vector3 rhs = Vector3.Cross(axis, vector);
		vector = Vector3.Cross(-reachCones[num].B, rhs);
		return Quaternion.FromToRotation(LLKOLAIIBDB * axis, vector) * LLKOLAIIBDB;
	}

	protected override Quaternion GBPMELDOJDO(Quaternion LLKOLAIIBDB)
	{
		if (reachCones.Length == 0)
		{
			Start();
		}
		return RotationLimit.BDJNGNCGBAF(DLEMKEOMNHO(LLKOLAIIBDB), axis, MONPOEJPDME, twistLimit);
	}

	public void PCNHEGCKPAC(LimitPoint[] MGGAMAAKFEI)
	{
		if (MGGAMAAKFEI.Length < 3)
		{
			HAJCHPBDPMN("The polygon must have at least 3 Limit Points.");
			return;
		}
		points = MGGAMAAKFEI;
		NNMIKDKFHLD();
	}

	public void JJCAICPEMFB()
	{
		points = new LimitPoint[4];
		for (int i = 0; i < points.Length; i++)
		{
			points[i] = new LimitPoint();
		}
		Quaternion quaternion = Quaternion.AngleAxis(45f, Vector3.right);
		Quaternion quaternion2 = Quaternion.AngleAxis(45f, Vector3.up);
		points[0].point = quaternion * quaternion2 * axis;
		points[1].point = Quaternion.Inverse(quaternion) * quaternion2 * axis;
		points[2].point = Quaternion.Inverse(quaternion) * Quaternion.Inverse(quaternion2) * axis;
		points[3].point = quaternion * Quaternion.Inverse(quaternion2) * axis;
		NNMIKDKFHLD();
	}

	private int JFDLMLHOCEM(Vector3 KAMIBMCMPJA)
	{
		float num = Vector3.Dot(reachCones[0].S, KAMIBMCMPJA);
		for (int i = 0; i < reachCones.Length; i++)
		{
			float num2 = num;
			num = ((i >= reachCones.Length - 1) ? Vector3.Dot(reachCones[0].S, KAMIBMCMPJA) : Vector3.Dot(reachCones[i + 1].S, KAMIBMCMPJA));
			if (num2 >= 0f && num < 0f)
			{
				return i;
			}
		}
		return -1;
	}

	private void IAJOOEPBCPK()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}
}
