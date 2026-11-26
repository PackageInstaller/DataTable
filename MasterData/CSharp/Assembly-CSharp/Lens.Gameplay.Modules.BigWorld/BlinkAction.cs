using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BlinkAction : EntityAction
{
	public MyVector3 position;

	public Vector3 translateOffSet;

	public Vector2 direction;

	private int collisionType;

	private bool isGrounded;

	public override void OnEnter()
	{
		base.OnEnter();
		Vector3 targetPos = position;
		collisionType = m_entity.entity.data.collisionType;
		m_entity.entity.data.SetCollisionType(1024);
		isGrounded = BattleConfigManager.Data.isGrounded;
		if (m_entity.entity is PetEntity petEntity)
		{
			if (petEntity.data.GetPetUltimateCfgProperty() != null)
			{
				isGrounded = petEntity.data.GetPetUltimateCfgProperty()._isGrounded;
			}
			translateOffSet = petEntity.PetUltimateReleasePos(direction);
			if (petEntity.data.GetPetUltimateCfgProperty() != null && petEntity.data.GetPetUltimateCfgProperty()._isPetCastPointEnemy && petEntity.data.heroEntity.entity.data.lockTarget != null && petEntity.data.heroEntity.entity.data.lockTarget.IsValid())
			{
				position = petEntity.data.heroEntity.entity.data.lockTarget.entity.transform.position;
			}
		}
		Vector3 vec = position.ToVector3() + translateOffSet;
		m_entity.entity.data.SetCollisionType(collisionType);
		Vector3 placePoint = vec.ToVector3();
		FindPointCheckParam param = FindPointUtility.CreateFindPointParam(position, placePoint, m_entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)m_entity.entity.data.collisionType);
		param.SetCheckGroundInfo(15f);
		param.SetCheckConnectivityInfo(targetPos, EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
		param.SetPlacePointIterationDelegate(PlacePointIterationDelegate);
		FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
		if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
		{
			Vector3 point = findPointResult.point;
			if (translateOffSet.y > 0f && !isGrounded)
			{
				Vector3 pos = point + new Vector3(0f, translateOffSet.y, 0f);
				if (m_entity.entity is PetEntity petEntity2)
				{
					petEntity2.SafeSetPosition(pos);
				}
				else
				{
					m_entity.entity.data.SetPosition(pos);
				}
			}
			else if (m_entity.entity is PetEntity petEntity3)
			{
				petEntity3.SafeSetPosition(point);
			}
			else
			{
				m_entity.entity.data.SetPosition(point);
			}
		}
		else if (translateOffSet.y > 0f && !isGrounded)
		{
			Vector3 pos2 = m_entity.entity.data.transform.position + new Vector3(0f, translateOffSet.y, 0f);
			if (m_entity.entity is PetEntity petEntity4)
			{
				petEntity4.SafeSetPosition(pos2);
			}
			else
			{
				m_entity.entity.data.SetPosition(pos2);
			}
		}
	}

	public Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount)
	{
		float num = 0f;
		if (isGrounded && m_entity.entity is PetEntity petEntity)
		{
			num = petEntity.data.heroEntity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth();
		}
		if (iterationCount == 0)
		{
			Vector3 placePoint = param.placePoint;
			placePoint.y += num;
			return placePoint;
		}
		int num2 = ((iterationCount >= 4) ? ((iterationCount - 3) * 90) : (-iterationCount * 30));
		Vector3 result = Quaternion.Euler(0f, num2, 0f) * (param.placePoint - param.targetPoint).toXZ() * (1f - (float)iterationCount * 0.1f) + param.targetPoint;
		result.y += num;
		return result;
	}

	public override bool IsFinished()
	{
		return true;
	}
}
