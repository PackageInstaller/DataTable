using System;
using System.Collections.Generic;
using Cinemachine.Utility;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Cinemachine;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[ExecuteInEditMode]
[AddComponentMenu("")]
[SaveDuringPlay]
public class WorldCinemachineCollider : CinemachineExtension
{
	public bool applyCollision = true;

	public bool useLookAt;

	[Range(0f, 1.5f)]
	public float radius = 0.1f;

	[Tooltip("The Unity layer mask against which the collider will raycast")]
	public LayerMask collideAgainst = 1;

	[Tooltip("退出碰撞后回到原始位置的阻尼时间")]
	public float m_damping = 3.5f;

	public float m_damplingTime = 3.5f;

	[Range(3f, 5f)]
	[Tooltip("缓动系数，越大缓动曲线越陡后续衰减越明显")]
	public int coefficient = 3;

	[Tooltip("距离相机LookAt点位多远开始进行角色虚化")]
	public float void_distance = 0.6f;

	[Tooltip("距离相机LookAt点位多远完全虚化")]
	public float hide_distance = 0.3f;

	[Range(1f, 5f)]
	[Tooltip("虚化强度系数,越大虚化越明显越快")]
	public int void_coefficient = 3;

	[Tooltip("虚化开始的负角度")]
	public float void_start_angle = -10f;

	[Tooltip("最大和谐负角度")]
	public float void_max_angle = -50f;

	private LayerMask collideNpcLayer;

	private CinemachineCameraOffset m_cinemachineCameraOffset;

	[Tooltip("距离相机LookAt点位多远开始进行角色虚化")]
	public float void_npc_distance = 0.6f;

	[Tooltip("距离相机虚化检测半径")]
	public float void_npc_radius = 0.6f;

	[Tooltip("版署NPC虚化开始角度")]
	public float void_npc_angle = -10f;

	[Range(0f, 4f)]
	public float voidNpcRadius = 3f;

	private Vector3 m_lastResult;

	private readonly Collider[] m_overlapColliders = new Collider[16];

	private readonly List<Collider> m_sphereContacts = new List<Collider>(16);

	private GameObject m_sphereProbeObject;

	private SphereCollider m_sphereProbe;

	private const float sphere_clear_margin = 0.01f;

	private const float sphere_guard_reduce = 0.03f;

	private BiologyAvatar m_biologyData;

	private BiologyAvatar m_biologyDataChild;

	private List<BiologyAvatar> m_allHitNpcData = new List<BiologyAvatar>();

	private List<BiologyAvatar> m_allNpcDataByAngle = new List<BiologyAvatar>();

	private RaycastHit[] m_rayCastHit = new RaycastHit[8];

	private RaycastHit[] m_rayAngleCastHit = new RaycastHit[10];

	private Transform m_targetTrans;

	private bool m_checkWater;

	private Dictionary<int, RaycastHit> closestHits = new Dictionary<int, RaycastHit>();

	[Tooltip("坐骑时虚化开始的负角度")]
	public float void_start_angle_mount = -10f;

	[Tooltip("坐骑时虚化结束负角度")]
	public float void_max_angle_mount = -50f;

	public float maxDistanceByNoFollow;

	[Tooltip("拥有当前相机的对象")]
	public Transform cameraOwner;

	public bool cameraDebug;

	private RaycastHit[] mHit = new RaycastHit[16];

	private bool m_isStart;

	private bool m_isLive;

	public void SetCameraOwner(Transform _cameraOwner)
	{
		cameraOwner = _cameraOwner;
	}

	public void SetCinemachineCameraOffset(CinemachineCameraOffset offset)
	{
		m_cinemachineCameraOffset = offset;
		if (m_cinemachineCameraOffset != null)
		{
			m_cinemachineCameraOffset.enabled = false;
		}
	}

	protected override void Awake()
	{
		collideNpcLayer = LayerMask.GetMask("Character", "CharacterHit");
		if ((double)radius < 0.25)
		{
			radius = 0.25f;
		}
		base.Awake();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_lastResult = Vector3.zero;
		m_isStart = false;
		m_isLive = false;
		m_sphereContacts.Clear();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(OnCameraPreCull));
	}

	private void OnDisable()
	{
		cameraOwner = null;
		m_sphereContacts.Clear();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(OnCameraPreCull));
	}

	private new void OnDestroy()
	{
		if (!(m_sphereProbeObject == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(m_sphereProbeObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(m_sphereProbeObject);
			}
			m_sphereProbeObject = null;
			m_sphereProbe = null;
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			if (m_isLive && !CameraManager.GetMainCameraBrain().IsLive(VirtualCamera))
			{
				m_isLive = false;
			}
			if (!m_isLive && CameraManager.GetMainCameraBrain().IsLive(VirtualCamera))
			{
				m_isLive = true;
			}
		}
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (!m_isStart)
		{
			m_isStart = true;
		}
		else
		{
			if (!m_isLive)
			{
				return;
			}
			HandleCameraOffset(stage, ref state);
			if (stage == CinemachineCore.Stage.Body)
			{
				Vector3 correctedPosition = state.CorrectedPosition;
				if (!applyCollision || EntityManager.ControllingEntity == null || !(EntityManager.ControllingEntity.entity is AliveEntity aliveEntity))
				{
					return;
				}
				Vector3 cameraOffset = CameraUtility.GetCameraOffset();
				if (cameraOffset.y == 0f)
				{
					cameraOffset.y = aliveEntity.characterMovement.height * 0.8f;
				}
				Vector3 position = aliveEntity.data.transform.position;
				position += cameraOffset;
				if (aliveEntity.data.characterControlProperty.enableMovement && aliveEntity.data.characterControlProperty.IsInWater())
				{
					float y = Mathf.Max(position.y, aliveEntity.data.characterControlProperty.waterLevel + radius + 0.1f);
					position.y = y;
				}
				state.PositionCorrection += RespectCameraTargetRay(correctedPosition, position, deltaTime);
			}
			if (stage != CinemachineCore.Stage.Finalize)
			{
				return;
			}
			if (!applyCollision || EntityManager.ControllingEntity == null)
			{
				m_sphereContacts.Clear();
				return;
			}
			Vector3 correctedPosition2 = state.CorrectedPosition;
			if (deltaTime < 0f || !vcam.PreviousStateIsValid)
			{
				m_sphereContacts.Clear();
			}
			RefreshSphereContacts(correctedPosition2);
			float num = Mathf.Max(0.1f, radius - 0.03f);
			if (m_sphereContacts.Count == 0 && !Physics.CheckSphere(correctedPosition2, num, collideAgainst, QueryTriggerInteraction.UseGlobal))
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < 2; i++)
			{
				if (!ResolveCameraSphere(correctedPosition2 + zero, out var pushOut, maintainClearance: true))
				{
					break;
				}
				zero += pushOut;
				if (!Physics.CheckSphere(correctedPosition2 + zero, num, collideAgainst, QueryTriggerInteraction.UseGlobal))
				{
					break;
				}
			}
			if (zero != Vector3.zero)
			{
				state.PositionCorrection += zero;
				if (cameraDebug)
				{
					CameraUtility.DrawDebugSphere(correctedPosition2 + zero, radius, Color.red, 0.1f);
				}
			}
		}
	}

	private void HandleCameraOffset(CinemachineCore.Stage stage, ref CameraState state)
	{
		if (!(m_cinemachineCameraOffset == null) && !m_cinemachineCameraOffset.enabled && stage == m_cinemachineCameraOffset.m_ApplyAfter)
		{
			bool num = m_cinemachineCameraOffset.m_PreserveComposition && state.HasLookAt && stage > CinemachineCore.Stage.Body;
			Vector3 vector = Vector2.zero;
			if (num)
			{
				vector = state.RawOrientation.GetCameraRotationToTarget(state.ReferenceLookAt - state.CorrectedPosition, state.ReferenceUp);
			}
			Vector3 vector2 = state.RawOrientation * m_cinemachineCameraOffset.m_Offset;
			state.PositionCorrection += vector2;
			if (!num)
			{
				state.ReferenceLookAt += vector2;
				return;
			}
			Quaternion orient = Quaternion.LookRotation(state.ReferenceLookAt - state.CorrectedPosition, state.ReferenceUp);
			orient = orient.ApplyCameraRotation(-vector, state.ReferenceUp);
			state.RawOrientation = orient;
		}
	}

	private Vector3 CheckColliderTargetRay(Vector3 camPos, Vector3 targetPos)
	{
		Vector3 vector = Vector3.zero;
		float magnitude = (camPos - targetPos).magnitude;
		Ray ray = new Ray(targetPos, camPos - targetPos);
		int num = Physics.SphereCastNonAlloc(ray.origin, radius, ray.direction, mHit, magnitude, collideAgainst, QueryTriggerInteraction.UseGlobal);
		if (num > 0)
		{
			float num2 = 0f;
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < num; i++)
			{
				if (mHit[i].collider.isTrigger && mHit[i].collider.gameObject.layer != 4)
				{
					continue;
				}
				if (mHit[i].distance == 0f)
				{
					if (mHit[i].collider.gameObject.layer == 4)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				Vector3 vector2 = ray.GetPoint(mHit[i].distance) - camPos;
				if (vector2.magnitude >= num2)
				{
					num2 = vector2.magnitude;
					m_damping = m_damplingTime;
					vector = vector2;
					m_lastResult = vector2;
				}
			}
			if (flag | flag2)
			{
				Vector3 zero = Vector3.zero;
				int layerMask = collideAgainst;
				Ray ray2 = default;
				if (flag)
				{
					zero = targetPos + Vector3.up * radius;
					ray2 = new Ray(zero, camPos - zero);
					num = Physics.SphereCastNonAlloc(ray2.origin, radius, ray2.direction, mHit, (camPos - zero).magnitude, layerMask, QueryTriggerInteraction.UseGlobal);
				}
				else
				{
					zero = targetPos - ray.direction * radius;
					ray2 = new Ray(zero, camPos - zero);
					num = Physics.RaycastNonAlloc(ray2.origin, ray2.direction, mHit, (camPos - zero).magnitude, layerMask, QueryTriggerInteraction.UseGlobal);
				}
				if (num > 0)
				{
					for (int j = 0; j < num; j++)
					{
						if (mHit[j].distance != 0f && (!mHit[j].collider.isTrigger || mHit[j].collider.gameObject.layer == 4))
						{
							float num3 = ((mHit[j].distance < 1f) ? 2f : 3f);
							float distance = Mathf.Max(0f, mHit[j].distance - radius * num3);
							Vector3 vector3 = ray2.GetPoint(distance) - camPos;
							if (vector3.magnitude >= num2)
							{
								num2 = vector3.magnitude;
								m_damping = m_damplingTime;
								vector = vector3;
								m_lastResult = vector3;
							}
						}
					}
				}
			}
		}
		if (cameraDebug)
		{
			Debug.DrawLine(targetPos, camPos, Color.magenta, 0.1f);
			CameraUtility.DrawDebugSphere(targetPos, radius, Color.yellow, 0.1f);
			CameraUtility.DrawDebugSphere(camPos, radius, Color.green, 0.1f);
			CameraUtility.DrawDebugSphere(camPos + vector, radius, Color.white, 0.1f);
		}
		return vector;
	}

	private Vector3 RespectCameraTargetNoFollowRay(Vector3 camPos, Vector3 targetPos, float deltaTime)
	{
		Vector3 vector = CheckColliderTargetRay(camPos, targetPos);
		if (m_lastResult != Vector3.zero && vector == Vector3.zero)
		{
			m_lastResult = Vector3.zero;
			return Vector3.zero;
		}
		return vector;
	}

	private Vector3 RespectCameraTargetRay(Vector3 camPos, Vector3 targetPos, float deltaTime)
	{
		Vector3 vector = CheckColliderTargetRay(camPos, targetPos);
		if (m_lastResult != Vector3.zero && vector == Vector3.zero)
		{
			Vector3 normalized = (targetPos - camPos).normalized;
			float magnitude = m_lastResult.magnitude;
			if (magnitude >= 10f)
			{
				m_damping = m_damplingTime;
				m_lastResult = Vector3.zero;
				return m_lastResult;
			}
			Vector3 vector2 = Vector3.Slerp(normalized * magnitude, Vector3.zero, AttenuationTime(1f - (m_damping - deltaTime) / m_damplingTime));
			m_damping -= deltaTime;
			if (vector2 == Vector3.zero)
			{
				m_damping = m_damplingTime;
				m_lastResult = Vector3.zero;
			}
			return vector2;
		}
		return vector;
	}

	private static bool IsClosestPointSupported(Collider collision)
	{
		if (collision is BoxCollider || collision is SphereCollider || collision is CapsuleCollider)
		{
			return true;
		}
		MeshCollider meshCollider = collision as MeshCollider;
		if (meshCollider != null)
		{
			return meshCollider.convex;
		}
		return false;
	}

	private static Vector3 GetClosestPoint(Collider collision, Vector3 point)
	{
		if (IsClosestPointSupported(collision))
		{
			return collision.ClosestPoint(point);
		}
		return collision.bounds.ClosestPoint(point);
	}

	private void RefreshSphereContacts(Vector3 camPos)
	{
		float num = radius + 0.01f;
		for (int num2 = m_sphereContacts.Count - 1; num2 >= 0; num2--)
		{
			Collider collider = m_sphereContacts.get_Item(num2);
			if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy || (collideAgainst.value & (1 << collider.gameObject.layer)) == 0 || (collider.isTrigger && collider.gameObject.layer != 4))
			{
				m_sphereContacts.RemoveAt(num2);
			}
			else if ((camPos - GetClosestPoint(collider, camPos)).sqrMagnitude >= num * num)
			{
				m_sphereContacts.RemoveAt(num2);
			}
		}
	}

	private bool ResolveCameraSphere(Vector3 camPos, out Vector3 pushOut, bool maintainClearance = false)
	{
		pushOut = Vector3.zero;
		EnsureSphereProbe();
		float num = ((maintainClearance && m_sphereContacts.Count > 0) ? (radius + 0.01f) : radius);
		int num2 = Physics.OverlapSphereNonAlloc(camPos, num, m_overlapColliders, collideAgainst, QueryTriggerInteraction.UseGlobal);
		if (num2 <= 0)
		{
			return false;
		}
		float num3 = 0f;
		Vector3 vector = Vector3.zero;
		m_sphereProbe.enabled = true;
		try
		{
			for (int i = 0; i < num2; i++)
			{
				Collider collider = m_overlapColliders[i];
				if (collider == null || collider == m_sphereProbe || (collider.isTrigger && collider.gameObject.layer != 4))
				{
					continue;
				}
				if (!Physics.ComputePenetration(m_sphereProbe, camPos, Quaternion.identity, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance))
				{
					direction = camPos - GetClosestPoint(collider, camPos);
					distance = radius - direction.magnitude;
				}
				bool flag = maintainClearance && m_sphereContacts.Contains(collider);
				if (direction.sqrMagnitude <= 1E-08f || (!flag && distance <= 0f))
				{
					continue;
				}
				float num4 = distance + 0.01f;
				if (!(num4 <= 0f))
				{
					if (maintainClearance && !flag)
					{
						m_sphereContacts.Add(collider);
					}
					if (num4 > num3)
					{
						num3 = num4;
						vector = direction.normalized * num4;
					}
				}
			}
		}
		finally
		{
			m_sphereProbe.enabled = false;
		}
		if (num3 <= 0f)
		{
			return false;
		}
		pushOut = vector;
		return true;
	}

	private void EnsureSphereProbe()
	{
		if (m_sphereProbe != null)
		{
			m_sphereProbe.radius = radius;
			return;
		}
		m_sphereProbeObject = new GameObject("CinemachineCameraColliderProbe");
		m_sphereProbeObject.hideFlags = HideFlags.HideAndDontSave;
		m_sphereProbe = m_sphereProbeObject.AddComponent<SphereCollider>();
		m_sphereProbe.isTrigger = false;
		m_sphereProbe.enabled = false;
	}

	private void OnCameraPreCull(Camera camera)
	{
		if (m_isLive && applyCollision && !(camera == null) && !(camera != CameraManager.mainCamera))
		{
			Vector3 position = camera.transform.position;
			if (Physics.CheckSphere(position, Mathf.Max(0.1f, radius - 0.03f), collideAgainst, QueryTriggerInteraction.UseGlobal) && ResolveCameraSphere(position, out var pushOut))
			{
				camera.transform.position += pushOut;
			}
		}
	}

	private float AttenuationTime(float time)
	{
		return 1f - Mathf.Pow(1f - time, coefficient);
	}
}
