using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers.WorldScene.Plant;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class InjectToTargetElementBehavior : SkillBehaviorBase
{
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

	private ConfigInjectToTargetElementBehaviorData m_data;

	private int m_entityId;

	private bool m_findTarget;

	private int m_maxTargetCount;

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

	private MyFloat m_dmgTxtHeight;

	private ETargetType m_targetType = ETargetType.Enemy;

	private List<EntityHandle> m_localLockTargets = new List<EntityHandle>(16);

	private List<EntityHandle> m_localRandomLockTargets = new List<EntityHandle>(2);

	private List<EntityHandle> m_damagedTargets = new List<EntityHandle>(16);

	private ECollisionType m_collisionType;

	private ECollisionLayer m_collisionLayer = ECollisionLayer.Melee;

	private List<EntityHandle> m_excuteTargets = new List<EntityHandle>(16);

	private bool m_useNewData;

	private ConfigArray<UObjectId> m_injectToTargetElementData;

	private ConfigArray<UObjectId> m_injectToOwnElementData;

	private int m_toOwnMaxCount;

	private CollisionFilter m_collisionFilter;

	private bool m_enableCutGrass;

	private PlantManager.PlantCutGrassOption m_cutGrassOption;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "InjectToTargetElementBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		int num = 0;
		m_entity = entity;
		m_entityId = entity.entity.data.entityId;
		m_data = data.ReadAs<ConfigInjectToTargetElementBehaviorData>();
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
		if (m_data.customFloats.Count > num + 2)
		{
			m_dmgTxtHeight = m_data.customFloats[num + 2];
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
			m_maxTargetCount = m_data.customInts[2];
			m_targetType = (ETargetType)m_data.customInts[3];
			injectInterval = GetIntData(4, 1);
		}
		if (m_data.customInts.Count > 5)
		{
			m_collisionType = (ECollisionType)m_data.customInts[5];
		}
		else
		{
			m_collisionType = ECollisionType.Fixed;
		}
		if (m_data.customInts.Count > 7)
		{
			m_collisionLayer = (ECollisionLayer)m_data.customInts[7];
		}
		else
		{
			m_collisionLayer = ECollisionLayer.Physical | ECollisionLayer.Melee;
		}
		if (m_maxTargetCount <= 0)
		{
			m_maxTargetCount = 99999;
		}
		_ = m_data.elementList.Count;
		if (m_data.customInts.Count > 8)
		{
			_ = m_data.customInts[8];
			m_toOwnMaxCount = m_data.customInts[9];
		}
		if (m_data.elementBaseDatas.Count > 0 || m_data.toOwnElementBaseDatas.Count > 0)
		{
			m_useNewData = true;
			m_injectToTargetElementData = m_data.elementBaseDatas;
			m_injectToOwnElementData = m_data.toOwnElementBaseDatas;
		}
		m_enableCutGrass = m_data.enableCutGrass;
		m_cutGrassOption = new PlantManager.PlantCutGrassOption
		{
			maxNum = m_data.cutGrassMaxNum,
			maxRatio = m_data.cutGrassMaxRatio
		};
	}

	public override void Start()
	{
		base.Start();
		m_collisionFilter = new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType)
		};
		m_findTarget = false;
		if (m_moveType == EInjectMoveType.None)
		{
			GetLockTargets();
			InjectToTargets();
		}
		else
		{
			lastUpdateFrame = 0;
			m_damagedTargets.Clear();
		}
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		int num = ((ISkillBehavior)this).startFrame;
		int num2 = frame - num + 1;
		if (m_moveType == EInjectMoveType.None)
		{
			return;
		}
		if (injectInterval > 1)
		{
			if (frame != ((ISkillBehavior)this).endFrame && num2 - lastUpdateFrame < injectInterval)
			{
				return;
			}
			lastUpdateFrame = num2;
		}
		if (AzurWorld.playerMgr.myPlayerData.reviveStatus == EPlayerReviveStatus.None)
		{
			GetLockTargets(num2);
			InjectToTargets();
		}
	}

	public override void LateUpdate(int frame)
	{
		base.LateUpdate(frame);
	}

	public override void End()
	{
		base.End();
		m_damagedTargets.Clear();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_damagedTargets.Clear();
		m_entity = null;
		m_data = default;
		m_injectToTargetElementData = default;
		m_injectToOwnElementData = default;
		m_enableCutGrass = false;
		m_cutGrassOption = default;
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
			Vector3 vector = m_entity.entity.data.transform.rotation * m_position;
			if (m_collisionType == ECollisionType.Flexible)
			{
				vector = GetPosition();
			}
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType);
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
			Vector3 pos = m_entity.entity.data.transform.position + vector;
			_ = m_radius;
			CollisionUtility.CheckCircleCollision(m_entity.entity.data.entityId, targetCampType, pos, radius, m_collideHeight, ref m_localLockTargets, (int)m_collisionLayer);
		}
		else
		{
			if (m_lockType != EInjectLockType.Sector)
			{
				return;
			}
			Vector3 vector2 = m_entity.entity.data.transform.rotation * m_position;
			if (m_collisionType == ECollisionType.Flexible)
			{
				vector2 = GetPosition();
			}
			if (m_moveType == EInjectMoveType.X)
			{
				Vector3 sectorPosition = m_entity.entity.data.transform.position + vector2;
				MyVector3 myVector3 = m_entity.entity.data.transform.forward;
				MyFloat y = m_size.y;
				MyFloat myFloat6 = MyMath.Min(frame * injectSpeed, y);
				myVector3 = (isOpposite ? (MyQuaternion.AngleAxis(y / 2 - myFloat6 / 2, MyVector3.up) * myVector3) : (MyQuaternion.AngleAxis(-y / 2 + myFloat6 / 2, MyVector3.up) * myVector3));
				ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType);
				CollisionUtility.CheckSectorCollision(m_entity.entity.data.entityId, targetCampType2, sectorPosition, new MyVector2(myVector3.x, myVector3.z), myFloat6, m_size.x, m_collideHeight, ref m_localLockTargets, (int)m_collisionLayer);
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
				Vector3 sectorPosition2 = m_entity.entity.data.transform.position + vector2;
				MyVector3 myVector4 = m_entity.entity.data.transform.forward;
				ECampTypeFilter targetCampType3 = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType);
				CollisionUtility.CheckSectorCollision(m_entity.entity.data.entityId, targetCampType3, sectorPosition2, new MyVector2(myVector4.x, myVector4.z), m_size.y, m_size.x, m_collideHeight, ref m_localLockTargets, (int)m_collisionLayer);
			}
		}
	}

	private void GetSectorTargets()
	{
		Vector3 vector = m_entity.entity.data.transform.rotation * m_position;
		if (m_collisionType == ECollisionType.Flexible)
		{
			vector = GetPosition();
		}
		Vector3 sectorPosition = m_entity.entity.data.transform.position + vector;
		MyVector2 myVector = new MyVector2(m_entity.entity.data.transform.forward.x, m_entity.entity.data.transform.forward.z);
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType);
		CollisionUtility.CheckSectorCollision(m_entity.entity.data.entityId, targetCampType, sectorPosition, myVector, m_size.y, m_size.x, m_collideHeight, ref m_localLockTargets, (int)m_collisionLayer);
	}

	private void GetLockTargets()
	{
		Vector3 position = m_entity.entity.data.transform.position;
		Quaternion rotation = m_entity.entity.data.transform.rotation;
		MyVector3 position2 = m_position;
		if (m_collisionType == ECollisionType.Flexible)
		{
			position2 = GetPosition();
		}
		if (m_lockType == EInjectLockType.Box)
		{
			Vector3 center = position + rotation * position2;
			MyVector3 myVector = m_size / 2;
			List<CollisionInfo> list = CollisionManager.BoxOverlap(new BoxRaycast
			{
				center = center,
				halfExtents = myVector,
				rot = rotation
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				m_localLockTargets.Add(list.get_Item(i).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(position, center, myVector, rotation, m_cutGrassOption);
			}
		}
		else if (m_lockType == EInjectLockType.Sphere)
		{
			Vector3 center2 = position + rotation * position2;
			List<CollisionInfo> list2 = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = center2,
				radius = m_size.x
			}, m_collisionFilter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int j = 0; j < list2.Count; j++)
			{
				m_localLockTargets.Add(list2.get_Item(j).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(position, center2, m_size.x, m_cutGrassOption);
			}
		}
		else if (m_lockType == EInjectLockType.Sector)
		{
			Vector3 vector = position + rotation * position2;
			Vector3 normalized = (rotation * Vector3.forward).normalized;
			List<CollisionInfo> list3 = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = m_size.x,
				dir = normalized,
				topPos = vector + rotation * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				botPos = vector - rotation * new Vector3(0f, m_size.y / 2 - m_size.x, 0f),
				angle = m_size.z,
				rot = rotation
			}, m_collisionFilter, null, draw: false, onlyCheckCharacter: true);
			for (int k = 0; k < list3.Count; k++)
			{
				m_localLockTargets.Add(list3.get_Item(k).entity);
			}
			if (m_enableCutGrass)
			{
				SkillUtility.CutGrass(position, vector, m_size.x, normalized, m_size.z, m_cutGrassOption);
			}
		}
	}

	private void InjectToTargets()
	{
		if (m_localLockTargets.Count > 0)
		{
			m_localRandomLockTargets.Clear();
			for (int i = 0; i < m_localLockTargets.Count; i++)
			{
				EntityHandle item = m_localLockTargets.get_Item(i);
				if (!m_damagedTargets.Contains(item))
				{
					m_localRandomLockTargets.Add(item);
				}
			}
			m_excuteTargets.Clear();
			for (int j = 0; j < m_maxTargetCount; j++)
			{
				if (m_localRandomLockTargets.Count == 0)
				{
					break;
				}
				int index = RandomUtility.Range(0, m_localRandomLockTargets.Count);
				EntityHandle entityHandle = m_localRandomLockTargets.get_Item(index);
				(m_entity.entity.data as AliveData).skillSyncInfo.AddLockTarget(entityHandle.entity, ((ISkillBehavior)this).skillId);
				m_excuteTargets.Add(entityHandle);
				m_localRandomLockTargets.RemoveAt(index);
			}
			EntityHandle entityHandle2 = ((m_entity.GetEntity<AliveEntity>().data.GetOwner() != null) ? m_entity.GetEntity<AliveEntity>().data.GetOwner() : m_entity);
			for (int k = 0; k < m_injectToTargetElementData.Count; k++)
			{
				for (int l = 0; l < m_excuteTargets.Count; l++)
				{
					UObjectId uObjectId = m_injectToTargetElementData[k];
					if (uObjectId == null)
					{
						continue;
					}
					int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
					IElement element = ElementRuntimeTypeMap.ParseToElement(uObjectId);
					if (!entityHandle2.IsValid() || entityHandle2.entity.transform == null)
					{
						continue;
					}
					element.SetExecutor(entityHandle2, m_excuteTargets.get_Item(l), entityHandle2);
					element?.Parse(ConfigUObjectTable.GetConfigObject(uObjectId), new SkillSourceStruct(originalSkillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
					if (element.config != null && element.elementType == EElementType.DamageElement)
					{
						if (element.customFloatParams.Count > 0)
						{
							element.customFloatParams.set_Item(0, m_dmgTxtHeight);
						}
						else
						{
							element.customFloatParams.Add(m_dmgTxtHeight);
						}
					}
					m_excuteTargets.get_Item(l).entity.Execute(element);
					m_damagedTargets.Add(m_excuteTargets.get_Item(l));
				}
			}
			int num = MyMath.Min(m_toOwnMaxCount, m_excuteTargets.Count);
			if (m_useNewData)
			{
				for (int m = 0; m < num; m++)
				{
					for (int n = 0; n < m_injectToOwnElementData.Count; n++)
					{
						UObjectId uObjectId2 = m_injectToOwnElementData[n];
						if (uObjectId2 == null)
						{
							continue;
						}
						int originalSkillId2 = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
						IElement element2 = ElementRuntimeTypeMap.ParseToElement(uObjectId2);
						if (entityHandle2.IsValid() && entityHandle2.entity.transform != null)
						{
							if (element2 is LinkElement linkElement)
							{
								linkElement.SetCollisionTargets(m_localLockTargets);
							}
							element2.SetExecutor(entityHandle2, entityHandle2, entityHandle2);
							element2?.Parse(ConfigUObjectTable.GetConfigObject(uObjectId2), new SkillSourceStruct(originalSkillId2, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeSkillIndex, m_data.behaviorIndex)), CreateRelatedVerifyInfo(refreshBattleIndex: false));
							entityHandle2.entity.Execute(element2);
						}
					}
				}
			}
			else
			{
				for (int num2 = 0; num2 < num; num2++)
				{
				}
			}
			entityHandle2.entity.InjectClear();
		}
		m_localLockTargets.Clear();
	}

	private void GetBoxTargets(MyVector3 min, MyVector3 max, bool rotPos)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.entity.data.campType, m_targetType);
		Vector3 position = m_entity.entity.data.transform.position;
		Quaternion rotation = m_entity.entity.data.transform.rotation;
		MyVector3 myVector = (max + min) / 2;
		myVector.y = min.y;
		if (rotPos)
		{
			myVector = rotation * myVector;
		}
		CollisionUtility.CheckRectangleCollision(m_entity.entity.data.entityId, targetCampType, max - min, position + myVector.ToVector3(), rotation, ref m_localLockTargets, (int)m_collisionLayer, drawPreview: true, 4294967295L);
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
		if (m_entity.entity.data.lockTarget != null && m_entity.entity.data.lockTarget.entity.transform != null && m_entity.entity.data.lockTarget.entity.transform.IsTransformValid())
		{
			m_targetPosition = m_entity.entity.data.lockTarget.entity.data.transform.position - m_entity.entity.data.transform.position;
			m_findTarget = true;
			return m_targetPosition;
		}
		return m_position;
	}
}
