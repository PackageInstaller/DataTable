using System;
using CommonFrameWork;
using UnityEngine;

namespace GF.DarKov.FogOfWar;

public class DarKovFOWDebugger : MonoBehaviour
{
	[Header("Refs")]
	public DarKovFOWSystem System;

	public Transform Probe;

	[Header("Probe Move (XZ)")]
	public bool EnableDebugMovement;

	public float MoveSpeed = 6f;

	public float RotateSpeedDeg = 180f;

	public KeyCode FasterKey = KeyCode.LeftShift;

	[Header("Config Override (optional)")]
	public float Radius = 10f;

	[Range(1f, 360f)]
	public float FovDeg = 120f;

	public float YawOffsetDeg;

	[Header("Debug Draw")]
	public bool DrawInGameView = true;

	public bool DrawArc = true;

	public float Y = 0.05f;

	public float MaxDrawDistance = 9999f;

	public bool DrawSegmentBoundRays = true;

	public bool DrawBrokenEdges;

	public bool DrawVertexDots;

	[Header("Unoccluded Arc (Miss Part)")]
	public bool DrawUnoccludedArc = true;

	[Range(0.1f, 5f)]
	public float MissArcStepDeg = 0.5f;

	[Range(0.01f, 2f)]
	public float CoveredAngleEpsDeg = 0.25f;

	private GDAEJIJCEHM KGFINPJJKPJ;

	public string navmeshSegmentsPath;

	private bool ONIIGMMIDFN(IPEDLAJPMKD[] CAEJPILLHOL, int CCFNJIAIHMB, float OHIPLHDLPNE, float BGNCEBKPBPL, float ILLPAJIHBBE)
	{
		float gIANBBJADPH = Mathf.DeltaAngle(OHIPLHDLPNE, BGNCEBKPBPL);
		for (int i = 0; i < CCFNJIAIHMB - 1; i++)
		{
			uint nOIONHMEMJM = CAEJPILLHOL[i].NOIONHMEMJM;
			uint nOIONHMEMJM2 = CAEJPILLHOL[i + 1].NOIONHMEMJM;
			if (nOIONHMEMJM != 0 && nOIONHMEMJM == nOIONHMEMJM2)
			{
				float lLJFHBMOEID = CAEJPILLHOL[i].LLJFHBMOEID;
				float lLJFHBMOEID2 = CAEJPILLHOL[i + 1].LLJFHBMOEID;
				if (ELHAEBGFFID(gIANBBJADPH, lLJFHBMOEID, lLJFHBMOEID2, ILLPAJIHBBE))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void PFBJOIIHGNN()
	{
		if (System != null)
		{
			System.JDBIBFEOOAC(Probe.position, Radius);
		}
	}

	private void PKGIOCJDCPP(Vector3 FPCBBCBABEO, float OHIPLHDLPNE, float OGGOMBMLIJF, float KKLLNAOJDIL, IPEDLAJPMKD[] CAEJPILLHOL, int CCFNJIAIHMB)
	{
		float num = Mathf.Clamp(OGGOMBMLIJF * 0.5f, 0.01f, 180f);
		float num2 = OHIPLHDLPNE - num;
		float num3 = OHIPLHDLPNE + num;
		float num4 = Mathf.Max(0.1f, MissArcStepDeg);
		int num5 = Mathf.Max(1, Mathf.CeilToInt((num3 - num2) / num4));
		Color color = new Color(0.2f, 0.6f, 1f, 0.4f);
		Color color2 = new Color(1f, 1f, 1f, 0.25f);
		bool flag = false;
		Vector3 vector = default;
		for (int i = 0; i <= num5; i++)
		{
			float t = (float)i / (float)num5;
			float num6 = Mathf.Lerp(num2, num3, t);
			bool flag2 = CAEJPILLHOL == null || CCFNJIAIHMB <= 1 || !ONIIGMMIDFN(CAEJPILLHOL, CCFNJIAIHMB, OHIPLHDLPNE, num6, CoveredAngleEpsDeg);
			float f = num6 * ((float)Math.PI / 180f);
			Vector3 vector2 = FPCBBCBABEO + new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * KKLLNAOJDIL;
			if (!flag)
			{
				if (flag2)
				{
					flag = true;
					Gizmos.color = color2;
					Gizmos.DrawLine(FPCBBCBABEO, vector2);
				}
			}
			else if (flag2)
			{
				Gizmos.color = color;
				Gizmos.DrawLine(vector, vector2);
			}
			else
			{
				Gizmos.color = color2;
				Gizmos.DrawLine(FPCBBCBABEO, vector);
				flag = false;
			}
			vector = vector2;
		}
		if (flag)
		{
			Gizmos.color = color2;
			Gizmos.DrawLine(FPCBBCBABEO, vector);
		}
	}

	private static bool ELHAEBGFFID(float GIANBBJADPH, float JFCLCGEAGBI, float CALJLCJCLLJ, float DLMFDOHCLNF)
	{
		if (JFCLCGEAGBI > CALJLCJCLLJ)
		{
			float num = JFCLCGEAGBI;
			JFCLCGEAGBI = CALJLCJCLLJ;
			CALJLCJCLLJ = num;
		}
		if (GIANBBJADPH >= JFCLCGEAGBI - DLMFDOHCLNF)
		{
			return GIANBBJADPH <= CALJLCJCLLJ + DLMFDOHCLNF;
		}
		return false;
	}

	public void LIKIMNPFLCH()
	{
		FOWSegmentsAsset fOWSegmentsAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<FOWSegmentsAsset>(navmeshSegmentsPath);
		if (fOWSegmentsAsset != null && System != null)
		{
			System.MDAOHIPNFKD(fOWSegmentsAsset.Segments);
		}
	}

	private void OnEnable()
	{
		if (!(System == null) && !(Probe == null))
		{
			KGFINPJJKPJ = System.JKAEEABGCJL(Probe.position, Radius, DarKovFOWSystem.IKMHCFMNKBD(Probe) + YawOffsetDeg, FovDeg);
		}
	}

	private void OnDrawGizmos()
	{
		if (!DrawInGameView || System == null || Probe == null || !System.MJEHIOIJMED(out var FIMLDNPMIAJ, out var KBNPPGJCNMD, out var CCFNJIAIHMB))
		{
			return;
		}
		Vector3 vector = FIMLDNPMIAJ;
		vector.y = Probe.position.y + Y;
		float num = DarKovFOWSystem.IKMHCFMNKBD(Probe) + YawOffsetDeg;
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(vector, 0.08f);
		Gizmos.color = Color.cyan;
		Gizmos.DrawLine(vector, vector + Probe.forward.normalized * 1f);
		if (KBNPPGJCNMD == null || CCFNJIAIHMB <= 0)
		{
			if (DrawUnoccludedArc && DrawArc)
			{
				PKGIOCJDCPP(vector, num, FovDeg, Radius, null, 0);
			}
			return;
		}
		if (DrawSegmentBoundRays)
		{
			Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
			for (int i = 0; i < CCFNJIAIHMB; i++)
			{
				ref IPEDLAJPMKD reference = ref KBNPPGJCNMD[i];
				float num2 = reference.DFKCKONFBEC;
				if (!(num2 <= 0.001f))
				{
					if (num2 > MaxDrawDistance)
					{
						num2 = MaxDrawDistance;
					}
					float f = (num + reference.LLJFHBMOEID) * ((float)Math.PI / 180f);
					Vector3 to = vector + new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * num2;
					Gizmos.DrawLine(vector, to);
				}
			}
		}
		if (!DrawArc)
		{
			return;
		}
		for (int j = 0; j < CCFNJIAIHMB - 1; j++)
		{
			ref IPEDLAJPMKD reference2 = ref KBNPPGJCNMD[j];
			ref IPEDLAJPMKD reference3 = ref KBNPPGJCNMD[j + 1];
			uint nOIONHMEMJM = reference2.NOIONHMEMJM;
			uint nOIONHMEMJM2 = reference3.NOIONHMEMJM;
			float num3 = Mathf.Min(reference2.DFKCKONFBEC, MaxDrawDistance);
			float num4 = Mathf.Min(reference3.DFKCKONFBEC, MaxDrawDistance);
			float f2 = (num + reference2.LLJFHBMOEID) * ((float)Math.PI / 180f);
			float f3 = (num + reference3.LLJFHBMOEID) * ((float)Math.PI / 180f);
			Vector3 vector2 = vector + new Vector3(Mathf.Sin(f2), 0f, Mathf.Cos(f2)) * num3;
			Vector3 vector3 = vector + new Vector3(Mathf.Sin(f3), 0f, Mathf.Cos(f3)) * num4;
			if (nOIONHMEMJM != 0 && nOIONHMEMJM == nOIONHMEMJM2)
			{
				Gizmos.color = new Color(0f, 1f, 0f, 0.9f);
				Gizmos.DrawLine(vector2, vector3);
				if (DrawVertexDots)
				{
					Gizmos.DrawSphere(vector2, 0.03f);
					if (j == CCFNJIAIHMB - 2)
					{
						Gizmos.DrawSphere(vector3, 0.03f);
					}
				}
			}
			else if (DrawBrokenEdges)
			{
				Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
				Gizmos.DrawLine(vector2, vector3);
			}
		}
		if (DrawUnoccludedArc)
		{
			PKGIOCJDCPP(vector, num, FovDeg, Radius, KBNPPGJCNMD, CCFNJIAIHMB);
		}
	}

	private void Update()
	{
		if (!(System == null) && !(Probe == null) && KGFINPJJKPJ != null)
		{
			KGFINPJJKPJ.BMPKMJAHGJB = Probe.position;
			KGFINPJJKPJ.EAEOCKOMKAO = Radius;
			KGFINPJJKPJ.CKPOOPLNFIO = DarKovFOWSystem.IKMHCFMNKBD(Probe) + YawOffsetDeg;
			KGFINPJJKPJ.ACJGEPGAMBI = FovDeg;
		}
	}
}
