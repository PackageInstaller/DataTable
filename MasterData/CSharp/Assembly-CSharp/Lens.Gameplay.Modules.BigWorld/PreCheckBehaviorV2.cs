using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lengs.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class PreCheckBehaviorV2 : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigPreCheckBehaviorV2Data m_data;

	private AliveData m_aliveData;

	private int m_entityId;

	private PreCheckBehaviorV2Data.ELockType m_lockType;

	private ConfigArray<ConfigKeyFrameData_PreCheckBehaviorV2Data> m_keyFrameData;

	private Vector3 m_size;

	private int m_maxTargetCount;

	private List<EntityHandle> m_localLockTargets = new List<EntityHandle>(16);

	private List<CollisionInfo> m_collisionResults;

	private EElementInjectType m_injectType;

	private PreCheckBehaviorV2Data.EInjectDirectlyTargetType m_injectDirectlyTargetType;

	private string m_bindTransformName;

	private Vector3 offset;

	private Vector3 m_vec3;

	private float m_ringAngle;

	private Transform bindTransform;

	private bool m_unFollow;

	private Vector3 m_startPosition;

	private Quaternion m_startRotation;

	private MyDictionary<int, HeroEntity> m_targetEntity = new MyDictionary<int, HeroEntity>();

	private List<int> m_toRemoveEntity = new List<int>();

	private CollisionFilter m_collisionFilter;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "PreCheckBehaviorV2";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_aliveData = entity.entity.data as AliveData;
		m_entityId = entity.entity.data.entityId;
		m_data = data.ReadAs<ConfigPreCheckBehaviorV2Data>();
		m_injectType = m_data.injectType;
		m_bindTransformName = m_data.bindTransformName;
		offset = m_data.offset;
		m_size = m_data.size;
		m_vec3 = m_data.euler;
		m_keyFrameData = m_data.keyFrameDatas;
		m_lockType = m_data.lockType;
		m_ringAngle = m_data.ringAngle;
		m_unFollow = m_data.unFollow;
	}

	public override void Start()
	{
		base.Start();
		m_targetEntity.Clear();
		m_toRemoveEntity.Clear();
		if (m_injectType == EElementInjectType.InjectDirectly)
		{
			DirectInject();
		}
		m_collisionFilter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = ECampTypeFilter.Player
		};
		m_startPosition = m_entity.entity.transform.position;
		m_startRotation = m_entity.entity.transform.rotation;
	}

	public void AddToTargetList(HeroEntity entity)
	{
		if (entity != null && !m_targetEntity.ContainsKey(entity.data.entityId))
		{
			m_targetEntity.Add(entity.data.entityId, entity);
			if (entity.data.isMainControl)
			{
				entity.data.SetInWitchTimeArea(_isInWitchArea: true);
				entity.data.SetWitchTimeAreaFrom(m_entity.entity.data.entityId);
			}
		}
	}

	public void RemoveFromTargetList(int id)
	{
		if (m_targetEntity.TryGetValueNoRef(id, out var value))
		{
			m_targetEntity.Remove(id);
			if (value.data.isMainControl)
			{
				value.data.SetInWitchTimeArea(_isInWitchArea: false);
				value.data.RemoveWitchTimeAreaFrom(m_entity.GetEntity<AliveEntity>().data.entityId);
			}
		}
	}

	public void CheckLockTarget()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.lockTarget != null)
		{
			if (entity.data.lockTarget.entity.data.entityType != EEntityType.Hero)
			{
				ClearAllTarget();
			}
			else if (!m_targetEntity.ContainsKey(entity.data.lockTarget.entity.data.entityId))
			{
				ClearAllTarget();
				AddToTargetList(entity.data.lockTarget.entity as HeroEntity);
			}
		}
		else
		{
			ClearAllTarget();
		}
	}

	public void ClearAllTarget()
	{
		m_toRemoveEntity.Clear();
		List<int> keys = m_targetEntity.keys;
		for (int i = 0; i < keys.Count; i++)
		{
			m_toRemoveEntity.Add(keys.get_Item(i));
		}
		for (int j = 0; j < m_toRemoveEntity.Count; j++)
		{
			RemoveFromTargetList(m_toRemoveEntity.get_Item(j));
		}
		m_targetEntity.Clear();
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_injectType == EElementInjectType.InjectDirectly)
		{
			return;
		}
		m_collisionResults = null;
		Vector3 vector = Vector3.zero;
		Quaternion quaternion = Quaternion.identity;
		if (m_injectType == EElementInjectType.InjectOnce)
		{
			quaternion = m_entity.GetEntity<AliveEntity>().data.transform.rotation;
			vector = m_entity.GetEntity<AliveEntity>().data.transform.position;
		}
		else if (m_injectType == EElementInjectType.ContinuousInject)
		{
			offset = GetCurrentPosition(frame);
			m_size = GetCurrentSize(frame);
			m_vec3 = GetCurrentVec3(frame);
			m_ringAngle = GetCurrentAngle(frame);
			quaternion = (m_unFollow ? m_startRotation : m_entity.GetEntity<AliveEntity>().data.transform.rotation);
			vector = (m_unFollow ? m_startPosition : m_entity.GetEntity<AliveEntity>().data.transform.position);
		}
		else if (m_injectType == EElementInjectType.InjectByTransform)
		{
			if (bindTransform == null)
			{
				bindTransform = m_entity.GetEntity<AliveEntity>().model.GetTransform(m_bindTransformName);
			}
			vector = bindTransform.position;
			quaternion = bindTransform.rotation;
		}
		if (m_lockType == PreCheckBehaviorV2Data.ELockType.Box)
		{
			m_collisionResults = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = vector + quaternion * offset,
				halfExtents = m_size / 2f,
				rot = quaternion * Quaternion.Euler(m_vec3)
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int i = 0; i < m_collisionResults.Count; i++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(i).entity);
			}
		}
		else if (m_lockType == PreCheckBehaviorV2Data.ELockType.Sphere)
		{
			m_collisionResults = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = vector + quaternion * offset,
				radius = m_size.x
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int j = 0; j < m_collisionResults.Count; j++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(j).entity);
			}
		}
		else if (m_lockType == PreCheckBehaviorV2Data.ELockType.Capsule)
		{
			Vector3 vector2 = vector + quaternion * offset;
			m_collisionResults = CollisionManager.CapsuleOverlap(new CapsuleRaycast
			{
				point1 = vector2 + quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				point2 = vector2 - quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				radius = m_size.x,
				center = vector2
			}, m_collisionFilter, null, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int k = 0; k < m_collisionResults.Count; k++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(k).entity);
			}
		}
		else if (m_lockType == PreCheckBehaviorV2Data.ELockType.Sector)
		{
			Vector3 vector3 = vector + quaternion * offset;
			m_collisionResults = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = m_size.x,
				dir = (Quaternion.Euler(m_vec3) * quaternion * Vector3.forward).normalized,
				topPos = vector3 + quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				botPos = vector3 - quaternion * new Vector3(0f, m_size.y / 2f - m_size.x, 0f),
				angle = m_size.z,
				rot = Quaternion.Euler(m_vec3) * quaternion
			}, m_collisionFilter, null, draw: false, onlyCheckCharacter: true);
			for (int l = 0; l < m_collisionResults.Count; l++)
			{
				m_localLockTargets.Add(m_collisionResults.get_Item(l).entity);
			}
		}
		else if (m_lockType == PreCheckBehaviorV2Data.ELockType.Ring)
		{
			m_collisionResults = CollisionUtility.CheckRingCollision(m_collisionFilter, new RingRaycast
			{
				topPos = vector + quaternion * offset - quaternion * new Vector3(0f, m_size.y / 2f, 0f),
				botPos = vector + quaternion * offset + quaternion * new Vector3(0f, m_size.y / 2f, 0f),
				radius = m_size.x,
				innerRadius = m_size.z,
				rot = quaternion
			}, m_ringAngle, null);
			for (int m = 0; m < m_collisionResults.Count; m++)
			{
				EntityHandle entity = m_collisionResults.get_Item(m).entity;
				if (entity != null && entity.IsValid())
				{
					m_localLockTargets.Add(m_collisionResults.get_Item(m).entity);
				}
			}
		}
		InjectToTargets();
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	private void DirectInject()
	{
	}

	private void InjectToTargets()
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.underFrozen)
		{
			m_localLockTargets.Clear();
		}
		if (m_localLockTargets.Count > 0)
		{
			m_toRemoveEntity.Clear();
			List<int> keys = m_targetEntity.keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int num = keys.get_Item(i);
				bool flag = false;
				for (int num2 = m_localLockTargets.Count - 1; num2 >= 0; num2--)
				{
					if (m_localLockTargets.get_Item(num2).entity.data.entityId == num)
					{
						flag = true;
						m_localLockTargets.RemoveAt(num2);
						break;
					}
				}
				if (!flag)
				{
					m_toRemoveEntity.Add(num);
				}
			}
			for (int j = 0; j < m_toRemoveEntity.Count; j++)
			{
				RemoveFromTargetList(m_toRemoveEntity.get_Item(j));
			}
			for (int k = 0; k < m_localLockTargets.Count; k++)
			{
				m_localLockTargets.get_Item(k);
				AddToTargetList(m_localLockTargets.get_Item(k).entity as HeroEntity);
			}
		}
		else
		{
			ClearAllTarget();
		}
		m_localLockTargets.Clear();
	}

	public MyVector3 GetCurrentPosition(int frame)
	{
		frame -= m_data.startFrame;
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].position;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].position;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 position = m_keyFrameData[num].position;
		MyVector3 position2 = m_keyFrameData[num + 1].position;
		return MyVector3.Lerp(position, position2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentVec3(int frame)
	{
		frame -= m_data.startFrame;
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].vecParam;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].vecParam;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 vecParam = m_keyFrameData[num].vecParam;
		MyVector3 vecParam2 = m_keyFrameData[num + 1].vecParam;
		return MyVector3.Lerp(vecParam, vecParam2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyVector3 GetCurrentSize(int frame)
	{
		frame -= m_data.startFrame;
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].size;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].size;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		MyVector3 size = m_keyFrameData[num].size;
		MyVector3 size2 = m_keyFrameData[num + 1].size;
		return MyVector3.Lerp(size, size2, (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public MyFloat GetCurrentAngle(int frame)
	{
		frame -= m_data.startFrame;
		if (m_keyFrameData.Count == 1)
		{
			return m_keyFrameData[0].angle;
		}
		int num = 0;
		for (int i = 0; i < m_keyFrameData.Count - 1; i++)
		{
			num = i;
			if (frame >= m_keyFrameData[i].frame && frame < m_keyFrameData[i + 1].frame)
			{
				break;
			}
		}
		if (frame >= m_keyFrameData[m_keyFrameData.Count - 1].frame)
		{
			return m_keyFrameData[m_keyFrameData.Count - 1].angle;
		}
		int frame2 = m_keyFrameData[num].frame;
		int frame3 = m_keyFrameData[num + 1].frame;
		float angle = m_keyFrameData[num].angle;
		return MyMath.Lerp(value2: m_keyFrameData[num + 1].angle, value1: angle, amount: (frame - frame2).ToFloat() / (frame3 - frame2).ToFloat());
	}

	public override void End()
	{
		base.End();
		ClearAllTarget();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_aliveData = null;
		m_targetEntity?.Clear();
		m_localLockTargets?.Clear();
	}
}
