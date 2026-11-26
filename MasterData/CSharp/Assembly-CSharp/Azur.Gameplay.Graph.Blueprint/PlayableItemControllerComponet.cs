using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class PlayableItemControllerComponet : MonoBehaviour
{
	private float m_MoveSpeed = 1.8f;

	private float m_HorizontalRadius = 0.7f;

	private float m_VerticalRadius = 0.5f;

	private float m_BounceForce = 3f;

	private float m_DestroyHeight = -10f;

	private GameObject m_SculptureGo;

	public Func<int, bool, GameObject, float, int> OnPlacementEvaluated;

	private int m_CurPlaceSuccIndex = -1;

	private GameObject m_ValidTargetGo;

	private bool m_HasValidTarget;

	private BoxCollider m_SelfCollider;

	private BoxCollider m_ValidTargetCollider;

	private Rigidbody m_Rigidbody;

	private Vector3 m_InitialPosition;

	private Quaternion m_InitialRotation;

	private float m_PathProgress;

	private bool m_IsMoving;

	private bool m_IsFalling;

	private Coroutine m_FallCheckRoutine;

	private float m_BounceTimeOut = 1f;

	private const float m_Gravity = -9.81f;

	private Vector3 m_CurrentVelocity;

	private float m_VerticalSpeed;

	public float m_GravityScale = 3f;

	public float m_MaxFallSpeed = -10f;

	private int m_TimerId;

	private float m_MissThreshold = 0.5f;

	private Transform m_LastLowerHouse;

	private bool m_ForcedMissPending;

	private bool m_BouncePending;

	private bool m_TriggerUpdate;

	private const float k_MaxStepDistance = 0.15f;

	private const int k_MaxSubsteps = 4;

	private const float k_ContactSkin = 0.01f;

	private const float k_NearContactThreshold = 0.03f;

	private const float k_FallMissMargin = 0.15f;

	private const float k_FallMissHeightFactor = 2f;

	private static readonly Vector3[] s_CSign = new Vector3[8]
	{
		new Vector3(-1f, -1f, -1f),
		new Vector3(1f, -1f, -1f),
		new Vector3(1f, -1f, 1f),
		new Vector3(-1f, -1f, 1f),
		new Vector3(-1f, 1f, -1f),
		new Vector3(1f, 1f, -1f),
		new Vector3(1f, 1f, 1f),
		new Vector3(-1f, 1f, 1f)
	};

	private static readonly int[][] s_FIdx = new int[6][]
	{
		new int[4] { 1, 2, 5, 6 },
		new int[4] { 0, 3, 4, 7 },
		new int[4] { 4, 5, 6, 7 },
		new int[4] { 0, 1, 2, 3 },
		new int[4] { 2, 3, 6, 7 },
		new int[4] { 0, 1, 4, 5 }
	};

	private static readonly Vector3[] s_FNrm = new Vector3[6]
	{
		Vector3.right,
		Vector3.left,
		Vector3.up,
		Vector3.down,
		Vector3.forward,
		Vector3.back
	};

	private readonly List<Vector2> m_ProjA = new List<Vector2>(4);

	private readonly List<Vector2> m_ProjB = new List<Vector2>(4);

	private readonly List<Vector2> m_HullA = new List<Vector2>(4);

	private readonly List<Vector2> m_HullB = new List<Vector2>(4);

	private readonly List<Vector2> m_Inter = new List<Vector2>(8);

	private readonly List<Vector2> m_Tmp = new List<Vector2>(8);

	public int CurPlaceSuccIndex => m_CurPlaceSuccIndex;

	public bool TriggerUpdate => m_TriggerUpdate;

	private Vector3 DepthAxis => m_InitialRotation * Vector3.forward;

	private void FixedUpdate()
	{
		if (m_TriggerUpdate)
		{
			if (m_Rigidbody == null)
			{
				m_TriggerUpdate = false;
				return;
			}
			UpdateMovement(Time.fixedDeltaTime);
			CheckDestroyHeight(Time.fixedDeltaTime);
			UpdateFallMove(Time.fixedDeltaTime);
			CheckFallMissHeight();
		}
	}

	public void SetTriggerUpdate(bool value)
	{
		m_TriggerUpdate = value;
	}

	public void BeginMovement(int CurPlaceSuccIndex, GameObject validTargetGo = null)
	{
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = true;
		}
		if (m_Rigidbody == null)
		{
			m_Rigidbody = GetComponent<Rigidbody>();
		}
		if (m_Rigidbody == null)
		{
			m_Rigidbody = gameObject.AddComponent<Rigidbody>();
		}
		m_IsFalling = false;
		m_ForcedMissPending = false;
		m_BouncePending = false;
		m_LastLowerHouse = null;
		m_CurrentVelocity = Vector3.zero;
		m_VerticalSpeed = 0f;
		m_Rigidbody.velocity = Vector3.zero;
		m_Rigidbody.angularVelocity = Vector3.zero;
		m_Rigidbody.detectCollisions = true;
		m_Rigidbody.isKinematic = true;
		m_Rigidbody.useGravity = false;
		m_Rigidbody.constraints = RigidbodyConstraints.None;
		m_Rigidbody.interpolation = RigidbodyInterpolation.None;
		m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
		m_IsMoving = true;
		m_InitialRotation = transform.rotation;
		m_InitialPosition = transform.position;
		m_PathProgress = 0f;
		m_CurPlaceSuccIndex = CurPlaceSuccIndex;
		m_ValidTargetGo = validTargetGo;
		m_HasValidTarget = validTargetGo != null;
		m_SelfCollider = component;
		m_ValidTargetCollider = null;
		if (validTargetGo != null)
		{
			m_ValidTargetCollider = validTargetGo.GetComponent<BoxCollider>();
			if (m_ValidTargetCollider == null)
			{
				m_ValidTargetCollider = validTargetGo.GetComponentInChildren<BoxCollider>();
			}
		}
		StopTimer();
		m_TriggerUpdate = true;
	}

	public void StopMovement()
	{
		if (!m_IsMoving)
		{
			return;
		}
		m_IsMoving = false;
		m_IsFalling = true;
		if (m_Rigidbody == null)
		{
			m_Rigidbody = GetComponent<Rigidbody>();
			if (m_Rigidbody == null)
			{
				m_Rigidbody = gameObject.AddComponent<Rigidbody>();
			}
		}
		m_Rigidbody.isKinematic = false;
		m_Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
		m_Rigidbody.mass = 1f;
		m_Rigidbody.useGravity = false;
		m_Rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
		m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		m_Rigidbody.velocity = ProjectOutDepth(new Vector3(m_CurrentVelocity.x, 0f, m_CurrentVelocity.z));
		m_VerticalSpeed = 0f;
	}

	public void SetControllerParams(float moveSpeed, float horizontalRadius, float verticalRadius, float fallSpeed, float bounceForce, float timeOut, GameObject sculptureGo)
	{
		m_MoveSpeed = moveSpeed;
		m_HorizontalRadius = horizontalRadius;
		m_VerticalRadius = verticalRadius;
		m_GravityScale = fallSpeed;
		m_BounceForce = bounceForce;
		m_BounceTimeOut = timeOut;
		m_SculptureGo = sculptureGo;
	}

	public void SetMissThreshold(float threshold)
	{
		m_MissThreshold = Mathf.Clamp01(threshold);
	}

	public void ForceStop()
	{
		m_IsMoving = false;
		m_IsFalling = false;
		m_ForcedMissPending = false;
		m_BouncePending = false;
		m_TriggerUpdate = false;
		OnPlacementEvaluated = null;
		m_ValidTargetGo = null;
		m_HasValidTarget = false;
		m_SelfCollider = null;
		m_ValidTargetCollider = null;
		StopTimer();
		if (m_Rigidbody != null)
		{
			m_Rigidbody.velocity = Vector3.zero;
			m_Rigidbody.angularVelocity = Vector3.zero;
			m_Rigidbody.isKinematic = true;
			m_Rigidbody.detectCollisions = false;
		}
		m_Rigidbody = null;
		BoxCollider component = GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	public void ForceMissAfterSuccess()
	{
		if (!(m_LastLowerHouse == null) && !(m_Rigidbody == null))
		{
			m_Rigidbody.isKinematic = false;
			m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;
			m_ForcedMissPending = true;
			ApplyBouncePhysics(m_LastLowerHouse.position);
			StartFallDetection(m_BounceTimeOut);
		}
	}

	private void UpdateFallMove(float deltaTime)
	{
		if (!m_IsFalling)
		{
			return;
		}
		int num = Mathf.Clamp(Mathf.CeilToInt(m_Rigidbody.velocity.magnitude * deltaTime / 0.15f), 1, 4);
		float num2 = deltaTime / (float)num;
		float num3 = -9.81f * m_GravityScale * num2;
		for (int i = 0; i < num; i++)
		{
			Vector3 velocity = m_Rigidbody.velocity;
			velocity.y += num3;
			if (velocity.y < m_MaxFallSpeed)
			{
				velocity.y = m_MaxFallSpeed;
			}
			m_Rigidbody.velocity = ProjectOutDepth(velocity);
			PreventPenetration(num2);
		}
		CorrectDepthDrift();
	}

	private Vector3 ProjectOutDepth(Vector3 v)
	{
		Vector3 depthAxis = DepthAxis;
		return v - Vector3.Dot(v, depthAxis) * depthAxis;
	}

	private void CorrectDepthDrift()
	{
		if (!(m_Rigidbody == null))
		{
			Vector3 depthAxis = DepthAxis;
			float num = Vector3.Dot(m_Rigidbody.position - m_InitialPosition, depthAxis);
			if (Mathf.Abs(num) > 0.0001f)
			{
				m_Rigidbody.position -= num * depthAxis;
			}
		}
	}

	private void PreventPenetration(float deltaTime)
	{
		if (m_Rigidbody == null)
		{
			return;
		}
		Vector3 velocity = m_Rigidbody.velocity;
		float magnitude = velocity.magnitude;
		if (magnitude <= 0.001f)
		{
			return;
		}
		Vector3 direction = velocity / magnitude;
		float maxDistance = magnitude * deltaTime + 0.01f;
		if (!m_Rigidbody.SweepTest(direction, out var hitInfo, maxDistance) || Mathf.Abs(hitInfo.normal.y) < 0.3f || hitInfo.distance < 0.03f)
		{
			return;
		}
		float num = Mathf.Max(hitInfo.distance - 0.01f, 0f);
		float num2 = num / deltaTime;
		if (magnitude > num2)
		{
			Vector3 normalized = hitInfo.normal.normalized;
			float num3 = Vector3.Dot(velocity, normalized);
			if (num3 < 0f)
			{
				Vector3 vector = num3 * normalized;
				Vector3 vector2 = velocity - vector;
				float num4 = Mathf.Min(0f - num3, num / deltaTime);
				Vector3 velocity2 = vector2 + (0f - num4) * normalized;
				m_Rigidbody.velocity = velocity2;
			}
		}
	}

	private void UpdateMovement(float deltaTime)
	{
		if (m_IsMoving && !(m_Rigidbody == null))
		{
			m_PathProgress += deltaTime * m_MoveSpeed;
			Vector3 vector = CalculateFigure8Offset();
			m_CurrentVelocity = CalculateCurrentVelocity();
			Vector3 vector2 = m_InitialRotation * vector;
			m_Rigidbody.position = m_InitialPosition + vector2;
		}
	}

	private Vector3 CalculateFigure8Offset()
	{
		float x = Mathf.Sin(m_PathProgress) * m_HorizontalRadius;
		float y = Mathf.Sin(2f * m_PathProgress) * m_VerticalRadius;
		return new Vector3(x, y, 0f);
	}

	private Vector3 CalculateCurrentVelocity()
	{
		float x = Mathf.Cos(m_PathProgress) * m_HorizontalRadius * m_MoveSpeed;
		float y = 2f * Mathf.Cos(2f * m_PathProgress) * m_VerticalRadius * m_MoveSpeed;
		return m_InitialRotation * new Vector3(x, y, 0f);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!m_IsFalling || collision == null)
		{
			return;
		}
		if (m_HasValidTarget && m_ValidTargetGo != null && collision.transform != null && !collision.transform.IsChildOf(m_ValidTargetGo.transform))
		{
			if (collision.transform.GetComponent<BoxCollider>() != null)
			{
				ApplyBouncePhysics(collision.transform.position);
			}
			HandleFailure();
		}
		else if (collision.transform?.GetComponent<IModel>() != null)
		{
			BoxCollider component = collision.transform.GetComponent<BoxCollider>();
			BoxCollider component2 = GetComponent<BoxCollider>();
			if (component == null || component2 == null)
			{
				HandleFailure();
			}
			else
			{
				HandleHouseCollision(collision.transform, component, component2, collision);
			}
		}
	}

	private void HandleHouseCollision(Transform lowerHouse, BoxCollider colliderA, BoxCollider colliderB, Collision collision)
	{
		m_IsFalling = false;
		m_LastLowerHouse = lowerHouse;
		Vector3 normal = ((collision.contactCount > 0) ? collision.GetContact(0).normal : Vector3.up);
		float num = CalculateSurfaceOverlap(colliderA, colliderB, normal);
		int result = EvaluatePlacement(num);
		ProcessPlacementResult(result, lowerHouse, num);
	}

	private void ProcessPlacementResult(int result, Transform lowerHouse, float overlapRatio)
	{
		int num = result;
		if (OnPlacementEvaluated != null)
		{
			num = Mathf.Clamp(OnPlacementEvaluated(result, arg2: false, m_SculptureGo, overlapRatio), 0, 2);
		}
		if (!m_ForcedMissPending)
		{
			if (num == 0)
			{
				ApplyBouncePhysics(lowerHouse.position);
				HandleFailure();
				return;
			}
			m_Rigidbody.isKinematic = true;
			m_Rigidbody.interpolation = RigidbodyInterpolation.None;
			m_Rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			StopTimer();
		}
	}

	private void ApplyBouncePhysics(Vector3 fromPos)
	{
		m_BouncePending = true;
		Vector3 normalized = (transform.position - fromPos).normalized;
		normalized.y = Mathf.Abs(normalized.y);
		m_Rigidbody.constraints = RigidbodyConstraints.None;
		m_Rigidbody.useGravity = true;
		m_Rigidbody.AddForce(normalized * m_BounceForce, ForceMode.Impulse);
		m_Rigidbody.AddTorque(UnityEngine.Random.insideUnitSphere * 5f, ForceMode.Impulse);
	}

	private void StartFallDetection(float outTime)
	{
		StopTimer();
		m_TimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			HandleFailure();
		}, outTime);
	}

	private void StopTimer()
	{
		if (m_TimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_TimerId);
		}
		m_TimerId = 0;
	}

	private void HandleFailure()
	{
		if (OnPlacementEvaluated != null)
		{
			StopTimer();
			if (m_Rigidbody != null && !m_BouncePending)
			{
				m_Rigidbody.velocity = Vector3.zero;
				m_Rigidbody.angularVelocity = Vector3.zero;
				m_Rigidbody.isKinematic = true;
				m_Rigidbody.interpolation = RigidbodyInterpolation.None;
			}
			m_IsFalling = false;
			m_ForcedMissPending = false;
			m_BouncePending = false;
			OnPlacementEvaluated(0, arg2: true, m_SculptureGo, 0f);
		}
	}

	private int EvaluatePlacement(float ratio)
	{
		if (ratio <= m_MissThreshold)
		{
			return 0;
		}
		if (!(ratio < 0.8f))
		{
			return 2;
		}
		return 1;
	}

	private void CheckDestroyHeight(float deltaTime)
	{
		if (m_IsFalling && transform.position.y < m_DestroyHeight)
		{
			HandleFailure();
		}
	}

	private void OnDestroy()
	{
		if (m_FallCheckRoutine != null)
		{
			StopCoroutine(m_FallCheckRoutine);
		}
		StopTimer();
	}

	private void CheckFallMissHeight()
	{
		if (!m_IsFalling || !m_HasValidTarget || m_SelfCollider == null || m_ValidTargetCollider == null)
		{
			return;
		}
		GetColliderXZBounds(m_SelfCollider, out var minX, out var maxX, out var minZ, out var maxZ);
		GetColliderXZBounds(m_ValidTargetCollider, out var minX2, out var maxX2, out var minZ2, out var maxZ2);
		if (!(minX <= maxX2) || !(maxX >= minX2) || !(minZ <= maxZ2) || !(maxZ >= minZ2))
		{
			float faceMinY = GetFaceMinY(m_SelfCollider, 3);
			float num = GetFaceMinY(m_ValidTargetCollider, 3) - 0.15f - 2f * GetColliderWorldHeight(m_SelfCollider);
			if (faceMinY < num)
			{
				HandleFailure();
			}
		}
	}

	private static void GetColliderXZBounds(BoxCollider box, out float minX, out float maxX, out float minZ, out float maxZ)
	{
		Transform transform = box.transform;
		Vector3 center = box.center;
		Vector3 b = box.size * 0.5f;
		minX = float.MaxValue;
		maxX = float.MinValue;
		minZ = float.MaxValue;
		maxZ = float.MinValue;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector = transform.TransformPoint(center + Vector3.Scale(s_CSign[i], b));
			if (vector.x < minX)
			{
				minX = vector.x;
			}
			if (vector.x > maxX)
			{
				maxX = vector.x;
			}
			if (vector.z < minZ)
			{
				minZ = vector.z;
			}
			if (vector.z > maxZ)
			{
				maxZ = vector.z;
			}
		}
	}

	private static float GetFaceMinY(BoxCollider box, int face)
	{
		Transform transform = box.transform;
		Vector3 center = box.center;
		Vector3 b = box.size * 0.5f;
		float num = float.MaxValue;
		int[] array = s_FIdx[face];
		foreach (int num2 in array)
		{
			Vector3 vector = transform.TransformPoint(center + Vector3.Scale(s_CSign[num2], b));
			if (vector.y < num)
			{
				num = vector.y;
			}
		}
		return num;
	}

	private static float GetColliderWorldHeight(BoxCollider box)
	{
		Transform transform = box.transform;
		Vector3 center = box.center;
		Vector3 b = box.size * 0.5f;
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector = transform.TransformPoint(center + Vector3.Scale(s_CSign[i], b));
			if (vector.y < num)
			{
				num = vector.y;
			}
			if (vector.y > num2)
			{
				num2 = vector.y;
			}
		}
		return num2 - num;
	}

	private float CalculateSurfaceOverlap(BoxCollider colA, BoxCollider colB, Vector3 normal)
	{
		if (Mathf.Abs(normal.y) < 0.5f)
		{
			return 0f;
		}
		int face = BestFace(colA, normal);
		int face2 = BestFace(colB, -normal);
		ProjectFace(colA, face, normal, m_ProjA);
		ProjectFace(colB, face2, normal, m_ProjB);
		ConvexHull(m_ProjA, m_HullA);
		ConvexHull(m_ProjB, m_HullB);
		SHClip(m_HullA, m_HullB, m_Inter);
		float num = PolyArea(m_Inter);
		float a = PolyArea(m_HullA);
		float b = PolyArea(m_HullB);
		float num2 = Mathf.Min(a, b);
		if (!(num2 > 0.0001f))
		{
			return 0f;
		}
		return Mathf.Clamp01(num / num2);
	}

	private int BestFace(BoxCollider box, Vector3 dir)
	{
		int result = 2;
		float num = -2f;
		Transform transform = box.transform;
		for (int i = 0; i < 6; i++)
		{
			float num2 = Vector3.Dot(transform.TransformDirection(s_FNrm[i]), dir);
			if (num2 > num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private void ProjectFace(BoxCollider box, int face, Vector3 normal, List<Vector2> outProj)
	{
		Vector3 vector = Vector3.Cross(normal, Vector3.up);
		if (vector.sqrMagnitude < 0.001f)
		{
			vector = Vector3.Cross(normal, Vector3.right);
		}
		vector = vector.normalized;
		Vector3 normalized = Vector3.Cross(normal, vector).normalized;
		Transform transform = box.transform;
		Vector3 center = box.center;
		Vector3 b = box.size * 0.5f;
		outProj.Clear();
		int[] array = s_FIdx[face];
		foreach (int num in array)
		{
			Vector3 lhs = transform.TransformPoint(center + Vector3.Scale(s_CSign[num], b));
			outProj.Add(new Vector2(Vector3.Dot(lhs, vector), Vector3.Dot(lhs, normalized)));
		}
	}

	private void ConvexHull(List<Vector2> pts, List<Vector2> hull)
	{
		hull.Clear();
		int count = pts.Count;
		if (count < 3)
		{
			for (int i = 0; i < count; i++)
			{
				hull.Add(pts.get_Item(i));
			}
			return;
		}
		pts.Sort((Vector2 a, Vector2 b) => (a.x == b.x) ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x));
		for (int num = 0; num < count; num++)
		{
			while (hull.Count >= 2 && Cross2D(hull.get_Item(hull.Count - 2), hull.get_Item(hull.Count - 1), pts.get_Item(num)) <= 0f)
			{
				hull.RemoveAt(hull.Count - 1);
			}
			hull.Add(pts.get_Item(num));
		}
		int num2 = hull.Count + 1;
		for (int num3 = count - 2; num3 >= 0; num3--)
		{
			while (hull.Count >= num2 && Cross2D(hull.get_Item(hull.Count - 2), hull.get_Item(hull.Count - 1), pts.get_Item(num3)) <= 0f)
			{
				hull.RemoveAt(hull.Count - 1);
			}
			hull.Add(pts.get_Item(num3));
		}
		hull.RemoveAt(hull.Count - 1);
	}

	private static float Cross2D(Vector2 o, Vector2 a, Vector2 b)
	{
		return (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
	}

	private void SHClip(List<Vector2> subj, List<Vector2> clip, List<Vector2> outPoly)
	{
		if (clip.Count < 3 || subj.Count < 3)
		{
			outPoly.Clear();
			return;
		}
		outPoly.Clear();
		for (int i = 0; i < subj.Count; i++)
		{
			outPoly.Add(subj.get_Item(i));
		}
		for (int j = 0; j < clip.Count; j++)
		{
			if (outPoly.Count <= 0)
			{
				break;
			}
			m_Tmp.Clear();
			for (int k = 0; k < outPoly.Count; k++)
			{
				m_Tmp.Add(outPoly.get_Item(k));
			}
			outPoly.Clear();
			Vector2 vector = clip.get_Item(j);
			Vector2 vector2 = clip.get_Item((j + 1) % clip.Count);
			for (int l = 0; l < m_Tmp.Count; l++)
			{
				Vector2 vector3 = m_Tmp.get_Item(l);
				Vector2 vector4 = m_Tmp.get_Item((l + m_Tmp.Count - 1) % m_Tmp.Count);
				bool flag = Cross2D(vector, vector2, vector3) >= 0f;
				bool flag2 = Cross2D(vector, vector2, vector4) >= 0f;
				if (flag)
				{
					if (!flag2)
					{
						outPoly.Add(LineIntersect(vector4, vector3, vector, vector2));
					}
					outPoly.Add(vector3);
				}
				else if (flag2)
				{
					outPoly.Add(LineIntersect(vector4, vector3, vector, vector2));
				}
			}
		}
	}

	private static Vector2 LineIntersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
	{
		float num = (p1.x - p2.x) * (p3.y - p4.y) - (p1.y - p2.y) * (p3.x - p4.x);
		if (Mathf.Abs(num) < 1E-10f)
		{
			return (p1 + p2) * 0.5f;
		}
		float num2 = ((p1.x - p3.x) * (p3.y - p4.y) - (p1.y - p3.y) * (p3.x - p4.x)) / num;
		return new Vector2(p1.x + num2 * (p2.x - p1.x), p1.y + num2 * (p2.y - p1.y));
	}

	private static float PolyArea(List<Vector2> poly)
	{
		if (poly.Count < 3)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < poly.Count; i++)
		{
			Vector2 vector = poly.get_Item(i);
			Vector2 vector2 = poly.get_Item((i + 1) % poly.Count);
			num += vector.x * vector2.y - vector2.x * vector.y;
		}
		return Mathf.Abs(num) * 0.5f;
	}
}
