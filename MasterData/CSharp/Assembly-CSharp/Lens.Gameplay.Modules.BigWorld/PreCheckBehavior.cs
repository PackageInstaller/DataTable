using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class PreCheckBehavior : SkillBehaviorBase
{
	private enum WitchTimeType
	{
		AttackHit,
		Custom,
		Fixed
	}

	private enum EInjectLockType
	{
		None,
		Box,
		Sphere,
		Sector
	}

	private enum EInjectMoveType
	{
		None,
		X,
		Z
	}

	private enum ECollisionType
	{
		Fixed,
		Flexible
	}

	private EntityHandle m_entity;

	private ConfigPreCheckBehaviorData m_data;

	private int m_entityId;

	private bool m_findTarget;

	private WitchTimeType m_witchTimeType;

	private EInjectLockType m_lockType;

	private EInjectMoveType m_moveType;

	private bool isOpposite;

	private MyFloat injectSpeed = 0;

	private int injectInterval;

	private int lastUpdateFrame;

	private MyVector3 m_position;

	private MyVector3 m_targetPosition;

	private MyVector3 m_size;

	private MyFloat m_radius;

	private MyFloat m_collideHeight;

	private ETargetType m_targetType = ETargetType.Enemy;

	private List<EntityHandle> m_localLockTargets = new List<EntityHandle>(1);

	private ECollisionType m_collisionType;

	private ECollisionLayer m_collisionLayer = ECollisionLayer.All;

	private List<int> m_toRemoveEntity = new List<int>();

	private MyDictionary<int, HeroEntity> m_targetEntity = new MyDictionary<int, HeroEntity>();

	private CollisionFilter m_collisionFilter;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "PreCheckBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		int num = 0;
		m_entity = entity;
		m_entityId = entity.entity.data.entityId;
		m_data = data.ReadAs<ConfigPreCheckBehaviorData>();
		m_lockType = (EInjectLockType)m_data.customFloats[0].ToFloat();
		m_position = new MyVector3(m_data.customFloats[1], m_data.customFloats[2], m_data.customFloats[3]);
		if (m_lockType == EInjectLockType.Box || m_lockType == EInjectLockType.Sector)
		{
			m_size = new MyVector3(m_data.customFloats[4], m_data.customFloats[5], m_data.customFloats[6]);
			m_collideHeight = m_size.x;
			num = 7;
		}
		else if (m_lockType == EInjectLockType.Sphere)
		{
			m_radius = m_data.customFloats[4];
			m_collideHeight = m_radius;
			num = 5;
		}
		if (m_data.customFloats.Count > num)
		{
			injectSpeed = m_data.customFloats[num];
		}
		if (m_data.customFloats.Count > num + 1)
		{
			m_collideHeight = m_data.customFloats[num + 1];
		}
		if (m_collideHeight == 0)
		{
			if (m_lockType == EInjectLockType.Box || m_lockType == EInjectLockType.Sector)
			{
				m_collideHeight = m_size.x;
			}
			else if (m_lockType == EInjectLockType.Sphere)
			{
				m_collideHeight = m_radius;
			}
		}
		if (m_data.customInts.Count >= 2)
		{
			m_moveType = (EInjectMoveType)m_data.customInts[0];
			isOpposite = m_data.customInts[1] == 1;
			injectInterval = GetIntData(2, 1);
			m_collisionType = (ECollisionType)m_data.customInts[3];
			m_witchTimeType = (WitchTimeType)m_data.customInts[4];
		}
		m_collisionFilter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = ECampTypeFilter.Player
		};
	}

	public override void Start()
	{
		base.Start();
		m_targetEntity.Clear();
		m_toRemoveEntity.Clear();
		if (m_witchTimeType != WitchTimeType.Fixed)
		{
			m_findTarget = false;
			if (m_moveType == EInjectMoveType.None)
			{
				GetLockTargets();
				InjectToTargets();
			}
			else
			{
				lastUpdateFrame = 0;
			}
		}
	}

	public void AddToTargetList(HeroEntity entity)
	{
		if (entity != null && !m_targetEntity.ContainsKey(entity.data.entityId))
		{
			m_targetEntity.Add(entity.data.entityId, entity);
			if (entity.data.isMainControl)
			{
				entity.data.SetInWitchTimeArea(_isInWitchArea: true);
				entity.data.SetWitchTimeAreaFrom(m_entity.GetEntity<AliveEntity>().data.entityId);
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

	public override void Update(int frame)
	{
		base.Update(frame);
		if (m_witchTimeType != WitchTimeType.Fixed)
		{
			int num = ((ISkillBehavior)this).startFrame;
			int num2 = frame - num + 1;
			if (m_moveType != EInjectMoveType.None)
			{
				if (injectInterval > 1)
				{
					if (frame != ((ISkillBehavior)this).endFrame && num2 - lastUpdateFrame < injectInterval)
					{
						return;
					}
					lastUpdateFrame = num2;
				}
				GetLockTargets(num2);
				InjectToTargets();
			}
			else
			{
				GetLockTargets();
				InjectToTargets();
			}
		}
		else
		{
			CheckLockTarget();
		}
	}

	public void UpdateTime(float deltaTime)
	{
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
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
	}

	private void GetLockTargets(int frame)
	{
		if (m_moveType == EInjectMoveType.None)
		{
			if (Macro.log)
			{
				LogManager.LogError("错误 -- 元素向量注入数据不正确");
			}
			GetLockTargets();
		}
		else if (m_lockType == EInjectLockType.Box)
		{
			MyVector3 position = m_position;
			if (m_collisionType == ECollisionType.Flexible)
			{
				position = GetPosition();
			}
			MyVector3 myVector = position - m_size / 2;
			MyVector3 myVector2 = position + m_size / 2;
			MyFloat myFloat = myVector.x;
			MyFloat myFloat2 = myVector2.x;
			MyFloat myFloat3 = myVector.z;
			MyFloat myFloat4 = myVector2.z;
			if (m_moveType == EInjectMoveType.X)
			{
				if (!isOpposite)
				{
					myFloat2 = myVector.x + frame * injectSpeed;
					myFloat2 = MyMath.Min(myVector2.x, myFloat2);
				}
				else
				{
					myFloat = myVector2.x - frame * injectSpeed;
					myFloat = MyMath.Max(myVector.x, myFloat);
				}
				if (myFloat >= myFloat2)
				{
					return;
				}
			}
			else if (m_moveType == EInjectMoveType.Z)
			{
				if (!isOpposite)
				{
					myFloat4 = myVector.z + frame * injectSpeed;
					myFloat4 = MyMath.Min(myVector2.z, myFloat4);
				}
				else
				{
					myFloat3 = myVector2.z - frame * injectSpeed;
					myFloat3 = MyMath.Max(myVector.z, myFloat3);
				}
				if (myFloat3 >= myFloat4)
				{
					return;
				}
			}
			MyVector3 min = new MyVector3(myFloat, myVector.y, myFloat3);
			MyVector3 max = new MyVector3(myFloat2, myVector2.y, myFloat4);
			GetBoxTargets(min, max, !m_findTarget);
		}
		else if (m_lockType == EInjectLockType.Sphere)
		{
			Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.rotation * m_position;
			if (m_collisionType == ECollisionType.Flexible)
			{
				vector = GetPosition();
			}
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
			MyFloat myFloat5 = frame * injectSpeed;
			if (isOpposite)
			{
				MyMath.Max(MyFloat.Zero, m_radius - myFloat5);
			}
			else
			{
				_ = MyFloat.Zero;
			}
			MyFloat radius = ((!isOpposite) ? MyMath.Min(m_radius, myFloat5) : m_radius);
			Vector3 pos = m_entity.GetEntity<AliveEntity>().data.transform.position + vector;
			_ = m_radius;
			CollisionUtility.CheckCircleCollision(m_entity.GetEntity<AliveEntity>().data.entityId, targetCampType, pos, radius, m_collideHeight, ref m_localLockTargets, (int)m_collisionLayer);
		}
		else
		{
			if (m_lockType != EInjectLockType.Sector)
			{
				return;
			}
			Vector3 vector2 = m_entity.GetEntity<AliveEntity>().data.transform.rotation * m_position;
			if (m_collisionType == ECollisionType.Flexible)
			{
				vector2 = GetPosition();
			}
			if (m_moveType == EInjectMoveType.X)
			{
				_ = m_entity.GetEntity<AliveEntity>().data.transform.position + vector2;
				MyVector3 myVector3 = m_entity.GetEntity<AliveEntity>().data.transform.forward;
				MyFloat y = m_size.y;
				MyFloat myFloat6 = MyMath.Min(frame * injectSpeed, y);
				if (!isOpposite)
				{
					myVector3 = MyQuaternion.AngleAxis(-y / 2 + myFloat6 / 2, MyVector3.up) * myVector3;
				}
				else
				{
					myVector3 = MyQuaternion.AngleAxis(y / 2 - myFloat6 / 2, MyVector3.up) * myVector3;
				}
				LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
			}
			else if (m_moveType == EInjectMoveType.Z)
			{
				MyFloat myFloat7 = frame * injectSpeed;
				if (isOpposite)
				{
					MyMath.Max(MyFloat.Zero, m_size.x - myFloat7);
				}
				else
				{
					_ = MyFloat.Zero;
				}
				if (isOpposite)
				{
					_ = m_size;
				}
				else
				{
					MyMath.Min(m_size.x, myFloat7);
				}
				_ = m_entity.GetEntity<AliveEntity>().data.transform.position + vector2;
				_ = (MyVector3)m_entity.GetEntity<AliveEntity>().data.transform.forward;
				LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
			}
		}
	}

	private void GetSectorTargets()
	{
		Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.rotation * m_position;
		if (m_collisionType == ECollisionType.Flexible)
		{
			vector = GetPosition();
		}
		_ = m_entity.GetEntity<AliveEntity>().data.transform.position + vector;
		new MyVector2(m_entity.GetEntity<AliveEntity>().data.transform.forward.x, m_entity.GetEntity<AliveEntity>().data.transform.forward.z);
		LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
	}

	private void GetLockTargets()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Quaternion rotation = m_entity.GetEntity<AliveEntity>().data.transform.rotation;
		MyVector3 position2 = m_position;
		if (m_collisionType == ECollisionType.Flexible)
		{
			position2 = GetPosition();
		}
		if (m_lockType == EInjectLockType.Box)
		{
			List<CollisionInfo> list = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = position + rotation * position2,
				halfExtents = m_size / 2,
				rot = rotation
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				m_localLockTargets.Add(list.get_Item(i).entity);
			}
		}
		else if (m_lockType == EInjectLockType.Sphere)
		{
			List<CollisionInfo> list2 = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = position + rotation * position2,
				radius = m_size.x
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int j = 0; j < list2.Count; j++)
			{
				m_localLockTargets.Add(list2.get_Item(j).entity);
			}
		}
		else if (m_lockType == EInjectLockType.Sector)
		{
			Vector3 vector = position + rotation * position2;
			List<CollisionInfo> list3 = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = m_size.x,
				dir = (rotation * Vector3.forward).normalized,
				topPos = vector + rotation * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				botPos = vector - rotation * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				angle = m_size.z,
				rot = rotation
			}, m_collisionFilter, null, draw: false, onlyCheckCharacter: true);
			for (int k = 0; k < list3.Count; k++)
			{
				m_localLockTargets.Add(list3.get_Item(k).entity);
			}
		}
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

	private void GetBoxTargets(MyVector3 min, MyVector3 max, bool rotPos)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, m_targetType);
		Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
		Quaternion rotation = m_entity.GetEntity<AliveEntity>().data.transform.rotation;
		MyVector3 myVector = (max + min) / 2;
		myVector.y = min.y;
		if (rotPos)
		{
			myVector = rotation * myVector;
		}
		CollisionUtility.CheckRectangleCollision(m_entity.GetEntity<AliveEntity>().data.entityId, targetCampType, max - min, position + myVector.ToVector3(), rotation, ref m_localLockTargets, (int)m_collisionLayer, drawPreview: true, 4294967295L);
	}

	private int GetIntData(int index, int defaultValue = 0)
	{
		if (index < m_data.customInts.Count)
		{
			return m_data.customInts[index];
		}
		return defaultValue;
	}

	public MyVector3 GetPosition()
	{
		if (m_collisionType == ECollisionType.Fixed)
		{
			return m_position;
		}
		if (m_findTarget)
		{
			return m_targetPosition;
		}
		if (m_entity.GetEntity<AliveEntity>().data.lockTarget != null)
		{
			m_targetPosition = m_entity.GetEntity<AliveEntity>().data.lockTarget.entity.data.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position;
			m_findTarget = true;
			return m_targetPosition;
		}
		return m_position;
	}
}
