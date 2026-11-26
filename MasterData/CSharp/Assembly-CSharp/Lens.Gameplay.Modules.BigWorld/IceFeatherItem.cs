using System.Collections.Generic;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class IceFeatherItem : ItemEntity
{
	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_dir;

	private float m_duration;

	private Dictionary<int, int> m_elementKnockBackIdMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_elementSkillIndexMap = new Dictionary<int, int>();

	private float m_checkTargetRadius;

	private List<Collider> m_colliders;

	private readonly RaycastHit[] m_castHits = new RaycastHit[16];

	private const int CollisionLayerMask = 5121;

	private const float MinMoveDistance = 0.001f;

	public override void OnBorn()
	{
		base.OnBorn();
		if (!data.isMainControl)
		{
			return;
		}
		AliveEntity entity = BindHandle.GetEntity<AliveEntity>();
		if (entity?.data != null)
		{
			entity.data.onAddElement.Add(OnAddElement);
			if (m_colliders == null)
			{
				m_colliders = new List<Collider>();
			}
			m_colliders.Clear();
			(entity.avatarBehaviour as ICollider)?.GetAllColliders(m_colliders);
			model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
			m_animator = model.Get<Animator>();
		}
	}

	public override void OnReset()
	{
		m_animator = null;
		m_colliders?.Clear();
		m_elementKnockBackIdMap?.Clear();
		m_elementSkillIndexMap?.Clear();
		AliveEntity entity = BindHandle.GetEntity<AliveEntity>();
		if (entity?.data != null)
		{
			entity.data.onAddElement.Remove(OnAddElement);
		}
		base.OnReset();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (m_hasLoadedConfig && m_distanceCurve != null && m_currentTime <= m_duration)
		{
			float num = deltaTime;
			float num2 = m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime);
			m_lastTime = m_currentTime;
			AdjustMoveDirection(num2);
			Vector3 velocity = m_dir * num2 / num;
			Translate(velocity, num);
			m_currentTime += num;
		}
	}

	private void AdjustMoveDirection(float moveDistance)
	{
		if (BindHandle.GetEntity<AliveEntity>() == null || m_colliders == null || Mathf.Abs(moveDistance) <= 0.001f)
		{
			return;
		}
		Vector3 vector = ((moveDistance > 0f) ? m_dir : (-m_dir));
		if (vector.sqrMagnitude <= 0f)
		{
			return;
		}
		vector.Normalize();
		if (TryGetNearestCastHit(vector, Mathf.Abs(moveDistance), out var nearestHit))
		{
			Vector3 planeNormal = Vector3.ProjectOnPlane(nearestHit.normal, Vector3.up);
			if (planeNormal.sqrMagnitude <= 0f)
			{
				planeNormal = nearestHit.normal;
			}
			Vector3 normalized = Vector3.ProjectOnPlane(vector, planeNormal).normalized;
			if (normalized.sqrMagnitude <= 0f)
			{
				StopMove();
			}
			else
			{
				m_dir = ((moveDistance > 0f) ? normalized : (-normalized));
			}
		}
	}

	private bool TryGetNearestCastHit(Vector3 castDir, float distance, out RaycastHit nearestHit)
	{
		nearestHit = default;
		float num = float.MaxValue;
		for (int i = 0; i < m_colliders.Count; i++)
		{
			Collider collider = m_colliders.get_Item(i);
			if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy)
			{
				continue;
			}
			int num2 = 0;
			if (collider is SphereCollider sphereCollider)
			{
				num2 = Physics.SphereCastNonAlloc(sphereCollider.transform.TransformPoint(sphereCollider.center), GetSphereRadius(sphereCollider), castDir, m_castHits, distance, 5121, QueryTriggerInteraction.Ignore);
			}
			else if (collider is BoxCollider { transform: var transform } boxCollider)
			{
				num2 = Physics.BoxCastNonAlloc(transform.TransformPoint(boxCollider.center), Vector3.Scale(boxCollider.size * 0.5f, Abs(transform.lossyScale)), castDir, m_castHits, transform.rotation, distance, 5121, QueryTriggerInteraction.Ignore);
			}
			else
			{
				if (!(collider is CapsuleCollider capsuleCollider))
				{
					continue;
				}
				CapsuleRaycast capsuleRaycast = CreateCapsuleRaycast(capsuleCollider);
				num2 = Physics.CapsuleCastNonAlloc(capsuleRaycast.point1, capsuleRaycast.point2, capsuleRaycast.radius, castDir, m_castHits, distance, 5121, QueryTriggerInteraction.Ignore);
			}
			for (int j = 0; j < num2; j++)
			{
				RaycastHit raycastHit = m_castHits[j];
				if (!(raycastHit.collider == null) && !(raycastHit.distance < 0f) && !(raycastHit.distance >= num))
				{
					nearestHit = raycastHit;
					num = raycastHit.distance;
				}
			}
		}
		return num < float.MaxValue;
	}

	private static float GetSphereRadius(SphereCollider sphereCollider)
	{
		Vector3 vector = Abs(sphereCollider.transform.lossyScale);
		float num = Mathf.Max(vector.x, Mathf.Max(vector.y, vector.z));
		return sphereCollider.radius * num;
	}

	private static CapsuleRaycast CreateCapsuleRaycast(CapsuleCollider capsuleCollider)
	{
		Transform transform = capsuleCollider.transform;
		Vector3 vector = transform.TransformPoint(capsuleCollider.center);
		Vector3 scale = Abs(transform.lossyScale);
		float axisScale = GetAxisScale(scale, capsuleCollider.direction);
		float capsuleRadiusScale = GetCapsuleRadiusScale(scale, capsuleCollider.direction);
		float num = capsuleCollider.radius * capsuleRadiusScale;
		float num2 = Mathf.Max(capsuleCollider.height * axisScale, num * 2f);
		Vector3 capsuleAxis = GetCapsuleAxis(transform, capsuleCollider.direction);
		float num3 = Mathf.Max(0f, num2 * 0.5f - num);
		return new CapsuleRaycast
		{
			center = vector,
			point1 = vector + capsuleAxis * num3,
			point2 = vector - capsuleAxis * num3,
			radius = num
		};
	}

	private static Vector3 GetCapsuleAxis(Transform transform, int direction)
	{
		return direction switch
		{
			0 => transform.right.normalized, 
			1 => transform.up.normalized, 
			2 => transform.forward.normalized, 
			_ => transform.up.normalized, 
		};
	}

	private static float GetAxisScale(Vector3 scale, int direction)
	{
		return direction switch
		{
			0 => scale.x, 
			1 => scale.y, 
			2 => scale.z, 
			_ => scale.y, 
		};
	}

	private static float GetCapsuleRadiusScale(Vector3 scale, int direction)
	{
		return direction switch
		{
			0 => Mathf.Max(scale.y, scale.z), 
			1 => Mathf.Max(scale.x, scale.z), 
			2 => Mathf.Max(scale.x, scale.y), 
			_ => Mathf.Max(scale.x, scale.z), 
		};
	}

	private static Vector3 Abs(Vector3 value)
	{
		return new Vector3(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
	}

	private void StopMove()
	{
		m_distanceCurve = null;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_duration = 0f;
		m_dir = Vector3.zero;
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_checkTargetRadius = data.behaviourData.GetValue<float>("CheckTargetRadius");
		m_elementKnockBackIdMap.Clear();
		m_elementSkillIndexMap.Clear();
		string[] array = data.behaviourData.GetValue<string>("HitKnockBackElementIds")?.Split('_');
		string[] array2 = data.behaviourData.GetValue<string>("HitKnockBackIds")?.Split('_');
		int num = Mathf.Min(array?.Length ?? 0, array2?.Length ?? 0);
		for (int i = 0; i < num; i++)
		{
			if (int.TryParse(array[i], out var result) && int.TryParse(array2[i], out var result2))
			{
				m_elementKnockBackIdMap.set_Item(result, result2);
			}
		}
		string[] array3 = data.behaviourData.GetValue<string>("HitSkillElementIds")?.Split('_');
		string[] array4 = data.behaviourData.GetValue<string>("HitSkillIndexes")?.Split('_');
		num = Mathf.Min(array3?.Length ?? 0, array4?.Length ?? 0);
		for (int j = 0; j < num; j++)
		{
			if (int.TryParse(array3[j], out var result3) && int.TryParse(array4[j], out var result4))
			{
				m_elementSkillIndexMap.set_Item(result3, result4);
			}
		}
	}

	private void OnAddElement(BaseElement element)
	{
		m_elementKnockBackIdMap.TryGetValue(element.elementConfigId, out var value);
		if (value != 0)
		{
			Vector3 normalized = Vector3.ProjectOnPlane(BindHandle.GetEntity<AliveEntity>().transform.position - element.creator.entity.transform.position, Vector3.up).normalized;
			if (normalized.sqrMagnitude > 0f)
			{
				TKnockBackSubGroup knockBackConfigById = SkillUtility.GetKnockBackConfigById(value, 10000);
				if (knockBackConfigById != null)
				{
					m_distanceCurve = knockBackConfigById.currentMoveTypeKnockBack.distanceCurve;
					m_duration = knockBackConfigById.currentMoveTypeKnockBack.duration;
					m_currentTime -= m_lastTime;
					m_lastTime = 0f;
					m_dir = normalized;
				}
			}
		}
		if (m_elementSkillIndexMap.TryGetValue(element.elementConfigId, out var value2))
		{
			FindTarget();
			CastSkill(value2);
		}
	}

	private void FindTarget()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle entityHandle = null;
		float num = m_checkTargetRadius * m_checkTargetRadius;
		foreach (EntityHandle item in allEntities)
		{
			AliveEntity entity = item.GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && LockUtility.IsTargetVaild(item) && ((uint)LockUtility.GetTargetCampType(data.campType, ETargetType.Enemy) & (uint)(1 << (int)entity.data.campType)) != 0)
			{
				float sqrMagnitude = (entity.data.transform.position - data.transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					entityHandle = item;
				}
			}
		}
		data.SetLockTarget(entityHandle ?? data.owner?.entity.data.lockTarget);
	}

	private void CastSkill(int skillSlot)
	{
		data.behaviourData.SetValue("skillSlot", skillSlot);
		data.behaviourData.SetValue("skillCastPos", data.GetPosition());
		ItemBehaviourUtil.CastSkill(this);
	}
}
