using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using Lens.RenderPipeline.Splines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RuntimeRail
{
	public struct Frame
	{
		public Vector3 r;

		public Vector3 s;

		public Vector3 t;

		public Vector3 center;

		public Frame(Vector3 center)
		{
			r = Vector3.right;
			s = Vector3.up;
			t = Vector3.forward;
			this.center = center;
		}

		public Frame(Vector3 R, Vector3 S, Vector3 T)
		{
			r = R.normalized;
			s = S.normalized;
			t = T.normalized;
			center = Vector3.zero;
		}

		public static Frame FromTR(Vector3 T, Vector3 R)
		{
			return new Frame(R, Vector3.Cross(T, R), T);
		}

		public static Frame FromRS(Vector3 R, Vector3 S)
		{
			return new Frame(R, S, Vector3.Cross(R, S));
		}

		public static Frame FromST(Vector3 S, Vector3 T)
		{
			return new Frame(Vector3.Cross(S, T), S, T);
		}

		public static Frame FromT(Vector3 T)
		{
			Vector3 normalized = OrthogonalVector(T.normalized).normalized;
			return FromTR(T, normalized);
		}

		public static Vector3 OrthogonalVector(Vector3 n)
		{
			n.Normalize();
			if (Mathf.Abs(n.y) >= 0.9f * Mathf.Abs(n.x) && Mathf.Abs(n.z) >= 0.9f * Mathf.Abs(n.x))
			{
				return new Vector3(0f, 0f - n.z, n.y);
			}
			if (Mathf.Abs(n.x) >= 0.9f * Mathf.Abs(n.y) && Mathf.Abs(n.z) >= 0.9f * Mathf.Abs(n.y))
			{
				return new Vector3(0f - n.z, 0f, n.x);
			}
			return new Vector3(0f - n.y, n.x, 0f);
		}
	}

	public bool alwaysNotifyCompleted;

	public EventListHandler<int> onCompleted = new EventListHandler<int>();

	public EventListHandler<int, int> onChangeControl = new EventListHandler<int, int>();

	public bool chasing;

	private bool m_completed;

	private bool m_stopped;

	private Rail m_config;

	private Spline m_spline = new Spline();

	private float m_progress;

	private float m_currentDistance;

	private float m_offsetDistance;

	private Vector3 m_currentOffset;

	private Vector3 m_rootPosition = Vector3.zero;

	private Quaternion m_rootQuaternion = Quaternion.identity;

	private int m_currentControlIndex = -1;

	private List<int> m_mainControlIds = new List<int>();

	private List<int> m_subControlIds = new List<int>();

	private bool m_updateState;

	private const float ZERO_NORM = 1E-07f;

	private List<Frame> m_frames = new List<Frame>();

	public List<int> mainControlIds => m_mainControlIds;

	public List<int> subControlIds => m_subControlIds;

	public Rail config => m_config;

	public int mainRailId => m_config?.mainRailId ?? (-1);

	public int raidId => m_config?.ID ?? (-1);

	public float offsetDistance => m_offsetDistance;

	public float currentDistance => m_currentDistance;

	public int currentControlIndex => m_currentControlIndex;

	public bool updateState => m_updateState;

	public void SetConfig(Rail config, Vector3 groupPosition, Quaternion groupRotation)
	{
		ClearData();
		m_config = config;
		InitializeSplineControlPoints(config);
		InitCalculateRootTransform(groupPosition, groupRotation);
		m_spline.close = m_config.isClosed;
		m_spline.type = SplineType.CentripetalCatmullRom;
		m_spline.Rebake();
		Compute();
		InitializeControlIdMappings(config);
	}

	private void InitializeSplineControlPoints(Rail config)
	{
		for (int i = 0; i < config.controlPoints.Count; i++)
		{
			ControlPoint controlPoint = config.controlPoints.get_Item(i);
			m_spline.controlPoints.Add(new Node
			{
				point = controlPoint.relatedPosition,
				Rot = controlPoint.relatedRotation,
				scale = 1f
			});
		}
	}

	private void InitializeControlIdMappings(Rail config)
	{
		for (int i = 0; i < config.controlPoints.Count; i++)
		{
			ControlPoint controlPoint = config.controlPoints.get_Item(i);
			if (controlPoint.mainControlPointId != -1)
			{
				m_mainControlIds.Add(controlPoint.mainControlPointId);
				m_subControlIds.Add(controlPoint.ID);
			}
		}
	}

	private void InitCalculateRootTransform(Vector3 groupPosition, Quaternion groupRotation)
	{
		m_rootPosition = groupPosition + groupRotation * m_config.relatedPosition;
		m_rootQuaternion = groupRotation * m_config.relatedRotation;
	}

	public void ClearData()
	{
		m_currentControlIndex = -1;
		m_currentDistance = 0f;
		m_offsetDistance = 0f;
		m_progress = 0f;
		m_completed = false;
		m_stopped = false;
		m_config = null;
		chasing = false;
		m_frames.Clear();
		m_mainControlIds.Clear();
		m_subControlIds.Clear();
		onCompleted.Clear();
		onChangeControl.Clear();
		m_spline.controlPoints.Clear();
		m_spline.bakePoints?.Clear();
		m_spline.close = false;
		m_spline.type = SplineType.Linear;
		m_currentOffset = Vector3.zero;
		m_rootPosition = Vector3.zero;
		m_rootQuaternion = Quaternion.identity;
	}

	private bool CanUpdate()
	{
		if (!m_stopped && !m_completed)
		{
			return m_config != null;
		}
		return false;
	}

	public void Start(float progress = 0f)
	{
		m_stopped = false;
		m_completed = false;
		m_progress = progress;
		m_currentControlIndex = Mathf.Clamp(m_spline.GetControlIndex(ref m_progress) - 1, 0, m_spline.Count - 1);
		m_currentDistance = m_spline.GetBakeDis(m_progress);
		onChangeControl?.Invoke(m_config.ID, m_config.controlPoints.get_Item(m_currentControlIndex).ID);
	}

	public void SyncDistance(float distance)
	{
		if (CanUpdate())
		{
			m_currentDistance = distance;
			UpdateProgressAndCheckControlPoint();
		}
	}

	public void ResetUpdateState()
	{
		m_updateState = false;
	}

	public void MarkUpdateState()
	{
		m_updateState = true;
	}

	public void UpdateTime(float deltaTime, float speedRatio)
	{
		if (CanUpdate())
		{
			m_updateState = true;
			m_currentDistance += deltaTime * m_config.controlPoints.get_Item(m_currentControlIndex).speed * speedRatio;
			UpdateOffsetDistance(deltaTime, speedRatio);
			UpdateProgressAndCheckControlPoint();
		}
	}

	public void UpdateTime(float deltaTime, Vector3 offset, float speedRatio)
	{
		if (CanUpdate())
		{
			m_updateState = true;
			m_currentDistance += deltaTime * m_config.controlPoints.get_Item(m_currentControlIndex).speed * speedRatio;
			m_currentOffset = offset;
			UpdateOffsetDistance(deltaTime, speedRatio);
			UpdateProgressAndCheckControlPoint();
		}
	}

	private void UpdateOffsetDistance(float deltaTime, float speedRatio)
	{
		if (Mathf.Approximately(speedRatio, 1f))
		{
			m_offsetDistance = Mathf.Lerp(m_offsetDistance, 0f, deltaTime * 2f);
		}
		else
		{
			m_offsetDistance += deltaTime * m_config.controlPoints.get_Item(m_currentControlIndex).speed * (1f - speedRatio);
		}
		m_offsetDistance = Mathf.Clamp(m_offsetDistance, 0f - BattleConfigManager.Data.flightTravelRushDistanceMax, BattleConfigManager.Data.flightTravelRushDistanceMin);
	}

	public void Stop()
	{
		m_stopped = true;
	}

	public bool Resume()
	{
		if (!m_stopped || m_config == null || m_completed)
		{
			return false;
		}
		m_stopped = false;
		return true;
	}

	private void UpdateProgressAndCheckControlPoint()
	{
		m_progress = m_spline.GetProgress(m_currentDistance);
		int num = m_currentControlIndex;
		int num2 = Mathf.Clamp(m_spline.GetControlIndex(ref m_progress) - 1, 0, m_spline.Count - 1);
		m_currentDistance = m_spline.GetBakeDis(m_progress);
		if (m_currentControlIndex == num2)
		{
			if (m_progress >= 1f)
			{
				m_completed = true;
				if (mainRailId == -1 || alwaysNotifyCompleted)
				{
					onCompleted?.Invoke(m_config.ID);
				}
			}
			return;
		}
		m_currentControlIndex = num2;
		onChangeControl?.Invoke(m_config.ID, m_config.controlPoints.get_Item(m_currentControlIndex).ID);
		if (m_config.isClosed)
		{
			if (num != -1 && m_currentControlIndex == 0)
			{
				onCompleted?.Invoke(m_config.ID);
			}
		}
		else if (m_currentControlIndex == m_config.controlPoints.Count - 1 && m_progress >= 1f)
		{
			m_completed = true;
			if (mainRailId == -1 || alwaysNotifyCompleted)
			{
				onCompleted?.Invoke(m_config.ID);
			}
		}
	}

	public Quaternion GetCurrentRotation()
	{
		return m_rootQuaternion * Quaternion.LookRotation(m_spline.GetBakeForward(m_progress));
	}

	public Quaternion GetCurrentRMFRotation()
	{
		return m_rootQuaternion * GetRMFRotation(m_progress);
	}

	public Quaternion GetRMFRotationAtProgress(float progress)
	{
		return m_rootQuaternion * GetRMFRotation(progress);
	}

	public Vector3 GetCurrentNoOffsetPosition()
	{
		return m_rootPosition + m_rootQuaternion * m_spline.GetBakePoint(m_progress);
	}

	public Vector3 GetCurrentPosition()
	{
		return m_rootPosition + m_rootQuaternion * GetRMFPoint(m_progress, m_currentOffset);
	}

	public Vector3 GetCurrentPosition(Vector3 offset)
	{
		return m_rootPosition + m_rootQuaternion * GetRMFPoint(m_progress, offset);
	}

	public Vector3 GetCurrentPosition(float progress, Vector3 offset)
	{
		return m_rootPosition + m_rootQuaternion * GetRMFPoint(progress, offset);
	}

	public Vector3 GetRailVelocity(float deltaTime, float speedRatio, Vector3 offset)
	{
		Vector3 currentPosition = GetCurrentPosition();
		float dis = m_currentDistance + deltaTime * m_config.controlPoints.get_Item(m_currentControlIndex).speed * speedRatio;
		float progress = m_spline.GetProgress(dis);
		return (GetCurrentPosition(progress, offset) - currentPosition) / deltaTime;
	}

	public float GetCurrentSpeed()
	{
		return m_config?.controlPoints.get_Item(m_currentControlIndex).speed ?? 0f;
	}

	public float GetCurrentRadius()
	{
		if (config == null)
		{
			return 0f;
		}
		if (m_currentControlIndex == m_config.controlPoints.Count - 1)
		{
			return m_config.controlPoints.get_Item(m_currentControlIndex).radius;
		}
		float radius = m_config.controlPoints.get_Item(m_currentControlIndex).radius;
		float radius2 = m_config.controlPoints.get_Item(m_currentControlIndex + 1).radius;
		if (Mathf.Approximately(radius, radius2))
		{
			return m_config.controlPoints.get_Item(m_currentControlIndex).radius;
		}
		float bakePointDistance = GetBakePointDistance(m_currentControlIndex);
		float bakePointDistance2 = GetBakePointDistance(m_currentControlIndex + 1);
		float t = (m_currentDistance - bakePointDistance) / (bakePointDistance2 - bakePointDistance);
		return Mathf.Lerp(radius, radius2, t);
	}

	public List<RailBindData> GetBindData()
	{
		if (m_config == null || m_currentControlIndex >= m_config.controlPoints.Count)
		{
			return null;
		}
		return m_config.controlPoints.get_Item(m_currentControlIndex).bindData;
	}

	public float GetFromStartDistance(int controlIndex)
	{
		if (m_spline.bakePoints == null || controlIndex < 0)
		{
			return 0f;
		}
		int num = controlIndex * m_spline.divCount;
		if (num >= m_spline.bakePoints.Count)
		{
			return 0f;
		}
		return m_spline.bakePoints.get_Item(num).disFromStart;
	}

	public float GetProgress(float dis)
	{
		return m_spline.GetProgress(dis);
	}

	public float GetControlDistance(int controlIndexFrom, int controlIndexTo)
	{
		if (m_spline.bakePoints == null)
		{
			return 0f;
		}
		int num = controlIndexFrom * m_spline.divCount;
		int num2 = controlIndexTo * m_spline.divCount;
		if (num >= m_spline.bakePoints.Count || num2 >= m_spline.bakePoints.Count)
		{
			return 0f;
		}
		return m_spline.bakePoints.get_Item(num2).disFromStart - m_spline.bakePoints.get_Item(num).disFromStart;
	}

	public void GetProgress(List<int> controlIds, float deltaTime, float speedRatio, out int controlLeftIndex, out float fade)
	{
		float t = m_spline.GetProgress((updateState ? m_currentDistance : (m_currentDistance + deltaTime * m_config.controlPoints.get_Item(m_currentControlIndex).speed * speedRatio)) + m_offsetDistance);
		int num = Mathf.Clamp(m_spline.GetControlIndex(ref t) - 1, 0, m_spline.Count - 1);
		float bakeDis = m_spline.GetBakeDis(t);
		controlLeftIndex = 0;
		fade = 0f;
		if (controlIds == null || controlIds.Count < 2)
		{
			return;
		}
		for (int i = 0; i < controlIds.Count - 1; i++)
		{
			if (controlIds.get_Item(i) <= num && num < controlIds.get_Item(i + 1))
			{
				controlLeftIndex = i;
				break;
			}
		}
		if (num == controlIds.get_Item(controlIds.Count - 1))
		{
			controlLeftIndex = controlIds.Count - 2;
		}
		float bakePointDistance = GetBakePointDistance(controlIds.get_Item(controlLeftIndex));
		float num2 = GetBakePointDistance(controlIds.get_Item(controlLeftIndex + 1)) - bakePointDistance;
		if (num2 > 0.0001f)
		{
			fade = (bakeDis - bakePointDistance) / num2;
		}
	}

	private float GetBakePointDistance(int controlIndex)
	{
		int num = controlIndex * m_spline.divCount;
		if (m_spline.bakePoints == null || num >= m_spline.bakePoints.Count)
		{
			return 0f;
		}
		return m_spline.bakePoints.get_Item(num).disFromStart;
	}

	private void Compute()
	{
		m_frames.Clear();
		if (m_spline.bakePoints.Count < 2)
		{
			return;
		}
		for (int i = 0; i < m_spline.bakePoints.Count; i++)
		{
			Vector3 vector;
			if (i < m_spline.bakePoints.Count - 1)
			{
				vector = m_spline.bakePoints.get_Item(i + 1).point - m_spline.bakePoints.get_Item(i).point;
				vector = ((!(vector.sqrMagnitude < 1E-14f) || m_frames.Count <= 0) ? vector.normalized : m_frames.get_Item(m_frames.Count - 1).t);
			}
			else
			{
				vector = m_frames.get_Item(m_frames.Count - 1).t;
			}
			Vector3 r = PointOnPlane(Quaternion.Euler(m_spline.bakePoints.get_Item(i).rotate) * Vector3.up, vector);
			if (r.sqrMagnitude < 1E-14f)
			{
				r = Frame.OrthogonalVector(vector);
			}
			r.Normalize();
			Frame item = Frame.FromTR(vector, r);
			item.center = m_spline.bakePoints.get_Item(i).point;
			m_frames.Add(item);
		}
	}

	private Vector3 GetRMFPoint(float t, Vector3 offset)
	{
		float bakeIndex = m_spline.GetBakeIndex(t, out var left, out var right);
		Vector3 vector = new Vector3(offset.x, offset.y, offset.z);
		Frame frame = m_frames.get_Item(left);
		Frame frame2 = m_frames.get_Item(right);
		Quaternion quaternion = Quaternion.LookRotation(frame.t, frame.r);
		Vector3 a = frame.center + quaternion * vector;
		Quaternion quaternion2 = Quaternion.LookRotation(frame2.t, frame2.r);
		Vector3 b = frame2.center + quaternion2 * vector;
		return Vector3.Slerp(a, b, bakeIndex);
	}

	private Quaternion GetRMFRotation(float t)
	{
		float bakeIndex = m_spline.GetBakeIndex(t, out var left, out var right);
		Frame frame = m_frames.get_Item(left);
		Frame frame2 = m_frames.get_Item(right);
		Quaternion a = Quaternion.LookRotation(frame.t, frame.r);
		Quaternion b = Quaternion.LookRotation(frame2.t, frame2.r);
		return Quaternion.Slerp(a, b, bakeIndex);
	}

	private static Vector3 PointOnPlane(Vector3 p, Vector3 planeNormal, float planeD = 0f)
	{
		float num = Vector3.Dot(planeNormal, p) - planeD;
		return p - num * planeNormal;
	}
}
