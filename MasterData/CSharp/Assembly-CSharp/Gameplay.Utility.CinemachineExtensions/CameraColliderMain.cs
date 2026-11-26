using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Gameplay.Utility.CinemachineExtensions;

public class CameraColliderMain : MonoBehaviour
{
	private const float void_start_angle_mount_inFace = -10f;

	private const float void_max_angle_mount_inFace = -40f;

	private const float min_angle_vehicle_inFace = 13f;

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

	[Tooltip("距离相机LookAt点位多远开始进行角色虚化")]
	public float void_npc_distance = 0.6f;

	[Tooltip("距离相机虚化检测半径")]
	public float void_npc_radius = 0.6f;

	[Tooltip("版署NPC虚化开始角度")]
	public float void_npc_angle = -10f;

	private Vector3 m_lastResult;

	private AvatarBehaviour m_biologyData;

	private AvatarBehaviour m_biologyDataChild;

	private List<AvatarBehaviour> m_allHitNpcData = new List<AvatarBehaviour>();

	private List<AvatarBehaviour> m_allNpcDataByAngle = new List<AvatarBehaviour>();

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

	private bool m_Enable;

	private CinemachineVirtualCamera m_CurrentCamera;

	private Vector3 m_lastTargetPos = Vector3.zero;

	private bool m_vehicleFaceAngleLimited;

	private float m_vehicleFaceMinAngle;

	public bool isInFace;

	public int m_targetEntityId;

	public bool Enable
	{
		get
		{
			return m_Enable;
		}
		set
		{
			m_Enable = value;
		}
	}

	private void Awake()
	{
		collideNpcLayer = LayerMask.GetMask("Character", "CharacterHit");
	}

	public void ApplyCameraCollider(WorldCinemachineCollider comp)
	{
		ClearCameraColliderData();
		if (comp == null || !comp.enabled)
		{
			m_Enable = false;
			return;
		}
		m_Enable = true;
		m_CurrentCamera = CameraManager.GetCurrentCamera() as CinemachineVirtualCamera;
		void_distance = comp.void_distance;
		hide_distance = comp.hide_distance;
		void_coefficient = comp.void_coefficient;
		void_start_angle = comp.void_start_angle;
		void_max_angle = comp.void_max_angle;
		void_npc_distance = comp.void_npc_distance;
		void_npc_radius = comp.void_npc_radius;
		void_npc_angle = comp.void_npc_angle;
		maxDistanceByNoFollow = comp.maxDistanceByNoFollow;
		void_start_angle_mount = comp.void_start_angle_mount;
		void_max_angle_mount = comp.void_max_angle_mount;
	}

	public void Tick(float deltaTime)
	{
		if (!m_Enable || EntityManager.ControllingEntity == null)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (!(EntityManager.ControllingEntity.entity is AliveEntity aliveEntity))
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
		if (m_CurrentCamera != null && CinemachineCore.Instance.IsLive(m_CurrentCamera))
		{
			m_lastTargetPos = position;
			CinemachinePOV povComponent = m_CurrentCamera.GetCinemachineComponent(CinemachineCore.Stage.Aim) as CinemachinePOV;
			FadeByDistanceToCamera(m_CurrentCamera, povComponent, mainCamera.transform.position, position);
			FadeNpcByDistanceToCamera(mainCamera.transform.position, position, povComponent);
			if ((bool)m_biologyDataChild)
			{
				float fadeVal = m_biologyData.renderBev.GetFadeVal(ERenderLayer.Camera);
				m_biologyDataChild.renderBev.ApplyFade(fadeVal, ERenderLayer.Camera);
			}
		}
		else
		{
			FadeNpcByDistanceToCamera(mainCamera.transform.position, position, null);
			if ((bool)m_biologyDataChild)
			{
				float fadeVal2 = m_biologyData.renderBev.GetFadeVal(ERenderLayer.Camera);
				m_biologyDataChild.renderBev.ApplyFade(fadeVal2, ERenderLayer.Camera);
			}
		}
	}

	private void FadeByDistanceToCamera(CinemachineVirtualCameraBase vcam, CinemachinePOV povComponent, Vector3 camPos, Vector3 targetPos)
	{
		if (vcam == null)
		{
			return;
		}
		if (povComponent != null)
		{
			bool flag = isInFace && EntityManager.ControllingEntity.entity is MountEntity mountEntity && mountEntity.data.mountType == EMountType.Vehicle && mountEntity.data.rider?.GetEntity<AliveEntity>() != null;
			if (flag)
			{
				if (!m_vehicleFaceAngleLimited)
				{
					m_vehicleFaceMinAngle = povComponent.m_VerticalAxis.m_MinValue;
				}
				povComponent.m_VerticalAxis.m_MinValue = Mathf.Max(m_vehicleFaceMinAngle, 13f);
			}
			else if (m_vehicleFaceAngleLimited)
			{
				povComponent.m_VerticalAxis.m_MinValue = m_vehicleFaceMinAngle;
			}
			m_vehicleFaceAngleLimited = flag;
		}
		int entityId = EntityManager.ControllingEntity.entity.data.entityId;
		if (entityId != m_targetEntityId)
		{
			m_targetEntityId = entityId;
			if ((bool)m_biologyData)
			{
				m_biologyData.renderBev.ApplyFade(1f, ERenderLayer.Camera);
				ChangeFade(m_biologyData.entityAgent.entityId, 1f);
			}
			AliveEntity entity = EntityManager.GetEntity(m_targetEntityId).GetEntity<AliveEntity>();
			m_biologyData = entity.avatarBehaviour;
		}
		int entityId2 = m_biologyData.entityAgent.entityId;
		EEntityType entityType = EntityManager.GetEntity(entityId2).entity.data.entityType;
		if (entityType != EEntityType.Hero && entityType != EEntityType.Mount && entityType != EEntityType.ControllableEntity)
		{
			return;
		}
		if (EntityManager.GetEntity(entityId2).entity is HeroEntity heroEntity && heroEntity.data.IsInTimelineBehavior)
		{
			m_biologyData.renderBev.ApplyFade(1f, ERenderLayer.Camera);
			ChangeFade(entityId2, 1f);
			return;
		}
		float magnitude = (camPos - targetPos).magnitude;
		float num = 0f;
		float num2 = void_distance;
		float num3 = void_start_angle;
		float num4 = void_max_angle;
		float num5 = hide_distance;
		if (EntityManager.ControllingEntity.entity is MountEntity mountEntity2)
		{
			AliveEntity aliveEntity = mountEntity2.data.rider?.GetEntity<AliveEntity>();
			if (m_biologyDataChild == null || m_biologyDataChild.entityAgent.entityId != aliveEntity?.data.entityId)
			{
				m_biologyDataChild = aliveEntity?.avatarBehaviour;
			}
			if (aliveEntity != null && isInFace)
			{
				num3 = -10f;
				num4 = -40f;
				num2 = aliveEntity.data.characterControlProperty.characterMovement.radius;
			}
			else
			{
				num3 = void_start_angle_mount;
				num4 = void_max_angle_mount;
				num2 = mountEntity2.data.characterControlProperty.characterMovement.radius * 1.5f;
			}
		}
		else
		{
			AliveEntity entity2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
			if (entity2.state.IsSwimming() && !entity2.data.animator.GetCurrentStateName(0).Contains("Idle"))
			{
				num5 = entity2.characterMovement.height * 0.5f;
				num2 = num5 * 1.5f;
			}
		}
		if (Vector3.Dot(CameraManager.mainCamera.transform.forward, targetPos - camPos) < 0f)
		{
			num = 0f;
		}
		else if (magnitude <= num2)
		{
			float num6 = 1f;
			num6 = ((!(num5 >= num2)) ? Mathf.Pow(math.max(magnitude - num5, 0f) / (num2 - num5), void_coefficient) : 1f);
			num = num6;
		}
		else
		{
			num = 1f;
		}
		if (povComponent == null)
		{
			m_biologyData.renderBev.ApplyFade(num, ERenderLayer.Camera);
			ChangeFade(m_biologyData.entityAgent.entityId, m_biologyData.renderBev.GetFadeVal());
			return;
		}
		if (povComponent.m_VerticalAxis.Value > num3)
		{
			m_biologyData.renderBev.ApplyFade(num, ERenderLayer.Camera);
			ChangeFade(m_biologyData.entityAgent.entityId, m_biologyData.renderBev.GetFadeVal());
			return;
		}
		float value = povComponent.m_VerticalAxis.Value;
		if (!(num4 >= num3))
		{
			value = Mathf.Clamp(value, num4, num3);
			float num7 = Mathf.Pow(Mathf.Abs((value - num4) / (num3 - num4)), void_coefficient);
			float num8 = (((double)num7 < 0.01) ? 0f : num7);
			float val = ((num8 <= num) ? num8 : num);
			m_biologyData.renderBev.ApplyFade(val, ERenderLayer.Camera);
			ChangeFade(m_biologyData.entityAgent.entityId, m_biologyData.renderBev.GetFadeVal());
		}
	}

	private void FadeNpcByDistanceToCamera(Vector3 camPos, Vector3 targetPos, CinemachinePOV povComponent)
	{
		closestHits.Clear();
		Ray ray = new Ray(camPos, targetPos - camPos);
		int num = Physics.SphereCastNonAlloc(ray.origin, void_npc_radius, ray.direction, m_rayCastHit, 0.5f, collideNpcLayer);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				RaycastHit value = m_rayCastHit[i];
				PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(value.collider);
				if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle?.entity?.data != null)
				{
					int entityId = entityFromCollider.entityHandle.entity.data.entityId;
					float num2 = Vector3.Distance(camPos, value.collider.ClosestPoint(camPos));
					if (!closestHits.ContainsKey(entityId) || num2 < Vector3.Distance(camPos, closestHits.get_Item(entityId).collider.ClosestPoint(camPos)))
					{
						closestHits.set_Item(entityId, value);
					}
				}
			}
			if (m_allHitNpcData.Count > 0)
			{
				for (int j = 0; j < m_allHitNpcData.Count; j++)
				{
					if (!(m_allHitNpcData.get_Item(j) == null))
					{
						m_allHitNpcData.get_Item(j).renderBev.ApplyFade(1f, ERenderLayer.Camera);
						ChangeFade(m_allHitNpcData.get_Item(j).entityAgent.entityId, m_allHitNpcData.get_Item(j).renderBev.GetFadeVal());
					}
				}
				m_allHitNpcData.Clear();
			}
			{
				foreach (KeyValuePair<int, RaycastHit> closestHit in closestHits)
				{
					RaycastHit value2 = closestHit.Value;
					AvatarBehaviour avatarBehaviour = (CollisionManager.GetEntityFromCollider(value2.collider).entityHandle?.GetEntity<AliveEntity>())?.avatarBehaviour;
					if (avatarBehaviour == null)
					{
						continue;
					}
					Vector3 center = value2.collider.bounds.center;
					Vector3 vector = value2.collider.ClosestPoint(camPos);
					if (vector == camPos)
					{
						Vector3 normalized = (camPos - center).normalized;
						vector = value2.collider.ClosestPoint(camPos + normalized * 10f);
					}
					float num3 = Vector2.Distance(value2.transform.position.ToVector2XZ(), vector.ToVector2XZ());
					if (!(avatarBehaviour != null) || !IsNpcBiologyData(avatarBehaviour))
					{
						continue;
					}
					m_allHitNpcData.Add(avatarBehaviour);
					Vector3 vector2 = new Vector3(value2.transform.position.x, camPos.y, value2.transform.position.z);
					float magnitude = (camPos - vector2).magnitude;
					if (magnitude <= void_npc_distance + num3)
					{
						float num4 = Mathf.Pow(magnitude / (void_npc_distance + num3), void_coefficient);
						float val = (((double)num4 < 0.0) ? 0f : num4);
						avatarBehaviour.renderBev.ApplyFade(val, ERenderLayer.Camera);
						float num5 = 1f;
						if (povComponent != null && povComponent.m_VerticalAxis.Value <= void_npc_angle)
						{
							float num6 = Mathf.Abs(void_npc_angle);
							float num7 = Mathf.Abs(povComponent.m_VerticalAxis.m_MinValue);
							float num8 = Mathf.Abs(void_max_angle);
							float num9 = ((num7 <= num8) ? num7 : num8);
							float num10 = Mathf.Abs(povComponent.m_VerticalAxis.Value);
							float num11 = 1f - Mathf.Pow((num10 - num6) / (num9 - num6), void_coefficient);
							num5 = (((double)num11 < 0.01) ? 0f : num11);
						}
						val = ((num5 <= num4) ? num5 : num4);
						avatarBehaviour.renderBev.ApplyFade(val, ERenderLayer.Camera);
					}
					else
					{
						avatarBehaviour.renderBev.ApplyFade(1f, ERenderLayer.Camera);
					}
					ChangeFade(avatarBehaviour.entityAgent.entityId, avatarBehaviour.renderBev.GetFadeVal());
				}
				return;
			}
		}
		if (m_allHitNpcData.Count <= 0)
		{
			return;
		}
		for (int k = 0; k < m_allHitNpcData.Count; k++)
		{
			if (!(m_allHitNpcData.get_Item(k) == null))
			{
				m_allHitNpcData.get_Item(k).renderBev.ApplyFade(1f, ERenderLayer.Camera);
				ChangeFade(m_allHitNpcData.get_Item(k).entityAgent.entityId, m_allHitNpcData.get_Item(k).renderBev.GetFadeVal());
			}
		}
		m_allHitNpcData.Clear();
	}

	private bool IsNpcBiologyData(AvatarBehaviour data)
	{
		if (object.Equals(data, m_biologyData))
		{
			return false;
		}
		if ((bool)m_biologyDataChild && object.Equals(data, m_biologyDataChild))
		{
			return false;
		}
		return true;
	}

	private void ChangeFade(int entityId, float fade)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity != null && !Mathf.Approximately(((AliveData)aliveEntity.entity.data).weaponProperty.fadeValue, fade))
		{
			GenericFloatTransmitArgs genericFloatTransmitArgs = ClassManager.Get<GenericFloatTransmitArgs>();
			genericFloatTransmitArgs.value = fade;
			aliveEntity.entity.Transmit(ETransmitType.ChangeWeaponFade, genericFloatTransmitArgs);
			genericFloatTransmitArgs.Free();
		}
	}

	private void ClearCameraColliderData()
	{
		if (m_vehicleFaceAngleLimited && m_CurrentCamera != null)
		{
			CinemachinePOV cinemachineComponent = m_CurrentCamera.GetCinemachineComponent<CinemachinePOV>();
			if (cinemachineComponent != null)
			{
				cinemachineComponent.m_VerticalAxis.m_MinValue = m_vehicleFaceMinAngle;
			}
		}
		m_vehicleFaceAngleLimited = false;
		if ((bool)m_biologyDataChild)
		{
			m_biologyDataChild.renderBev.ApplyFade(1f, ERenderLayer.Camera);
			ChangeFade(m_biologyDataChild.entityAgent.entityId, m_biologyDataChild.renderBev.GetFadeVal());
			m_biologyDataChild = null;
		}
		if ((bool)m_biologyData)
		{
			m_biologyData.renderBev.ApplyFade(1f, ERenderLayer.Camera);
			ChangeFade(m_biologyData.entityAgent.entityId, m_biologyData.renderBev.GetFadeVal());
			m_biologyData = null;
		}
		if (m_allHitNpcData.Count > 0)
		{
			for (int i = 0; i < m_allHitNpcData.Count; i++)
			{
				if (!(m_allHitNpcData.get_Item(i) == null))
				{
					m_allHitNpcData.get_Item(i).renderBev.ApplyFade(1f, ERenderLayer.Camera);
					ChangeFade(m_allHitNpcData.get_Item(i).entityAgent.entityId, m_allHitNpcData.get_Item(i).renderBev.GetFadeVal());
				}
			}
			m_allHitNpcData.Clear();
		}
		if (m_allNpcDataByAngle.Count > 0)
		{
			for (int j = 0; j < m_allNpcDataByAngle.Count; j++)
			{
				if (!(m_allNpcDataByAngle.get_Item(j) == null))
				{
					m_allNpcDataByAngle.get_Item(j).renderBev.ApplyFade(1f, ERenderLayer.Camera);
					ChangeFade(m_allNpcDataByAngle.get_Item(j).entityAgent.entityId, m_allNpcDataByAngle.get_Item(j).renderBev.GetFadeVal());
				}
			}
			m_allNpcDataByAngle.Clear();
		}
		m_lastTargetPos = Vector3.zero;
		m_targetEntityId = 0;
	}
}
