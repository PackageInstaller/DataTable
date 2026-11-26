using System;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class CurvySplineSegment : MonoBehaviour
{
	private CurvySpline mSpline;

	private bool dirty = true;

	[SerializeField]
	private bool m_AutoHandles = true;

	[SerializeField]
	private float m_AutoHandleDistance = 0.39f;

	[SerializeField]
	private Vector3 m_HandleIn = CurvySplineSegmentDefaultValues.HandleIn;

	[SerializeField]
	private Vector3 m_HandleOut = CurvySplineSegmentDefaultValues.HandleOut;

	[NonSerialized]
	public Vector3[] Approximation = new Vector3[0];

	[NonSerialized]
	public float[] ApproximationDistances = new float[0];

	private Bounds? mBounds;

	private static readonly Plane[] gizomTestCameraPlanes = new Plane[6];

	private static Vector3 gizomTestCamearPosition;

	private static Vector3 gizomTestCameraForward;

	private static float gizomTestFov;

	private static float gizomTestPixelWidth;

	private static float gizomTestPixelHeight;

	public static float GizmoControlPointSize = 0.15f;

	private Vector3 threadSafeLocalPosition;

	private Vector3 threadSafeNextCpLocalPosition;

	private Vector3 cachedNextControlPointHandleIn;

	private Transform cachedTransform => gameObject.transform;

	public CurvySpline Spline => mSpline;

	public Vector3 HandleIn
	{
		get
		{
			return m_HandleIn;
		}
		set
		{
			Vector3 vector = CurvySplineUtility.SnapPrecision(value, 3);
			if (m_HandleIn != vector)
			{
				m_HandleIn = vector;
				Spline.SetDirty(this, 2);
			}
		}
	}

	public Vector3 HandleOut
	{
		get
		{
			return m_HandleOut;
		}
		set
		{
			Vector3 vector = CurvySplineUtility.SnapPrecision(value, 3);
			if (m_HandleOut != vector)
			{
				m_HandleOut = vector;
				Spline.SetDirty(this, 12);
			}
		}
	}

	public Vector3 HandleInPosition
	{
		get
		{
			return cachedTransform.position + Spline.transform.rotation * HandleIn;
		}
		set
		{
			HandleIn = Spline.transform.InverseTransformDirection(value - cachedTransform.position);
		}
	}

	public Vector3 HandleOutPosition
	{
		get
		{
			return cachedTransform.position + Spline.transform.rotation * HandleOut;
		}
		set
		{
			HandleOut = Spline.transform.InverseTransformDirection(value - cachedTransform.position);
		}
	}

	public bool AutoHandles
	{
		get
		{
			return m_AutoHandles;
		}
		set
		{
			if (SetAutoHandles(value))
			{
				Spline.SetDirty(this, 14);
			}
		}
	}

	public float AutoHandleDistance
	{
		get
		{
			return m_AutoHandleDistance;
		}
		set
		{
			if (m_AutoHandleDistance != value)
			{
				float num = Mathf.Clamp01(value);
				if (m_AutoHandleDistance != num)
				{
					m_AutoHandleDistance = num;
					Spline.SetDirty(this, 14);
				}
			}
		}
	}

	public Bounds Bounds
	{
		get
		{
			if (!mBounds.HasValue)
			{
				Bounds value;
				if (Approximation.Length == 0)
				{
					value = new Bounds(cachedTransform.position, Vector3.zero);
				}
				else
				{
					Matrix4x4 localToWorldMatrix = Spline.transform.localToWorldMatrix;
					value = new Bounds(localToWorldMatrix.MultiplyPoint3x4(Approximation[0]), Vector3.zero);
					int num = Approximation.Length;
					for (int i = 1; i < num; i++)
					{
						value.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(Approximation[i]));
					}
				}
				mBounds = value;
			}
			return mBounds.Value;
		}
	}

	public float Length { get; private set; }

	public float Distance { get; internal set; }

	public void LinkToSpline(CurvySpline spline)
	{
		mSpline = spline;
	}

	private bool SetAutoHandles(bool newValue)
	{
		if (m_AutoHandles != newValue)
		{
			m_AutoHandles = newValue;
			return true;
		}
		return false;
	}

	private void OnDrawGizmos()
	{
		doGizmos(selected: false);
	}

	private void doGizmos(bool selected)
	{
		Camera current = Camera.current;
		int pixelWidth = current.pixelWidth;
		int pixelHeight = current.pixelHeight;
		Transform transform = current.transform;
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 vector = default;
		vector.x = 0f;
		vector.y = 0f;
		vector.z = 1f;
		Vector3 vector2 = rotation * vector;
		vector.x = 1f;
		vector.y = 0f;
		vector.z = 0f;
		Vector3 cameraXDirection = rotation * vector;
		Bounds bounds = Bounds;
		if (gizomTestCamearPosition != position || gizomTestCameraForward != vector2 || gizomTestPixelWidth != (float)pixelWidth || gizomTestPixelHeight != (float)pixelHeight || gizomTestFov != current.fieldOfView)
		{
			gizomTestCamearPosition = position;
			gizomTestCameraForward = vector2;
			gizomTestPixelWidth = pixelWidth;
			gizomTestPixelHeight = pixelHeight;
			gizomTestFov = current.fieldOfView;
			GeometryUtility.CalculateFrustumPlanes(current, gizomTestCameraPlanes);
		}
		if (GeometryUtility.TestPlanesAABB(gizomTestCameraPlanes, bounds))
		{
			Transform transform2 = Spline.transform;
			Vector3 localScale = transform2.localScale;
			Vector3 vector3 = default;
			vector3.x = 1f / localScale.x;
			vector3.y = 1f / localScale.y;
			vector3.z = 1f / localScale.z;
			Color color = (selected ? new Color(0.6f, 0.15f, 0.68f) : new Color(0.71f, 0.71f, 0.71f));
			Vector3 position2 = base.transform.position;
			float cameraCenterWidth = (float)pixelWidth * 0.5f;
			float cameraCenterHeight = (float)pixelHeight * 0.5f;
			float num = 0.5f;
			if (1 != 0)
			{
				Gizmos.color = color;
				float radius = GetHandleSize(position2, current, cameraCenterWidth, cameraCenterHeight, position, vector2, cameraXDirection) * (selected ? 1f : 0.7f) * GizmoControlPointSize;
				Gizmos.DrawSphere(position2, radius);
				Matrix4x4 matrix = Gizmos.matrix;
				Gizmos.matrix = transform2.localToWorldMatrix;
				float num2 = Mathf.Clamp(Subtraction(position, bounds.ClosestPoint(position)).magnitude, 1f, 3000f) / 3000f;
				num2 = ((num2 < 0.01f) ? SineOut(num2, 0f, 1f) : QuintOut(num2, 0f, 1f));
				float num3 = Mathf.Clamp(Length * num * 0.1f / num2, 1f, 10000f);
				DrawGizmoLines(1f / num3);
				Gizmos.matrix = matrix;
			}
		}
	}

	public void DoUpdate()
	{
		if (dirty)
		{
			refreshCurveCache();
			dirty = false;
		}
	}

	private void DrawGizmoLines(float stepSize)
	{
		Vector3 vector = threadSafeLocalPosition;
		for (float num = 0f; num < 1f; num += stepSize)
		{
			Vector3 vector2 = CurvySpline.Bezier(Addition(threadSafeLocalPosition, HandleOut), threadSafeLocalPosition, threadSafeNextCpLocalPosition, Addition(threadSafeNextCpLocalPosition, cachedNextControlPointHandleIn), num);
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
		Vector3 to = threadSafeNextCpLocalPosition;
		Gizmos.DrawLine(vector, to);
	}

	public float GetHandleSize(Vector3 position, Camera camera, float cameraCenterWidth, float cameraCenterHeight, Vector3 cameraPosition, Vector3 cameraZDirection, Vector3 cameraXDirection)
	{
		float num = (position.x - cameraPosition.x) * cameraZDirection.x + (position.y - cameraPosition.y) * cameraZDirection.y + (position.z - cameraPosition.z) * cameraZDirection.z;
		Vector3 position2 = default;
		position2.x = cameraPosition.x + cameraZDirection.x * num + cameraXDirection.x;
		position2.y = cameraPosition.y + cameraZDirection.y * num + cameraXDirection.y;
		position2.z = cameraPosition.z + cameraZDirection.z * num + cameraXDirection.z;
		Vector3 vector = camera.WorldToScreenPoint(position2, Camera.MonoOrStereoscopicEye.Mono);
		float num2 = cameraCenterWidth - vector.x;
		float num3 = cameraCenterHeight - vector.y;
		return 80f / (float)Math.Sqrt(num2 * num2 + num3 * num3);
	}

	public static Vector3 Addition(Vector3 a, Vector3 b)
	{
		a.x += b.x;
		a.y += b.y;
		a.z += b.z;
		return a;
	}

	public void SetBezierHandleOut(Vector3 position, Space space = Space.Self)
	{
		if (space == Space.Self)
		{
			HandleOut = position;
		}
		else
		{
			HandleOutPosition = position;
		}
	}

	public void SetBezierHandleIn(Vector3 position, Space space = Space.Self)
	{
		if (space == Space.Self)
		{
			HandleIn = position;
		}
		else
		{
			HandleInPosition = position;
		}
	}

	public void SetDirty(int splineDirtyingType)
	{
		dirty = true;
		cacheCurveData();
	}

	internal void cacheCurveData()
	{
		if (!(Spline == null))
		{
			CurvySplineSegment nextSegment = Spline.GetNextSegment(this);
			threadSafeLocalPosition = cachedTransform.localPosition;
			threadSafeNextCpLocalPosition = nextSegment?.cachedTransform.localPosition ?? threadSafeLocalPosition;
			cachedNextControlPointHandleIn = nextSegment?.HandleIn ?? Vector3.zero;
			if (AutoHandles)
			{
				SetBezierHandles(-1f, setIn: true, setOut: true, noDirtying: true);
			}
		}
	}

	public int CheckIsDirtyMask()
	{
		int num = 0;
		if (Spline == null)
		{
			return num;
		}
		if ((double)Subtraction(cachedTransform.localPosition, threadSafeLocalPosition).sqrMagnitude > 0.01)
		{
			num |= 1;
			num |= 8;
			if (AutoHandles)
			{
				num |= 2;
				num |= 4;
			}
		}
		return num;
	}

	public static Vector3 Subtraction(Vector3 a, Vector3 b)
	{
		a.x -= b.x;
		a.y -= b.y;
		a.z -= b.z;
		return a;
	}

	private float InterpolateBezierSegment(CurvySplineSegment nextControlPoint, int newCacheSize)
	{
		float num = 1f / (float)newCacheSize;
		float num2 = 0f;
		Vector3 vector = threadSafeLocalPosition;
		Vector3 vector2 = vector + HandleOut;
		Vector3 vector3 = nextControlPoint.threadSafeLocalPosition;
		Vector3 vector4 = vector3 + nextControlPoint.HandleIn;
		double num3 = (double)(0f - vector.x) + 3.0 * (double)vector2.x + -3.0 * (double)vector4.x + (double)vector3.x;
		double num4 = 3.0 * (double)vector.x + -6.0 * (double)vector2.x + 3.0 * (double)vector4.x;
		double num5 = -3.0 * (double)vector.x + 3.0 * (double)vector2.x;
		double num6 = vector.x;
		double num7 = (double)(0f - vector.y) + 3.0 * (double)vector2.y + -3.0 * (double)vector4.y + (double)vector3.y;
		double num8 = 3.0 * (double)vector.y + -6.0 * (double)vector2.y + 3.0 * (double)vector4.y;
		double num9 = -3.0 * (double)vector.y + 3.0 * (double)vector2.y;
		double num10 = vector.y;
		double num11 = (double)(0f - vector.z) + 3.0 * (double)vector2.z + -3.0 * (double)vector4.z + (double)vector3.z;
		double num12 = 3.0 * (double)vector.z + -6.0 * (double)vector2.z + 3.0 * (double)vector4.z;
		double num13 = -3.0 * (double)vector.z + 3.0 * (double)vector2.z;
		double num14 = vector.z;
		Vector3 vector5 = default;
		for (int i = 1; i < newCacheSize; i++)
		{
			float num15 = (float)i * num;
			Approximation[i].x = (float)(((num3 * (double)num15 + num4) * (double)num15 + num5) * (double)num15 + num6);
			Approximation[i].y = (float)(((num7 * (double)num15 + num8) * (double)num15 + num9) * (double)num15 + num10);
			Approximation[i].z = (float)(((num11 * (double)num15 + num12) * (double)num15 + num13) * (double)num15 + num14);
			vector5.x = Approximation[i].x - Approximation[i - 1].x;
			vector5.y = Approximation[i].y - Approximation[i - 1].y;
			vector5.z = Approximation[i].z - Approximation[i - 1].z;
			float num16 = Mathf.Sqrt(vector5.x * vector5.x + vector5.y * vector5.y + vector5.z * vector5.z);
			num2 += num16;
			ApproximationDistances[i] = num2;
		}
		return num2;
	}

	internal void refreshCurveCache()
	{
		CurvySpline spline = Spline;
		CurvySplineSegment nextSegment = spline.GetNextSegment(this);
		bool flag = (object)nextSegment != null;
		int num = (flag ? CurvySpline.CalculateCacheSize(spline.CacheDensity, Subtraction(nextSegment.threadSafeLocalPosition, threadSafeLocalPosition).magnitude, spline.MaxPointsPerUnit) : 0);
		Array.Resize(ref Approximation, num + 1);
		Array.Resize(ref ApproximationDistances, num + 1);
		Approximation[0] = threadSafeLocalPosition;
		if (num != 0)
		{
			Approximation[num] = (flag ? nextSegment.threadSafeLocalPosition : threadSafeLocalPosition);
		}
		ApproximationDistances[0] = 0f;
		mBounds = null;
		Length = 0f;
		if (flag)
		{
			float length = InterpolateBezierSegment(nextSegment, num);
			Length = length;
			Vector3 vector = Subtraction(Approximation[num], Approximation[num - 1]);
			Length += vector.magnitude;
			ApproximationDistances[num] = Length;
		}
	}

	public static float SineOut(float t, float b, float c)
	{
		return c * Mathf.Sin(Mathf.Clamp01(t) * (MathF.PI / 2f)) + b;
	}

	public static float QuintOut(float t, float b, float c)
	{
		t = Mathf.Clamp01(t);
		return c * (--t * t * t * t * t + 1f) + b;
	}

	public float DistanceToLocalF(float localDistance)
	{
		int num = ApproximationDistances.Length;
		if (num <= 1 || localDistance == 0f)
		{
			return 0f;
		}
		int num2 = CurvySplineUtility.InterpolationSearch(ApproximationDistances, ApproximationDistances.Length, localDistance);
		if (num2 == num - 1)
		{
			return 1f;
		}
		float num3 = (localDistance - ApproximationDistances[num2]) / (ApproximationDistances[num2 + 1] - ApproximationDistances[num2]);
		return ((float)num2 + num3) / (float)(num - 1);
	}

	public Vector3 Interpolate(float localF, Space space = Space.Self)
	{
		CurvySpline spline = Spline;
		localF = Mathf.Clamp01(localF);
		Vector3 vector = CurvySpline.Bezier(Addition(threadSafeLocalPosition, HandleOut), threadSafeLocalPosition, threadSafeNextCpLocalPosition, Addition(threadSafeNextCpLocalPosition, cachedNextControlPointHandleIn), localF);
		if (space == Space.World)
		{
			vector = spline.ToWorldPosition(vector);
		}
		return vector;
	}

	public void SetBezierHandles(float distanceFrag = -1f, bool setIn = true, bool setOut = true, bool noDirtying = false)
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		if (distanceFrag == -1f)
		{
			distanceFrag = AutoHandleDistance;
		}
		if (distanceFrag > 0f)
		{
			CurvySpline spline = Spline;
			CurvySplineSegment nextSegment = spline.GetNextSegment(this);
			Transform transform = (nextSegment ? nextSegment.transform : cachedTransform);
			CurvySplineSegment preSegment = spline.GetPreSegment(this);
			Transform transform2 = (preSegment ? preSegment.transform : cachedTransform);
			Vector3 localPosition = cachedTransform.localPosition;
			Vector3 p = transform2.localPosition - localPosition;
			Vector3 n = transform.localPosition - localPosition;
			SetBezierHandles(distanceFrag, p, n, setIn, setOut, noDirtying);
			return;
		}
		if (setIn)
		{
			if (noDirtying)
			{
				m_HandleIn = zero;
			}
			else
			{
				HandleIn = zero;
			}
		}
		if (setOut)
		{
			if (noDirtying)
			{
				m_HandleOut = zero2;
			}
			else
			{
				HandleOut = zero2;
			}
		}
	}

	public void SetBezierHandles(float distanceFrag, Vector3 p, Vector3 n, bool setIn = true, bool setOut = true, bool noDirtying = false)
	{
		float magnitude = p.magnitude;
		float magnitude2 = n.magnitude;
		Vector3 handleIn = Vector3.zero;
		Vector3 handleOut = Vector3.zero;
		if (magnitude != 0f || magnitude2 != 0f)
		{
			Vector3 normalized = (magnitude / magnitude2 * n - p).normalized;
			handleIn = -normalized * (magnitude * distanceFrag);
			handleOut = normalized * (magnitude2 * distanceFrag);
			handleIn = CurvySplineUtility.SnapPrecision(handleIn, 3);
			handleOut = CurvySplineUtility.SnapPrecision(handleOut, 3);
		}
		if (setIn)
		{
			if (noDirtying)
			{
				m_HandleIn = handleIn;
			}
			else
			{
				HandleIn = handleIn;
			}
		}
		if (setOut)
		{
			if (noDirtying)
			{
				m_HandleOut = handleOut;
			}
			else
			{
				HandleOut = handleOut;
			}
		}
	}
}
