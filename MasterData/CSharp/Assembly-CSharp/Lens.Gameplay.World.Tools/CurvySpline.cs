using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

[Serializable]
[ExecuteInEditMode]
public class CurvySpline : MonoBehaviour
{
	private List<CurvySplineSegment> controlPoints = new List<CurvySplineSegment>();

	private Dictionary<CurvySplineSegment, int> controlPointsDic = new Dictionary<CurvySplineSegment, int>();

	public AnimationCurve animationCurve;

	[NonSerialized]
	private bool isInitialize;

	private float m_MaxPointsPerUnit = 8f;

	[NonSerialized]
	private bool isDirty = true;

	private Dictionary<CurvySplineSegment, int> dirtyControlPoints = new Dictionary<CurvySplineSegment, int>();

	private const float MinimalMaxPointsPerUnit = 0.0001f;

	private const float MaxSegmentCacheSize = 1000000f;

	public int CacheDensity = 50;

	private float length = -1f;

	private float[] controlPointsDistances = new float[0];

	public List<CurvySplineSegment> ControlPointsList => controlPoints;

	public int ControlPointCount => controlPoints.Count;

	public float MaxPointsPerUnit
	{
		get
		{
			return m_MaxPointsPerUnit;
		}
		set
		{
			float num = Mathf.Clamp(value, 0.0001f, 1000f);
			if (m_MaxPointsPerUnit != num)
			{
				m_MaxPointsPerUnit = num;
				SetDirtyAll();
			}
		}
	}

	public float Length => length;

	private void Awake()
	{
		isInitialize = false;
	}

	public static CurvySpline Create()
	{
		return new GameObject("Curvy Spline", typeof(CurvySpline)).GetComponent<CurvySpline>();
	}

	private void Initialize()
	{
		if (!isInitialize)
		{
			isInitialize = true;
			SetDirtyAll();
		}
	}

	public void SetDirtyAll()
	{
		isDirty = true;
		length = -1f;
		controlPoints.Clear();
		dirtyControlPoints.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			CurvySplineSegment curvySplineSegment = transform.GetChild(i)?.GetComponent<CurvySplineSegment>();
			curvySplineSegment.gameObject.name = "CP" + (i + 1);
			if (curvySplineSegment != null)
			{
				controlPoints.Add(curvySplineSegment);
				curvySplineSegment.LinkToSpline(this);
			}
		}
		controlPointsDic.Clear();
		for (int j = 0; j < controlPoints.Count; j++)
		{
			controlPointsDic.Add(controlPoints.get_Item(j), j);
		}
		for (int k = 0; k < controlPoints.Count; k++)
		{
			if (!dirtyControlPoints.ContainsKey(controlPoints.get_Item(k)))
			{
				dirtyControlPoints.Add(controlPoints.get_Item(k), 15);
			}
		}
	}

	public void SetDirty(CurvySplineSegment dirtyControlPoint, int dirtyingType, bool left = true, bool right = true)
	{
		if (!controlPointsDic.ContainsKey(dirtyControlPoint))
		{
			return;
		}
		isDirty = true;
		bool flag = (dirtyingType & 1) != 0;
		bool flag2 = (dirtyingType & 2) != 0;
		bool flag3 = (dirtyingType & 4) != 0;
		if (left && (flag | flag2))
		{
			CurvySplineSegment preSegment = GetPreSegment(dirtyControlPoint);
			if (preSegment != null)
			{
				int num = 8;
				if (preSegment.AutoHandles & flag)
				{
					num |= 2;
					num |= 4;
				}
				SetDirty(preSegment, num, left, right: false);
			}
		}
		if (right && (flag | flag3))
		{
			CurvySplineSegment nextSegment = GetNextSegment(dirtyControlPoint);
			if (nextSegment != null)
			{
				int num2 = 0;
				if (nextSegment.AutoHandles & flag)
				{
					num2 |= 2;
					num2 |= 4;
					num2 |= 8;
				}
				if (flag)
				{
					num2 |= 8;
				}
				SetDirty(nextSegment, num2, left: false, right);
			}
		}
		SetDirtyingTypeInter(dirtyControlPoint, dirtyingType);
	}

	public void SetDirtyingTypeInter(CurvySplineSegment Point, int dirtyingType)
	{
		if (dirtyControlPoints.ContainsKey(Point))
		{
			dirtyControlPoints.get_Item(Point) |= dirtyingType;
		}
		else
		{
			dirtyControlPoints.Add(Point, dirtyingType);
		}
	}

	public CurvySplineSegment GetPreSegment(CurvySplineSegment Point)
	{
		if (!controlPointsDic.ContainsKey(Point))
		{
			return null;
		}
		int num = controlPointsDic.get_Item(Point) - 1;
		if (num < 0)
		{
			return null;
		}
		if (controlPoints.Count <= num)
		{
			return null;
		}
		return controlPoints.get_Item(num);
	}

	public CurvySplineSegment GetNextSegment(CurvySplineSegment Point)
	{
		if (!controlPointsDic.ContainsKey(Point))
		{
			return null;
		}
		int num = controlPointsDic.get_Item(Point) + 1;
		if (num >= controlPoints.Count)
		{
			return null;
		}
		return controlPoints.get_Item(num);
	}

	public static Vector3 Bezier(Vector3 T0, Vector3 P0, Vector3 P1, Vector3 T1, float f)
	{
		double num = (double)(0f - P0.x) + 3.0 * (double)T0.x + -3.0 * (double)T1.x + (double)P1.x;
		double num2 = 3.0 * (double)P0.x + -6.0 * (double)T0.x + 3.0 * (double)T1.x;
		double num3 = -3.0 * (double)P0.x + 3.0 * (double)T0.x;
		double num4 = P0.x;
		double num5 = (double)(0f - P0.y) + 3.0 * (double)T0.y + -3.0 * (double)T1.y + (double)P1.y;
		double num6 = 3.0 * (double)P0.y + -6.0 * (double)T0.y + 3.0 * (double)T1.y;
		double num7 = -3.0 * (double)P0.y + 3.0 * (double)T0.y;
		double num8 = P0.y;
		double num9 = (double)(0f - P0.z) + 3.0 * (double)T0.z + -3.0 * (double)T1.z + (double)P1.z;
		double num10 = 3.0 * (double)P0.z + -6.0 * (double)T0.z + 3.0 * (double)T1.z;
		double num11 = -3.0 * (double)P0.z + 3.0 * (double)T0.z;
		double num12 = P0.z;
		float x = (float)(((num * (double)f + num2) * (double)f + num3) * (double)f + num4);
		float y = (float)(((num5 * (double)f + num6) * (double)f + num7) * (double)f + num8);
		float z = (float)(((num9 * (double)f + num10) * (double)f + num11) * (double)f + num12);
		Vector3 result = default;
		result.x = x;
		result.y = y;
		result.z = z;
		return result;
	}

	public static int CalculateCacheSize(int density, float segmentLength, float maxPointsPerUnit)
	{
		return Mathf.FloorToInt(Math.Min(CalculateSamplingPointsPerUnit(density, maxPointsPerUnit) * segmentLength, 999999f)) + 1;
	}

	public static float CalculateSamplingPointsPerUnit(int density, float maxPointsPerUnit)
	{
		int num = Mathf.Clamp(density, 1, 100);
		if (num != density)
		{
			density = num;
		}
		return QuadIn(density - 1, 0.0001f, maxPointsPerUnit, 99f);
	}

	public static float QuadIn(float t, float b, float c, float d)
	{
		return c * (t /= d) * t + b;
	}

	public Vector3 InterpolateByDistance(float distance, Space space = Space.Self)
	{
		return Interpolate(DistanceToTF(distance), space);
	}

	public float? SampleAnimationVurve(float distance)
	{
		if (animationCurve == null)
		{
			return null;
		}
		return animationCurve.Evaluate(distance);
	}

	public Vector3 Interpolate(float tf, Space space = Space.Self)
	{
		CurvySplineSegment curvySplineSegment = TFToSegment(tf, out var localF);
		if ((object)curvySplineSegment != null)
		{
			return curvySplineSegment.Interpolate(localF, space);
		}
		if (space != Space.Self)
		{
			return transform.position;
		}
		return Vector3.zero;
	}

	public Vector3 ToWorldPosition(Vector3 localPosition)
	{
		return transform.TransformPoint(localPosition);
	}

	public CurvySplineSegment TFToSegment(float tf, out float localF, out bool isOnSegmentStart, out bool isOnSegmentEnd, CurvyClamping clamping)
	{
		tf = CurvySplineUtility.ClampTF(tf, clamping);
		int num = controlPoints.Count - 1;
		if (num <= 0)
		{
			localF = 0f;
			isOnSegmentStart = false;
			isOnSegmentEnd = false;
			return null;
		}
		float num2 = tf * (float)num;
		int num3 = (int)num2;
		localF = num2 - (float)num3;
		if (num3 == num)
		{
			num3--;
			localF = 1f;
		}
		isOnSegmentStart = num2 == (float)num3;
		isOnSegmentEnd = tf == 1f;
		if (controlPoints.Count > num3 && num3 >= 0)
		{
			return controlPoints.get_Item(num3);
		}
		return null;
	}

	public CurvySplineSegment TFToSegment(float tf, out float localF, CurvyClamping clamping)
	{
		bool isOnSegmentStart;
		bool isOnSegmentEnd;
		return TFToSegment(tf, out localF, out isOnSegmentStart, out isOnSegmentEnd, clamping);
	}

	public CurvySplineSegment TFToSegment(float tf, out float localF)
	{
		return TFToSegment(tf, out localF, CurvyClamping.Clamp);
	}

	public float DistanceToTF(float distance, CurvyClamping clamping = CurvyClamping.Clamp)
	{
		if (Length == 0f)
		{
			return 0f;
		}
		if (distance == 0f)
		{
			return 0f;
		}
		if (distance == Length)
		{
			return 1f;
		}
		CurvySplineSegment curvySplineSegment = DistanceToSegment(distance, out var localDistance, clamping);
		return ((object)curvySplineSegment != null) ? SegmentToTF(curvySplineSegment, curvySplineSegment.DistanceToLocalF(localDistance)) : 0f;
	}

	public float SegmentToTF(CurvySplineSegment segment, float localF)
	{
		if (!controlPointsDic.ContainsKey(segment))
		{
			return 0f;
		}
		float num = 0f;
		if (controlPoints.Count > 1)
		{
			num = (float)controlPointsDic.get_Item(segment) * 1f / (float)(controlPoints.Count - 1);
		}
		if (controlPoints.Count > 1)
		{
			num += localF / (float)(controlPoints.Count - 1);
			if (num > 1f)
			{
				num = 1f;
			}
		}
		return num;
	}

	public CurvySplineSegment DistanceToSegment(float distance, out float localDistance, CurvyClamping clamping = CurvyClamping.Clamp)
	{
		bool isOnSegmentStart;
		bool isOnSegmentEnd;
		return DistanceToSegment(distance, out localDistance, out isOnSegmentStart, out isOnSegmentEnd, clamping);
	}

	public void Update()
	{
		if (!Application.isPlaying)
		{
			Initialize();
			DoUpdate();
		}
	}

	private void DoUpdate()
	{
		bool flag = false;
		foreach (CurvySplineSegment controlPoint in controlPoints)
		{
			if (controlPoint == null)
			{
				flag = true;
			}
		}
		if (transform.childCount != controlPoints.Count)
		{
			flag = true;
		}
		if (flag)
		{
			SetDirtyAll();
			return;
		}
		if (isDirty)
		{
			isDirty = false;
		}
		foreach (CurvySplineSegment controlPoint2 in controlPoints)
		{
			int num = controlPoint2.CheckIsDirtyMask();
			if (num != 0)
			{
				SetDirty(controlPoint2, num);
			}
		}
		for (int num2 = controlPoints.Count - 1; num2 >= 0; num2--)
		{
			if (!(controlPoints.get_Item(num2) == null) && dirtyControlPoints.ContainsKey(controlPoints.get_Item(num2)))
			{
				controlPoints.get_Item(num2).SetDirty(dirtyControlPoints.get_Item(controlPoints.get_Item(num2)));
			}
		}
		dirtyControlPoints.Clear();
		foreach (CurvySplineSegment controlPoint3 in controlPoints)
		{
			controlPoint3.DoUpdate();
		}
		if (controlPointsDistances.Length != controlPoints.Count)
		{
			Array.Resize(ref controlPointsDistances, controlPoints.Count);
		}
		length = 0f;
		for (int i = 0; i < controlPoints.Count; i++)
		{
			controlPointsDistances[i] = length;
			controlPoints.get_Item(i).Distance = length;
			length += controlPoints.get_Item(i).Length;
		}
	}

	public CurvySplineSegment DistanceToSegment(float distance, out float localDistance, out bool isOnSegmentStart, out bool isOnSegmentEnd, CurvyClamping clamping = CurvyClamping.Clamp)
	{
		distance = CurvySplineUtility.ClampDistance(distance, clamping, Length);
		CurvySplineSegment curvySplineSegment;
		if (controlPoints.Count > 0 && controlPointsDistances.Length != 0)
		{
			int index = CurvySplineUtility.InterpolationSearch(controlPointsDistances, controlPointsDistances.Length, distance);
			curvySplineSegment = ControlPointsList.get_Item(index);
			localDistance = distance - curvySplineSegment.Distance;
			isOnSegmentStart = distance == curvySplineSegment.Distance;
			isOnSegmentEnd = distance == Length;
		}
		else
		{
			curvySplineSegment = null;
			localDistance = -1f;
			isOnSegmentStart = false;
			isOnSegmentEnd = false;
		}
		return curvySplineSegment;
	}

	public CurvySplineSegment InsertAfter(CurvySplineSegment controlPoint, Vector3 position, bool skipRefreshingAndEvents = false, Space space = Space.World)
	{
		GameObject gameObject = new GameObject("CP", typeof(CurvySplineSegment));
		gameObject.name = "CP" + (transform.childCount + 1);
		gameObject.transform.SetParent(transform);
		gameObject.transform.Reset();
		gameObject.transform.position = position;
		CurvySplineSegment component = gameObject.GetComponent<CurvySplineSegment>();
		controlPointsDic.Add(component, controlPoints.Count);
		controlPoints.Add(component);
		component.LinkToSpline(this);
		SetDirty(component, 15);
		return component;
	}
}
