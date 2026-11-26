using System;
using Cinemachine;
using Cinemachine.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[AddComponentMenu("Cinemachine/DollyTrackPath")]
[SaveDuringPlay]
[DisallowMultipleComponent]
public class DollyTrackPath : CinemachinePathBase
{
	[Serializable]
	[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
	public struct Waypoint
	{
		[Tooltip("Position in path-local space")]
		public Vector3 position;

		[Tooltip("Defines the roll of the path at this waypoint.  The other orientation axes are inferred from the tangent and world up.")]
		public float roll;

		[Tooltip("Look at position")]
		public Vector3 lookAtPos;

		[Tooltip("Speed at this waypoint")]
		public float speed;

		public float lookAtSmooth;
	}

	[Tooltip("If checked, then the path ends are joined to form a continuous loop.")]
	public bool m_Looped;

	[Tooltip("The waypoints that define the path.  They will be interpolated using a bezier curve.")]
	public Waypoint[] m_Waypoints = Array.Empty<Waypoint>();

	internal Waypoint[] m_ControlPoints1;

	internal Waypoint[] m_ControlPoints2;

	private bool m_IsLoopedCache;

	public override float MinPos => 0f;

	public override float MaxPos
	{
		get
		{
			int num = m_Waypoints.Length - 1;
			if (num < 1)
			{
				return 0f;
			}
			return m_Looped ? (num + 1) : num;
		}
	}

	public override bool Looped => m_Looped;

	public override int DistanceCacheSampleStepsPerSegment => m_Resolution;

	public Waypoint[] ControlPoints1 => m_ControlPoints1;

	public Waypoint[] ControlPoints2 => m_ControlPoints2;

	private void OnValidate()
	{
		InvalidateDistanceCache();
	}

	private void Reset()
	{
		m_Looped = false;
		m_Waypoints = new Waypoint[2]
		{
			new Waypoint
			{
				position = new Vector3(0f, 0f, -5f),
				speed = 1f,
				lookAtSmooth = 0.1f
			},
			new Waypoint
			{
				position = new Vector3(0f, 0f, 5f),
				speed = 1f,
				lookAtSmooth = 0.1f
			}
		};
		m_Appearance = new Appearance();
		InvalidateDistanceCache();
	}

	public override void InvalidateDistanceCache()
	{
		base.InvalidateDistanceCache();
		m_ControlPoints1 = null;
		m_ControlPoints2 = null;
	}

	public void UpdateControlPoints()
	{
		int num = ((m_Waypoints != null) ? m_Waypoints.Length : 0);
		if (num > 1 && (Looped != m_IsLoopedCache || m_ControlPoints1 == null || m_ControlPoints1.Length != num || m_ControlPoints2 == null || m_ControlPoints2.Length != num))
		{
			Vector4[] ctrl = new Vector4[num];
			Vector4[] ctrl2 = new Vector4[num];
			Vector4[] knot = new Vector4[num];
			for (int i = 0; i < num; i++)
			{
				knot[i] = new Vector4(m_Waypoints[i].position.x, m_Waypoints[i].position.y, m_Waypoints[i].position.z, m_Waypoints[i].roll);
			}
			if (Looped)
			{
				SplineHelpers.ComputeSmoothControlPointsLooped(ref knot, ref ctrl, ref ctrl2);
			}
			else
			{
				SplineHelpers.ComputeSmoothControlPoints(ref knot, ref ctrl, ref ctrl2);
			}
			m_ControlPoints1 = new Waypoint[num];
			m_ControlPoints2 = new Waypoint[num];
			for (int j = 0; j < num; j++)
			{
				m_ControlPoints1[j] = new Waypoint
				{
					position = new Vector3(ctrl[j].x, ctrl[j].y, ctrl[j].z),
					roll = ctrl[j].w,
					lookAtPos = m_Waypoints[j].lookAtPos,
					speed = m_Waypoints[j].speed
				};
				m_ControlPoints2[j] = new Waypoint
				{
					position = new Vector3(ctrl2[j].x, ctrl2[j].y, ctrl2[j].z),
					roll = ctrl2[j].w,
					lookAtPos = m_Waypoints[j].lookAtPos,
					speed = m_Waypoints[j].speed
				};
			}
			m_IsLoopedCache = Looped;
		}
	}

	private float GetBoundingIndices(float pos, out int indexA, out int indexB)
	{
		pos = StandardizePos(pos);
		int num = m_Waypoints.Length;
		if (num < 2)
		{
			indexA = (indexB = 0);
		}
		else
		{
			indexA = Mathf.FloorToInt(pos);
			if (indexA >= num)
			{
				pos -= MaxPos;
				indexA = 0;
			}
			indexB = indexA + 1;
			if (indexB == num)
			{
				if (Looped)
				{
					indexB = 0;
				}
				else
				{
					indexB--;
					indexA--;
				}
			}
		}
		return pos;
	}

	public override Vector3 EvaluateLocalPosition(float pos)
	{
		Vector3 result = Vector3.zero;
		if (m_Waypoints.Length != 0)
		{
			UpdateControlPoints();
			pos = GetBoundingIndices(pos, out var indexA, out var indexB);
			result = ((indexA != indexB) ? SplineHelpers.Bezier3(pos - (float)indexA, m_Waypoints[indexA].position, m_ControlPoints1[indexA].position, m_ControlPoints2[indexA].position, m_Waypoints[indexB].position) : m_Waypoints[indexA].position);
		}
		return result;
	}

	public override Vector3 EvaluateLocalTangent(float pos)
	{
		Vector3 result = Vector3.forward;
		if (m_Waypoints.Length > 1)
		{
			UpdateControlPoints();
			pos = GetBoundingIndices(pos, out var indexA, out var indexB);
			if (!Looped && indexA == m_Waypoints.Length - 1)
			{
				indexA--;
			}
			result = SplineHelpers.BezierTangent3(pos - (float)indexA, m_Waypoints[indexA].position, m_ControlPoints1[indexA].position, m_ControlPoints2[indexA].position, m_Waypoints[indexB].position);
		}
		return result;
	}

	public override Quaternion EvaluateLocalOrientation(float pos)
	{
		Quaternion result = Quaternion.identity;
		if (m_Waypoints.Length != 0)
		{
			pos = GetBoundingIndices(pos, out var indexA, out var indexB);
			float angle;
			if (indexA == indexB)
			{
				angle = m_Waypoints[indexA].roll;
			}
			else
			{
				UpdateControlPoints();
				angle = SplineHelpers.Bezier1(pos - (float)indexA, m_Waypoints[indexA].roll, m_ControlPoints1[indexA].roll, m_ControlPoints2[indexA].roll, m_Waypoints[indexB].roll);
			}
			Vector3 vector = EvaluateLocalTangent(pos);
			if (!vector.AlmostZero())
			{
				result = Quaternion.LookRotation(vector) * RollAroundForward(angle);
			}
		}
		return result;
	}

	public float EvaluateSpeed(float pos)
	{
		if (m_Waypoints == null || m_Waypoints.Length == 0)
		{
			return 1f;
		}
		GetBoundingIndices(pos, out var indexA, out var _);
		float speed = m_Waypoints[indexA].speed;
		if (!(speed > 0f))
		{
			return 1f;
		}
		return speed;
	}

	public Vector3 EvaluateLocalLookAt(float pos)
	{
		if (m_Waypoints == null || m_Waypoints.Length == 0)
		{
			return Vector3.zero;
		}
		GetBoundingIndices(pos, out var indexA, out var _);
		return m_Waypoints[indexA].lookAtPos;
	}

	public Vector3 EvaluateLookAt(float pos)
	{
		return transform.TransformPoint(EvaluateLocalLookAt(pos));
	}

	public float EvaluateLookAtSmooth(float pos)
	{
		if (m_Waypoints == null || m_Waypoints.Length == 0)
		{
			return 0.1f;
		}
		GetBoundingIndices(pos, out var indexA, out var _);
		return m_Waypoints[indexA].lookAtSmooth;
	}

	private static Quaternion RollAroundForward(float angle)
	{
		float f = angle * 0.5f * (MathF.PI / 180f);
		return new Quaternion(0f, 0f, Mathf.Sin(f), Mathf.Cos(f));
	}
}
