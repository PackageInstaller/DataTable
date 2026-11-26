using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletHitParameter : IClass
{
	protected CollisionFilter m_filter;

	private Vector3 lastPosition;

	private Vector3 curPosition;

	private BoxRaycast lastBoxRaycast;

	private SphereRaycast lastSphereRaycast;

	public Vector3 colliderDir { get; private set; }

	public EBulletCollisionState bulletCollisionState { get; private set; }

	public List<ConfigKeyFrameBulletCollisionInfo> bulletCollisionInfos { get; private set; }

	public bool freezeColliderRotX { get; private set; }

	public bool freezeColliderRotY { get; private set; }

	public bool freezeColliderRotZ { get; private set; }

	public bool collision { get; private set; }

	public EBulletCollisionType collisionType { get; private set; }

	public Vector3 collisionSize { get; private set; }

	public float radius { get; private set; }

	public Vector3 colliderOffset { get; private set; }

	public float height { get; private set; }

	public float innerRadius { get; private set; }

	public float angle { get; private set; }

	public Quaternion freezeRotation { get; private set; }

	public IBulletLogicAgent m_bulletLogicAgent { get; private set; }

	public float curDynamicCollisionTime { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(IBulletLogicAgent _bulletLogic, ECampTypeFilter skillCampTypeFilter)
	{
		m_bulletLogicAgent = _bulletLogic;
		curDynamicCollisionTime = 0f;
		m_filter = GetCampTypeFilter(skillCampTypeFilter);
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.NestCoop)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data.ownSkillId);
			m_filter.typeFilter = (long)(EEntityTypeFilter.Alive & ~data.GetNestCoopIgnoreEntityFilter());
		}
	}

	private CollisionFilter GetCampTypeFilter(ECampTypeFilter skillCampTypeFilter)
	{
		BulletData bulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		return bulletData.bulletFilterType switch
		{
			EBulletFilterType.SkillTargetType => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = skillCampTypeFilter
			}, 
			EBulletFilterType.Enemy => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Enemy)
			}, 
			EBulletFilterType.Ally => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Ally)
			}, 
			EBulletFilterType.AllyNoSelf => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Ally),
				filterEntity = bulletData.owner
			}, 
			EBulletFilterType.Self => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Ally)
			}, 
			EBulletFilterType.Any => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Any)
			}, 
			EBulletFilterType.AnyNoSelf => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = LockUtility.GetTargetCampType(bulletData.campType, ETargetType.Any),
				filterEntity = bulletData.owner
			}, 
			_ => new CollisionFilter
			{
				typeFilter = 2305843043256233294L,
				campMask = skillCampTypeFilter
			}, 
		};
	}

	public void SetCollision(bool _collision)
	{
		collision = _collision;
		if (collision)
		{
			UpdateLastPosition();
		}
	}

	public void SetCollisionType(EBulletCollisionType _collisionType)
	{
		collisionType = _collisionType;
		InitRayParameter();
	}

	public void SetBulletCollisionState(EBulletCollisionState _bulletCollisionState)
	{
		bulletCollisionState = _bulletCollisionState;
		curDynamicCollisionTime = 0f;
	}

	public void SetBulletCollisionInfos(ConfigArray<ConfigKeyFrameBulletCollisionInfo> _bulletCollisionInfos)
	{
		if (bulletCollisionInfos == null)
		{
			List<ConfigKeyFrameBulletCollisionInfo> list = (bulletCollisionInfos = new List<ConfigKeyFrameBulletCollisionInfo>());
		}
		bulletCollisionInfos.Clear();
		if (_bulletCollisionInfos != null)
		{
			for (int i = 0; i < _bulletCollisionInfos.Count; i++)
			{
				bulletCollisionInfos.Add(_bulletCollisionInfos[i]);
			}
		}
		InitRayParameter();
	}

	private void InitRayParameter()
	{
		BulletData bulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		curPosition = (lastPosition = bulletData.curPos);
		if (collisionType == EBulletCollisionType.Box)
		{
			lastBoxRaycast = new BoxRaycast
			{
				center = bulletData.curPos + GetColliderRotation() * colliderOffset,
				rot = GetColliderRotation(),
				halfExtents = collisionSize / 2f
			};
		}
		else if (collisionType == EBulletCollisionType.Sphere)
		{
			lastSphereRaycast = new SphereRaycast
			{
				center = bulletData.curPos + bulletData.curRotation * colliderOffset,
				radius = radius
			};
		}
	}

	public void SetCollisionSize(Vector3 _collisionSize)
	{
		collisionSize = _collisionSize;
		BulletData data = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data;
		if (data.IsBulletKiBoNestCoopScale())
		{
			collisionSize = data.GetBulletKiBoNestCoopScale() * _collisionSize;
		}
	}

	public void SetHeight(float _height)
	{
		height = _height;
		BulletData data = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data;
		if (data.IsBulletKiBoNestCoopScale())
		{
			height = data.GetBulletKiBoNestCoopScale() * _height;
		}
	}

	public void SetInnerRadius(float _innerRadius)
	{
		innerRadius = _innerRadius;
		BulletData data = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data;
		if (data.IsBulletKiBoNestCoopScale())
		{
			innerRadius = data.GetBulletKiBoNestCoopScale() * _innerRadius;
		}
	}

	public void SetAngle(float _angle)
	{
		angle = _angle;
	}

	public void SetRadius(float _radius)
	{
		radius = _radius;
		BulletData data = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data;
		if (data.IsBulletKiBoNestCoopScale())
		{
			radius = data.GetBulletKiBoNestCoopScale() * _radius;
		}
	}

	public void SetColliderOffset(Vector3 _colliderOffset)
	{
		colliderOffset = _colliderOffset;
		BulletData data = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>().data;
		if (data.IsBulletKiBoNestCoopScale())
		{
			colliderOffset = data.GetBulletKiBoNestCoopScale() * _colliderOffset;
		}
	}

	public void SetColliderDir(Vector3 _colliderDir)
	{
		colliderDir = _colliderDir;
	}

	public void SetFreezeColliderRotX(bool _freezeColliderRotX)
	{
		freezeColliderRotX = _freezeColliderRotX;
	}

	public void SetFreezeColliderRotY(bool _freezeColliderRotY)
	{
		freezeColliderRotY = _freezeColliderRotY;
	}

	public void SetFreezeColliderRotZ(bool _freezeColliderRotZ)
	{
		freezeColliderRotZ = _freezeColliderRotZ;
	}

	private Quaternion GetColliderRotation()
	{
		BulletData bulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			MJLog.LogError("bullet hit parameter : bulletData is null", ELogModule.Entity);
			return Quaternion.identity;
		}
		Quaternion result = bulletData.curRotation * Quaternion.Euler(colliderDir);
		if (freezeColliderRotX || freezeColliderRotY || freezeColliderRotZ)
		{
			Vector3 eulerAngles = result.eulerAngles;
			_ = (freezeRotation * Vector3.forward).normalized * 3f;
			result = Quaternion.Euler(new Vector3(freezeColliderRotX ? freezeRotation.eulerAngles.x : eulerAngles.x, freezeColliderRotY ? freezeRotation.eulerAngles.y : eulerAngles.y, freezeColliderRotZ ? freezeRotation.eulerAngles.z : eulerAngles.z));
		}
		return result;
	}

	public void UpdateCollision(float deltaTime)
	{
		if (bulletCollisionState != EBulletCollisionState.DynamicCollision || bulletCollisionInfos == null || bulletCollisionInfos.Count == 0)
		{
			return;
		}
		float num = curDynamicCollisionTime * 1000f;
		int num2 = 0;
		int count = bulletCollisionInfos.Count;
		if (count == 1 || num >= (float)bulletCollisionInfos.get_Item(count - 1).time)
		{
			num2 = count - 1;
			ConfigKeyFrameBulletCollisionInfo configKeyFrameBulletCollisionInfo = bulletCollisionInfos.get_Item(num2);
			SetAngle(configKeyFrameBulletCollisionInfo.angle);
			SetHeight(configKeyFrameBulletCollisionInfo.height);
			SetRadius(configKeyFrameBulletCollisionInfo.radius);
			SetColliderDir(configKeyFrameBulletCollisionInfo.dir);
			SetCollisionSize(configKeyFrameBulletCollisionInfo.collisionSize);
			SetInnerRadius(configKeyFrameBulletCollisionInfo.innerRadius);
			SetColliderOffset(configKeyFrameBulletCollisionInfo.offset);
		}
		else
		{
			for (int i = 0; i < count - 1; i++)
			{
				num2 = i;
				ConfigKeyFrameBulletCollisionInfo configKeyFrameBulletCollisionInfo2 = bulletCollisionInfos.get_Item(i);
				ConfigKeyFrameBulletCollisionInfo configKeyFrameBulletCollisionInfo3 = bulletCollisionInfos.get_Item(i + 1);
				if (num >= (float)configKeyFrameBulletCollisionInfo2.time && num < (float)configKeyFrameBulletCollisionInfo3.time)
				{
					break;
				}
			}
			ConfigKeyFrameBulletCollisionInfo configKeyFrameBulletCollisionInfo4 = bulletCollisionInfos.get_Item(num2);
			ConfigKeyFrameBulletCollisionInfo configKeyFrameBulletCollisionInfo5 = bulletCollisionInfos.get_Item(num2 + 1);
			int time = configKeyFrameBulletCollisionInfo4.time;
			int time2 = configKeyFrameBulletCollisionInfo5.time;
			float t = 1f;
			if (!Mathf.Approximately(time2, time))
			{
				t = (num - (float)time) / (float)(time2 - time);
			}
			float num3 = Mathf.Lerp(configKeyFrameBulletCollisionInfo4.angle, configKeyFrameBulletCollisionInfo5.angle, t);
			float num4 = Mathf.Lerp(configKeyFrameBulletCollisionInfo4.height, configKeyFrameBulletCollisionInfo5.height, t);
			float num5 = Mathf.Lerp(configKeyFrameBulletCollisionInfo4.radius, configKeyFrameBulletCollisionInfo5.radius, t);
			Vector3 eulerAngles = Quaternion.Lerp(Quaternion.Euler(configKeyFrameBulletCollisionInfo4.dir), Quaternion.Euler(configKeyFrameBulletCollisionInfo5.dir), t).eulerAngles;
			Vector3 vector = Vector3.Lerp(configKeyFrameBulletCollisionInfo4.collisionSize, configKeyFrameBulletCollisionInfo5.collisionSize, t);
			float num6 = Mathf.Lerp(configKeyFrameBulletCollisionInfo4.innerRadius, configKeyFrameBulletCollisionInfo5.innerRadius, t);
			Vector3 vector2 = Vector3.Lerp(configKeyFrameBulletCollisionInfo4.offset, configKeyFrameBulletCollisionInfo5.offset, t);
			SetAngle(num3);
			SetHeight(num4);
			SetRadius(num5);
			SetColliderDir(eulerAngles);
			SetCollisionSize(vector);
			SetInnerRadius(num6);
			SetColliderOffset(vector2);
		}
		curDynamicCollisionTime += deltaTime;
	}

	public void InitFreezeRotation()
	{
		BulletData bulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			MJLog.LogError("bullet hit parameter : bulletData is null", ELogModule.Entity);
		}
		else
		{
			freezeRotation = bulletData.curRotation * quaternion.Euler(colliderDir);
		}
	}

	public virtual List<CollisionInfo> BeginOnceHitCheck(float deltaTime, List<Collider> colliders)
	{
		if (!collision)
		{
			return null;
		}
		BulletData bulletData = (m_bulletLogicAgent.GetEntity()?.GetEntity<BulletEntity>())?.data;
		if (bulletData == null)
		{
			return null;
		}
		curPosition = bulletData.curPos;
		List<CollisionInfo> result = null;
		Vector3 curPos = bulletData.curPos;
		if (collisionType == EBulletCollisionType.Box)
		{
			BoxRaycast boxRaycast = new BoxRaycast
			{
				center = curPos + GetColliderRotation() * colliderOffset,
				rot = GetColliderRotation(),
				halfExtents = collisionSize / 2f
			};
			BoxRaycast raycast = boxRaycast;
			if (lastPosition != curPosition && !bulletData.closeColliderCompensation)
			{
				if (bulletData.hitTrackTarget)
				{
					Vector3 trackHitPos = bulletData.trackHitPos;
					bulletData.UseHitTrackTarget();
					boxRaycast.center = trackHitPos + GetColliderRotation() * colliderOffset;
					BoxRaycast boxRaycast2 = boxRaycast;
					raycast = BulletUtility.CalculateSweptBoxWithMoveAxis(lastBoxRaycast, boxRaycast2.center, boxRaycast2.rot);
				}
				else
				{
					BoxRaycast boxRaycast3 = boxRaycast;
					raycast = BulletUtility.CalculateSweptBoxWithMoveAxis(lastBoxRaycast, boxRaycast3.center, boxRaycast3.rot);
				}
			}
			lastBoxRaycast = boxRaycast;
			result = CollisionManager.BoxOverlap(raycast, m_filter, colliders, bulletData.collisionLayer);
		}
		else if (collisionType == EBulletCollisionType.Sphere)
		{
			Vector3 vector = curPos + bulletData.curRotation * colliderOffset;
			SphereRaycast raycast2 = new SphereRaycast
			{
				center = vector,
				radius = radius
			};
			if (lastPosition != curPosition)
			{
				Vector3 center = (lastSphereRaycast.center + vector) / 2f;
				result = CollisionManager.CapsuleOverlap(new CapsuleRaycast
				{
					point1 = lastSphereRaycast.center,
					point2 = raycast2.center,
					radius = radius,
					center = center
				}, m_filter, bulletData.collisionLayer, colliders);
			}
			else
			{
				result = CollisionManager.SphereOverlap(raycast2, m_filter, colliders, bulletData.collisionLayer);
			}
			lastSphereRaycast = raycast2;
		}
		else if (collisionType == EBulletCollisionType.Sector)
		{
			Quaternion colliderRotation = GetColliderRotation();
			Vector3 vector2 = curPos + colliderRotation * colliderOffset;
			result = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = radius,
				dir = (colliderRotation * Vector3.forward).normalized,
				topPos = vector2 + colliderRotation * new Vector3(0f, height / 2f, 0f),
				botPos = vector2 - colliderRotation * new Vector3(0f, height / 2f, 0f),
				angle = angle,
				rot = colliderRotation
			}, m_filter, colliders);
		}
		else if (collisionType == EBulletCollisionType.Capsule)
		{
			Quaternion colliderRotation2 = GetColliderRotation();
			Vector3 vector3 = curPos + colliderRotation2 * colliderOffset;
			result = CollisionManager.CapsuleOverlap(new CapsuleRaycast
			{
				point1 = vector3 - colliderRotation2 * new Vector3(0f, height / 2f - radius, 0f),
				point2 = vector3 + colliderRotation2 * new Vector3(0f, height / 2f - radius, 0f),
				radius = radius,
				center = vector3
			}, m_filter, colliders);
		}
		else if (collisionType == EBulletCollisionType.Ring)
		{
			Quaternion colliderRotation3 = GetColliderRotation();
			Vector3 vector4 = curPos + colliderRotation3 * colliderOffset;
			RingRaycast ringRaycast = new RingRaycast
			{
				botPos = vector4 - colliderRotation3 * new Vector3(0f, height / 2f, 0f),
				topPos = vector4 + colliderRotation3 * new Vector3(0f, height / 2f, 0f),
				radius = radius,
				innerRadius = innerRadius,
				rot = colliderRotation3
			};
			result = CollisionUtility.CheckRingCollision(m_filter, ringRaycast, angle, colliders);
		}
		lastPosition = curPosition;
		return result;
	}

	private void UpdateLastPosition()
	{
		if (collision && (m_bulletLogicAgent?.GetEntity()?.GetEntity<BulletEntity>())?.data != null)
		{
			InitRayParameter();
		}
	}

	public virtual void OnReset()
	{
		bulletCollisionInfos?.Clear();
		curDynamicCollisionTime = 0f;
	}
}
