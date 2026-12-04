using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientAirBoxProxy : MonoBehaviour, IAirBox
{
	public AirBoxColliderInfo ColliderInfo;

	public BoxCollider BoxCollider;

	public bool CheckBlockMovement(Entity _targetEntity)
	{
		if (null == ColliderInfo)
		{
			ColliderInfo = gameObject.GetComponent<AirBoxColliderInfo>();
			if (null == ColliderInfo)
			{
				return false;
			}
		}
		if (null == BoxCollider)
		{
			BoxCollider = gameObject.GetComponent<BoxCollider>();
			if (null == BoxCollider)
			{
				return false;
			}
		}
		if (PawnUtil.CheckEntityType(_targetEntity, GameTagEnumExtend.RolePawnTag))
		{
			if (ColliderInfo.TeamId < 0)
			{
				return CheckBlockRoleSameTeam(_targetEntity);
			}
			World world = _targetEntity.GetEntityWorld() as World;
			uint teamId = (uint)ColliderInfo.TeamId;
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, _targetEntity);
			if (TeamUtils.CheckFactionTeam(world, teamGroupId, teamId))
			{
				return CheckBlockRoleSameTeam(_targetEntity);
			}
			return CheckBlockRoleEnemyTeam(_targetEntity);
		}
		if (PawnUtil.CheckEntityType(_targetEntity, GameTagEnumExtend.MonsterTag))
		{
			return CheckBlockMonsterMovement(_targetEntity);
		}
		return false;
	}

	private bool CheckBlockRoleSameTeam(Entity _targetEntity)
	{
		if (ColliderInfo.PlayerBlockType == AirBoxBlockType.NotBlock)
		{
			return false;
		}
		if (AirBoxBlockType.BothBlock == ColliderInfo.PlayerBlockType)
		{
			return true;
		}
		bool flag = CheckOutOfAirBoxBoundary(in ColliderInfo.DirCenterPos, _targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3());
		if (AirBoxBlockType.OnlyEnter == ColliderInfo.PlayerBlockType)
		{
			return !flag;
		}
		if (AirBoxBlockType.OnlyExit == ColliderInfo.PlayerBlockType)
		{
			return flag;
		}
		return false;
	}

	private bool CheckBlockRoleFriendTeam(Entity _targetEntity)
	{
		if (ColliderInfo.FirendTeamBlockType == AirBoxBlockType.NotBlock)
		{
			return false;
		}
		if (AirBoxBlockType.BothBlock == ColliderInfo.FirendTeamBlockType)
		{
			return true;
		}
		bool flag = CheckOutOfAirBoxBoundary(in ColliderInfo.DirCenterPos, _targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3());
		if (AirBoxBlockType.OnlyEnter == ColliderInfo.PlayerBlockType)
		{
			return !flag;
		}
		if (AirBoxBlockType.OnlyExit == ColliderInfo.PlayerBlockType)
		{
			return flag;
		}
		return false;
	}

	private bool CheckBlockRoleEnemyTeam(Entity _targetEntity)
	{
		if (ColliderInfo.EnemyTeamBlockType == AirBoxBlockType.NotBlock)
		{
			return false;
		}
		if (AirBoxBlockType.BothBlock == ColliderInfo.EnemyTeamBlockType)
		{
			return true;
		}
		bool flag = CheckOutOfAirBoxBoundary(in ColliderInfo.DirCenterPos, _targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3());
		if (AirBoxBlockType.OnlyEnter == ColliderInfo.EnemyTeamBlockType)
		{
			return !flag;
		}
		if (AirBoxBlockType.OnlyExit == ColliderInfo.EnemyTeamBlockType)
		{
			return flag;
		}
		return false;
	}

	private bool CheckBlockMonsterMovement(Entity _targetEntity)
	{
		if (ColliderInfo.MonsterBlockType == AirBoxBlockType.NotBlock)
		{
			return false;
		}
		if (AirBoxBlockType.BothBlock == ColliderInfo.MonsterBlockType)
		{
			return true;
		}
		bool flag = CheckOutOfAirBoxBoundary(in ColliderInfo.DirCenterPos, _targetEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3());
		if (AirBoxBlockType.OnlyEnter == ColliderInfo.MonsterBlockType)
		{
			return !flag;
		}
		if (AirBoxBlockType.OnlyExit == ColliderInfo.MonsterBlockType)
		{
			return flag;
		}
		return false;
	}

	private bool CheckOutOfAirBoxBoundary(in Vector3 _airBoxCenter, in Vector3 _entityPos)
	{
		Vector3 vector = transform.localPosition - transform.lossyScale.x * 0.5f * transform.right;
		Vector3 right = transform.right;
		Vector3 lhs = new Vector3(_airBoxCenter.x, vector.y, _airBoxCenter.z) - vector;
		Vector3 lhs2 = new Vector3(_entityPos.x, vector.y, _entityPos.z) - vector;
		Vector3 lhs3 = Vector3.Cross(lhs, right);
		Vector3 rhs = Vector3.Cross(lhs2, right);
		return Vector3.Dot(lhs3, rhs) < 0f;
	}
}
