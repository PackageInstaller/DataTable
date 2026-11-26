using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LockUtility
{
	public enum ETargetSelectionManualPreference
	{
		None,
		MovementDirection,
		CameraDirection,
		Distance
	}

	private enum ESkillDirectionType
	{
		DirectionType_0,
		DirectionType_1,
		DirectionType_2,
		DirectionType_3,
		DirectionType_4,
		DirectionType_5,
		DirectionType_6,
		DirectionType_7
	}

	private abstract class LockTargetSortComparerBase : IComparer<EntityHandle>
	{
		public bool lowerPriorityIfSelected;

		public Dictionary<int, int> selectionCountByEntityId;

		public int Compare(EntityHandle a, EntityHandle b)
		{
			if (lowerPriorityIfSelected && selectionCountByEntityId != null)
			{
				int num = (selectionCountByEntityId.TryGetValue(a.GetEntity<AliveEntity>().data.entityId, out var value) ? value : 0);
				int value2 = (selectionCountByEntityId.TryGetValue(b.GetEntity<AliveEntity>().data.entityId, out var value3) ? value3 : 0);
				int num2 = num.CompareTo(value2);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return CompareSub(a, b);
		}

		protected abstract int CompareSub(EntityHandle a, EntityHandle b);
	}

	private class CheckSectorCollisionSortComparer : LockTargetSortComparerBase
	{
		public bool checkAngle;

		public float checkAngleApproximate;

		public List<int> lockPriority;

		public Vector3 position;

		public MyVector2 dir;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			int num = 0;
			int num2 = (checkAngle ? 3 : 2);
			num += GetLockPriority(lockPriority, a).CompareTo(GetLockPriority(lockPriority, b)) * num2;
			if (checkAngle)
			{
				float lockAngle = GetLockAngle(position, a.GetEntity<AliveEntity>().transform.position, dir);
				float lockAngle2 = GetLockAngle(position, b.GetEntity<AliveEntity>().transform.position, dir);
				num += CompareValue(lockAngle, lockAngle2, checkAngleApproximate) * --num2;
			}
			Vector3 vector = a.GetEntity<AliveEntity>().data.transform.position - position;
			Vector3 vector2 = b.GetEntity<AliveEntity>().data.transform.position - position;
			return num + vector.sqrMagnitude.CompareTo(vector2.sqrMagnitude);
		}
	}

	private class BigWorldSectorCollisionSortComparer : LockTargetSortComparerBase
	{
		public float worldLockAngle;

		public float worldLockRange;

		public List<int> lockPriority;

		public Vector3 position;

		public MyVector2 dir;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			int num = 0;
			int num2 = 10;
			num += GetLockPriority(lockPriority, a).CompareTo(GetLockPriority(lockPriority, b)) * num2;
			if (num == 0)
			{
				float lockAngle = GetLockAngle(position, a.GetEntity<AliveEntity>().transform.position, dir);
				float lockAngle2 = GetLockAngle(position, b.GetEntity<AliveEntity>().transform.position, dir);
				float num3 = Mathf.Abs(lockAngle - lockAngle2);
				float num4 = (float)num2 / (1f + num3 / worldLockAngle);
				int num5 = lockAngle.CompareTo(lockAngle2);
				float num6 = Vector3.Distance(a.GetEntity<AliveEntity>().data.transform.position, position);
				float num7 = Vector3.Distance(b.GetEntity<AliveEntity>().data.transform.position, position);
				float num8 = Mathf.Abs(num6 - num7);
				float num9 = (float)num2 / (1f + num8 / worldLockRange);
				int num10 = num6.CompareTo(num7);
				num = (((float)num5 * num4 + (float)num10 * num9 > 0f) ? 1 : (-1));
			}
			return num;
		}
	}

	private class CheckCircleCollisionSortComparer : LockTargetSortComparerBase
	{
		public List<int> lockPriority;

		public AliveData aliveData;

		public List<ELockTargetSortType> lockTargetSortTypes;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			int num = 0;
			int num2 = 1 + lockTargetSortTypes.Count;
			Vector3 position = aliveData.transform.position;
			num += GetLockPriority(lockPriority, a).CompareTo(GetLockPriority(lockPriority, b)) * num2;
			for (int i = 0; i < lockTargetSortTypes.Count; i++)
			{
				if (lockTargetSortTypes.get_Item(i) == ELockTargetSortType.CameraForward)
				{
					Vector2 skillDirectionCameraForward = GetSkillDirectionCameraForward(aliveData);
					float lockAngle = GetLockAngle(position, a.GetEntity<AliveEntity>().transform.position, skillDirectionCameraForward);
					float lockAngle2 = GetLockAngle(position, b.GetEntity<AliveEntity>().transform.position, skillDirectionCameraForward);
					num += CompareValue(lockAngle, lockAngle2, 30f) * --num2;
				}
				if (lockTargetSortTypes.get_Item(i) == ELockTargetSortType.Distance)
				{
					float magnitude = (a.GetEntity<AliveEntity>().data.transform.position - position).magnitude;
					float magnitude2 = (b.GetEntity<AliveEntity>().data.transform.position - position).magnitude;
					num += CompareValue(magnitude, magnitude2, 1f) * --num2;
				}
				if (lockTargetSortTypes.get_Item(i) == ELockTargetSortType.EntityForward)
				{
					Vector2 vector = aliveData.transform.forward.ToVector2XZ();
					float lockAngle3 = GetLockAngle(position, a.GetEntity<AliveEntity>().transform.position, vector);
					float lockAngle4 = GetLockAngle(position, b.GetEntity<AliveEntity>().transform.position, vector);
					num += CompareValue(lockAngle3, lockAngle4, 30f) * --num2;
				}
			}
			if (num == 0)
			{
				Vector3 vector2 = a.GetEntity<AliveEntity>().data.transform.position - position;
				Vector3 vector3 = b.GetEntity<AliveEntity>().data.transform.position - position;
				num += vector2.sqrMagnitude.CompareTo(vector3.sqrMagnitude);
			}
			return num;
		}
	}

	private class PlayerTargetSelectionPreferenceSortComparer : LockTargetSortComparerBase
	{
		public List<int> lockPriority;

		public AliveData aliveData;

		public MyVector2 direction;

		public float searchRange;

		public float distanceWeight;

		public float directionWeight;

		public float stickyWeight;

		public bool useSticky;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			float playerTargetSelectionScore = GetPlayerTargetSelectionScore(a, aliveData, direction, searchRange, distanceWeight, directionWeight, stickyWeight, useSticky);
			int num = GetPlayerTargetSelectionScore(b, aliveData, direction, searchRange, distanceWeight, directionWeight, stickyWeight, useSticky).CompareTo(playerTargetSelectionScore);
			if (num != 0)
			{
				return num;
			}
			num = GetLockPriority(lockPriority, a).CompareTo(GetLockPriority(lockPriority, b));
			if (num != 0)
			{
				return num;
			}
			Vector3 position = aliveData.transform.position;
			float horizontalDistance = GetHorizontalDistance(position, a.GetEntity<AliveEntity>().data.transform.position);
			float horizontalDistance2 = GetHorizontalDistance(position, b.GetEntity<AliveEntity>().data.transform.position);
			return horizontalDistance.CompareTo(horizontalDistance2);
		}
	}

	private class ElementTargetSortComparer : LockTargetSortComparerBase
	{
		public Vector3 position;

		public EntityHandle currentLockTarget;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			if (currentLockTarget != null)
			{
				if (a == currentLockTarget)
				{
					return -1;
				}
				if (b == currentLockTarget)
				{
					return 1;
				}
			}
			Vector3 vector = a.GetEntity<AliveEntity>().data.transform.position - position;
			Vector3 vector2 = b.GetEntity<AliveEntity>().data.transform.position - position;
			return vector.sqrMagnitude.CompareTo(vector2.sqrMagnitude);
		}
	}

	private class DistanceOnlySortComparer : LockTargetSortComparerBase
	{
		public Vector3 position;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			Vector3 vector = a.GetEntity<AliveEntity>().data.transform.position - position;
			Vector3 vector2 = b.GetEntity<AliveEntity>().data.transform.position - position;
			return vector.sqrMagnitude.CompareTo(vector2.sqrMagnitude);
		}
	}

	private class InRangeTargetSortComparer : LockTargetSortComparerBase
	{
		public Vector3 startPosition;

		public ELockSelectTargetType lockSelectTargetType;

		protected override int CompareSub(EntityHandle a, EntityHandle b)
		{
			AliveData data = a.GetEntity<AliveEntity>().data;
			AliveData data2 = b.GetEntity<AliveEntity>().data;
			if (data == null || data2 == null)
			{
				return 0;
			}
			float sortValue = GetSortValue(data);
			float sortValue2 = GetSortValue(data2);
			int num = 0;
			switch (lockSelectTargetType)
			{
			case ELockSelectTargetType.CurrentMaxHpPercent:
			case ELockSelectTargetType.CurrentMaxHp:
				return sortValue2.CompareTo(sortValue);
			case ELockSelectTargetType.CurrentMinHpPercent:
			case ELockSelectTargetType.CurrentMinHp:
			case ELockSelectTargetType.NearestTarget:
				return sortValue.CompareTo(sortValue2);
			default:
				return 0;
			}
		}

		private float GetSortValue(AliveData data)
		{
			switch (lockSelectTargetType)
			{
			case ELockSelectTargetType.CurrentMinHp:
			case ELockSelectTargetType.CurrentMaxHp:
				return data.aliveProperty.hp;
			case ELockSelectTargetType.CurrentMinHpPercent:
			case ELockSelectTargetType.CurrentMaxHpPercent:
				return data.aliveProperty.hp / data.aliveProperty.maxHp;
			case ELockSelectTargetType.NearestTarget:
				return Vector3.SqrMagnitude(data.transform.position - startPosition);
			default:
				return 0f;
			}
		}
	}

	public static ETargetSelectionManualPreference TargetSelectionManualPreference = ETargetSelectionManualPreference.None;

	private static List<EntityHandle> tempCollisionTargets = new List<EntityHandle>();

	private static List<EntityHandle> tempCollisionTargets2nd = new List<EntityHandle>();

	private static List<EntityHandle> tempCollisionTargets3rd = new List<EntityHandle>();

	private static List<EntityHandle> tempCollisionTargets4th = new List<EntityHandle>();

	private static List<EntityHandle> tempSearchTargets = new List<EntityHandle>();

	private static List<EntityHandle> tempInRangeSelectEntities = new List<EntityHandle>();

	private static bool isLastInput = false;

	private static bool isLastInput2 = false;

	private static MyVector2 lastInput = default;

	private static CheckSectorCollisionSortComparer sectorCollisionSortComparer = new CheckSectorCollisionSortComparer();

	private static BigWorldSectorCollisionSortComparer bigWorldSectorCollisionSortComparer = new BigWorldSectorCollisionSortComparer();

	private static CheckCircleCollisionSortComparer circleCollisionSortComparer = new CheckCircleCollisionSortComparer();

	private static ElementTargetSortComparer elementTargetSortComparer = new ElementTargetSortComparer();

	private static DistanceOnlySortComparer distanceOnlySortComparer = new DistanceOnlySortComparer();

	private static InRangeTargetSortComparer inRangeTargetSortComparer = new InRangeTargetSortComparer();

	private static PlayerTargetSelectionPreferenceSortComparer playerTargetSelectionPreferenceSortComparer = new PlayerTargetSelectionPreferenceSortComparer();

	public static Vector2 GetSkillLockDirection(TDSkillsubLogic skillConfig, EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		AliveEntity skillDirectionInputSource = GetSkillDirectionInputSource(entity);
		Vector2 inputVector = skillDirectionInputSource.data.inputVector;
		EntityHandle lockTarget = skillDirectionInputSource.data.lockTarget;
		EntityHandle player = skillDirectionInputSource.GetPlayer();
		Vector2 skillDirectionCameraForward = GetSkillDirectionCameraForward(entity);
		float angleFromVector = GetAngleFromVector2(skillDirectionCameraForward);
		float angleFromVector2 = GetAngleFromVector2(inputVector);
		float angleFromVector3 = GetAngleFromVector2(player.GetEntity<PlayerEntity>().data.playerMoveAxis);
		float angleFromVector4 = GetAngleFromVector2(lastInput);
		CheckAndResetTarget(skillConfig, entityHandle);
		if (skillConfig.directionType == 0)
		{
			isLastInput = false;
			RequestSearch(skillConfig, angleFromVector, entityHandle, onlyAlert: false, checkAngle: true);
			lockTarget = entity.data.lockTarget;
			if (lockTarget != null)
			{
				Vector3 zero = Vector3.zero;
				zero = (lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.data.transform.position).normalized;
				if (GetDefaultDirection(lockTarget, entityHandle, out var dir))
				{
					zero = dir;
				}
				return new Vector2(zero.x, zero.z);
			}
		}
		else
		{
			if (skillConfig.directionType == 1)
			{
				isLastInput = false;
				if (inputVector != Vector2.zero)
				{
					return inputVector;
				}
				return Vector2.zero;
			}
			if (skillConfig.directionType == 2)
			{
				isLastInput = false;
				if (inputVector != Vector2.zero)
				{
					return inputVector;
				}
				RequestSearch(skillConfig, angleFromVector, entityHandle, onlyAlert: false, checkAngle: false);
				if (entity.data.lockTarget != null)
				{
					Vector3 vector = (entity.data.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.data.transform.position).normalized;
					entity.GetPlayer()?.GetEntity<PlayerEntity>().data.SetLockTarget(entity.data.lockTarget);
					if (GetDefaultDirection(entity.data.lockTarget, entityHandle, out var dir2))
					{
						vector = dir2;
					}
					return new Vector2(vector.x, vector.z);
				}
			}
			else if (skillConfig.directionType == 3)
			{
				if (entity.data.lockTarget == null || !isLastInput || CompareValue(angleFromVector4, angleFromVector3, 15f) != 0)
				{
					if (inputVector != Vector2.zero)
					{
						RequestSearch(skillConfig, angleFromVector2, entityHandle, onlyAlert: false, checkAngle: true);
					}
					else
					{
						RequestSearch(skillConfig, angleFromVector, entityHandle, onlyAlert: false, checkAngle: true);
						isLastInput = false;
					}
				}
				else
				{
					entity.data.SetLockTarget(entity.data.lockTarget);
				}
				if (entity.data.lockTarget != null)
				{
					Vector3 vector2 = (entity.data.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.data.transform.position).normalized;
					entity.GetPlayer()?.GetEntity<AliveEntity>().data.SetLockTarget(entity.data.lockTarget);
					if (GetDefaultDirection(entity.data.lockTarget, entityHandle, out var dir3))
					{
						vector2 = dir3;
					}
					return new Vector2(vector2.x, vector2.z);
				}
			}
			else
			{
				if (skillConfig.directionType == 4)
				{
					RequestSearch(skillConfig, angleFromVector, entityHandle, onlyAlert: false, checkAngle: true, canNullResetTarget: true);
					if (entity.data.lockTarget != null)
					{
						Vector3 vector3 = (entity.data.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.data.transform.position).normalized;
						if (GetDefaultDirection(entity.data.lockTarget, entityHandle, out var dir4))
						{
							vector3 = dir4;
						}
						return new Vector2(vector3.x, vector3.z);
					}
					if (inputVector != Vector2.zero)
					{
						return inputVector;
					}
					return skillDirectionCameraForward;
				}
				if (skillConfig.directionType == 5)
				{
					entity.data.SetLockTarget(null);
					if (inputVector != Vector2.zero)
					{
						return inputVector;
					}
					return skillDirectionCameraForward;
				}
				if (skillConfig.directionType == 6)
				{
					entity.data.SetLockTarget(null);
					return entity.data.transform.forward.ToVector2XZ();
				}
				if (skillConfig.directionType == 7)
				{
					return skillDirectionCameraForward;
				}
			}
		}
		return inputVector;
	}

	public static GetSkillLockDirection2Args GetSkillLockDirection2(TDSkillsubLogic skillConfig, EntityHandle entity)
	{
		GetSkillLockDirection2Args getSkillLockDirection2Args = ClassManager.Get<GetSkillLockDirection2Args>();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return getSkillLockDirection2Args;
		}
		Vector2 inputVector = controllingEntity.GetEntity<AliveEntity>().data.inputVector;
		float angleFromVector = GetAngleFromVector2(CameraManager.mainCamera.transform.forward.ToVector2XZ());
		float angleFromVector2 = GetAngleFromVector2(inputVector);
		float angleFromVector3 = GetAngleFromVector2(EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.playerMoveAxis);
		float angleFromVector4 = GetAngleFromVector2(lastInput);
		if (skillConfig.directionType == 0)
		{
			isLastInput2 = false;
			RequestSearch2(skillConfig, angleFromVector, entity, onlyAlert: false, checkAngle: true, getSkillLockDirection2Args);
			if (getSkillLockDirection2Args.status == SkillLockStatus.LockTarget)
			{
				EntityHandle lockTarget = getSkillLockDirection2Args.lockTarget;
				Vector3 zero = Vector3.zero;
				zero = (lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position).normalized;
				if (GetDefaultDirection(lockTarget, entity, out var dir))
				{
					zero = dir;
				}
				getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
				getSkillLockDirection2Args.skillLockDirection = new Vector2(zero.x, zero.z);
				return getSkillLockDirection2Args;
			}
		}
		else
		{
			if (skillConfig.directionType == 1)
			{
				isLastInput2 = false;
				getSkillLockDirection2Args.status = SkillLockStatus.LockDirection;
				if (inputVector != Vector2.zero)
				{
					getSkillLockDirection2Args.skillLockDirection = inputVector;
				}
				return getSkillLockDirection2Args;
			}
			if (skillConfig.directionType == 2)
			{
				isLastInput2 = false;
				if (inputVector != Vector2.zero)
				{
					getSkillLockDirection2Args.skillLockDirection = inputVector;
					return getSkillLockDirection2Args;
				}
				RequestSearch2(skillConfig, angleFromVector, entity, onlyAlert: false, checkAngle: false, getSkillLockDirection2Args);
				if (getSkillLockDirection2Args.status == SkillLockStatus.LockTarget)
				{
					Vector3 vector = (getSkillLockDirection2Args.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position).normalized;
					if (GetDefaultDirection(getSkillLockDirection2Args.lockTarget, entity, out var dir2))
					{
						vector = dir2;
					}
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = new Vector2(vector.x, vector.z);
					return getSkillLockDirection2Args;
				}
			}
			else if (skillConfig.directionType == 3)
			{
				if (entity.GetEntity<AliveEntity>().data.lockTarget == null || !isLastInput2 || CompareValue(angleFromVector4, angleFromVector3, 15f) != 0)
				{
					if (inputVector != Vector2.zero)
					{
						RequestSearch2(skillConfig, angleFromVector2, entity, onlyAlert: false, checkAngle: true, getSkillLockDirection2Args);
					}
					else
					{
						RequestSearch2(skillConfig, angleFromVector, entity, onlyAlert: false, checkAngle: true, getSkillLockDirection2Args);
						isLastInput2 = false;
					}
				}
				else
				{
					getSkillLockDirection2Args.status |= SkillLockStatus.LockTarget;
					getSkillLockDirection2Args.lockTarget = entity.GetEntity<AliveEntity>().data.lockTarget;
				}
				if (getSkillLockDirection2Args.status == SkillLockStatus.LockTarget)
				{
					Vector3 vector2 = (getSkillLockDirection2Args.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position).normalized;
					if (GetDefaultDirection(getSkillLockDirection2Args.lockTarget, entity, out var dir3))
					{
						vector2 = dir3;
					}
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = new Vector2(vector2.x, vector2.z);
					return getSkillLockDirection2Args;
				}
			}
			else
			{
				if (skillConfig.directionType == 4)
				{
					RequestSearch2(skillConfig, angleFromVector, entity, onlyAlert: false, checkAngle: true, getSkillLockDirection2Args, canNullResetTarget: true);
					if (getSkillLockDirection2Args.status == SkillLockStatus.LockTarget)
					{
						Vector3 vector3 = (getSkillLockDirection2Args.lockTarget.GetEntity<AliveEntity>().data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position).normalized;
						if (GetDefaultDirection(getSkillLockDirection2Args.lockTarget, entity, out var dir4))
						{
							vector3 = dir4;
						}
						getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
						getSkillLockDirection2Args.skillLockDirection = new Vector2(vector3.x, vector3.z);
						return getSkillLockDirection2Args;
					}
					if (inputVector != Vector2.zero)
					{
						getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
						getSkillLockDirection2Args.skillLockDirection = inputVector;
						return getSkillLockDirection2Args;
					}
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = CameraManager.mainCamera.transform.forward.ToVector2XZ();
					return getSkillLockDirection2Args;
				}
				if (skillConfig.directionType == 5)
				{
					if (inputVector != Vector2.zero)
					{
						getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
						getSkillLockDirection2Args.skillLockDirection = inputVector;
						return getSkillLockDirection2Args;
					}
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = CameraManager.mainCamera.transform.forward.ToVector2XZ();
					return getSkillLockDirection2Args;
				}
				if (skillConfig.directionType == 6)
				{
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = CameraManager.mainCamera.transform.forward.ToVector2XZ();
					return getSkillLockDirection2Args;
				}
				if (skillConfig.directionType == 7)
				{
					getSkillLockDirection2Args.status |= SkillLockStatus.LockDirection;
					getSkillLockDirection2Args.skillLockDirection = Vector3.Project(CameraManager.mainCamera.transform.forward, Vector3.up).normalized;
					return getSkillLockDirection2Args;
				}
			}
		}
		return getSkillLockDirection2Args;
	}

	private static bool GetDefaultDirection(EntityHandle lockTarget, EntityHandle attackEntity, out Vector3 dir)
	{
		dir = Vector3.zero;
		if (lockTarget.GetEntity<AliveEntity>().data.controlProperty.HasControlElement(EControlElementType.KnockUp))
		{
			return false;
		}
		if (EntityManager.GetPlayer(attackEntity.GetEntity<AliveEntity>().data.playerId)?.GetEntity<AliveEntity>().data.lookAtLockTarget != null)
		{
			dir = (CameraManager.GetLookAtNode().transform.position - attackEntity.GetEntity<AliveEntity>().data.transform.worldPosition).normalized;
			return true;
		}
		List<string> beHitPoint = lockTarget.GetEntity<AliveEntity>().data.unitConfig.GetBeHitPoint();
		if (beHitPoint == null || beHitPoint.Count == 0)
		{
			dir = (lockTarget.GetEntity<AliveEntity>().transform.worldPosition - attackEntity.GetEntity<AliveEntity>().transform.worldPosition).normalized;
			return true;
		}
		Transform transform = lockTarget.GetEntity<AliveEntity>().model.GetTransform(beHitPoint.get_Item(0))?.transform;
		if (transform != null)
		{
			dir = transform.position - attackEntity.GetEntity<AliveEntity>().data.transform.worldPosition;
			return true;
		}
		MJLog.LogError("entityId 为 {0} 的 {1} 模型策划没有配置对应的绑点 : {2}", lockTarget.GetEntity<AliveEntity>().data.entityId, lockTarget.GetEntity<AliveEntity>().data.transform.gameObject.name, beHitPoint.get_Item(0));
		return false;
	}

	private static bool UsesRecordedSkillDirection(AliveData data)
	{
		if (data.controlMode != BaseData.ControlMode.RecordControl)
		{
			return data.controlMode == BaseData.ControlMode.ReplayControl;
		}
		return true;
	}

	internal static AliveEntity GetSkillDirectionInputSource(AliveEntity entity)
	{
		if (!UsesRecordedSkillDirection(entity.data))
		{
			return EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		}
		return entity;
	}

	private static Vector2 GetSkillDirectionInput(AliveData data)
	{
		if (!UsesRecordedSkillDirection(data))
		{
			return EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.inputVector;
		}
		return data.inputVector;
	}

	internal static Vector2 GetSkillDirectionCameraForward(AliveEntity entity)
	{
		if (entity.data.controlMode != BaseData.ControlMode.ReplayControl)
		{
			return CameraManager.mainCamera.transform.forward.ToVector2XZ();
		}
		return entity.state.globalData.recordCameraValue.ToVector2XZ();
	}

	private static Vector2 GetSkillDirectionCameraForward(AliveData data)
	{
		if (data.controlMode != BaseData.ControlMode.ReplayControl)
		{
			return CameraManager.mainCamera.transform.forward.ToVector2XZ();
		}
		return GetSkillDirectionCameraForward(EntityManager.GetAliveEntity(data.entityId).GetEntity<AliveEntity>());
	}

	private static void CheckAndResetTarget(TDSkillsubLogic skillConfig, EntityHandle entityHandle)
	{
		if (entityHandle != null)
		{
			AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
			if (entity != null && entity.data.lockTarget != null && (!entity.data.lockTarget.IsValid() || entity.data.lockTarget.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive || (!BattleManager.IsInBattle(entityHandle) && entity.data.lockTarget.GetEntity<AliveEntity>().data.entityType != EEntityType.PuzzleItem)))
			{
				entity.data.SetLockTarget(null);
			}
		}
	}

	private static void RequestSearch(TDSkillsubLogic skillConfig, MyFloat angle, EntityHandle entity, bool onlyAlert, bool checkAngle, bool canNullResetTarget = false, ETargetSelectionManualPreference manualPreference = ETargetSelectionManualPreference.None)
	{
		RequestSearchArgs requestSearchArgs = ClassManager.Get<RequestSearchArgs>();
		requestSearchArgs.angle = skillConfig.lockAngle.ToFloat().ToFloat();
		requestSearchArgs.range = (onlyAlert ? (MyFloat.One * -1) : (MyFloat.One * skillConfig.lockRange));
		requestSearchArgs.lockRangeAngle = skillConfig.lockRangeAngle;
		requestSearchArgs.alertRange = skillConfig.lockAlertRange.ToFloat().ToFloat();
		requestSearchArgs.targetType = (ETargetType)skillConfig.targetType;
		foreach (int item in skillConfig.GetLockCondition())
		{
			requestSearchArgs.lockConditionType.Add((ELockConditionType)item);
		}
		requestSearchArgs.direction = angle;
		requestSearchArgs.useDirection = skillConfig.useDirection;
		requestSearchArgs.canNullResetTarget = canNullResetTarget;
		requestSearchArgs.checkAngle = checkAngle;
		requestSearchArgs.lockPriority = skillConfig.GetBattleLockPriority();
		requestSearchArgs.worldLockPriority = skillConfig.GetWorldLockPriority();
		requestSearchArgs.worldLockRangeAngle = skillConfig.worldLockRangeAngle;
		requestSearchArgs.worldRange = skillConfig.worldLockRange;
		requestSearchArgs.worldAngle = skillConfig.worldLockAngle;
		requestSearchArgs.targetSelectionManualPreference = manualPreference;
		foreach (int item2 in skillConfig.GetLockTargetSortType())
		{
			requestSearchArgs.lockTargetSortTypes.Add((ELockTargetSortType)item2);
		}
		entity.entity.Transmit(ETransmitType.SearchTarget, requestSearchArgs);
		requestSearchArgs.Free();
	}

	private static void RequestSearch2(TDSkillsubLogic skillConfig, MyFloat angle, EntityHandle entity, bool onlyAlert, bool checkAngle, GetSkillLockDirection2Args skillLockTargetArgs, bool canNullResetTarget = false)
	{
		RequestSearch2Args requestSearch2Args = ClassManager.Get<RequestSearch2Args>();
		requestSearch2Args.skillLockTargetArgs = skillLockTargetArgs;
		requestSearch2Args.angle = skillConfig.lockAngle.ToFloat().ToFloat();
		requestSearch2Args.range = (onlyAlert ? (MyFloat.One * -1) : (MyFloat.One * skillConfig.lockRange));
		requestSearch2Args.lockRangeAngle = skillConfig.lockRangeAngle;
		requestSearch2Args.alertRange = skillConfig.lockAlertRange.ToFloat().ToFloat();
		requestSearch2Args.targetType = (ETargetType)skillConfig.targetType;
		foreach (int item in skillConfig.GetLockCondition())
		{
			requestSearch2Args.lockConditionType.Add((ELockConditionType)item);
		}
		requestSearch2Args.direction = angle;
		requestSearch2Args.useDirection = skillConfig.useDirection;
		requestSearch2Args.canNullResetTarget = canNullResetTarget;
		requestSearch2Args.checkAngle = checkAngle;
		requestSearch2Args.lockPriority = skillConfig.GetBattleLockPriority();
		requestSearch2Args.worldLockPriority = skillConfig.GetWorldLockPriority();
		requestSearch2Args.worldLockRangeAngle = skillConfig.worldLockRangeAngle;
		requestSearch2Args.worldRange = skillConfig.worldLockRange;
		requestSearch2Args.worldAngle = skillConfig.worldLockAngle;
		foreach (int item2 in skillConfig.GetLockTargetSortType())
		{
			requestSearch2Args.lockTargetSortTypes.Add((ELockTargetSortType)item2);
		}
		entity.entity.Transmit(ETransmitType.SearchTarget2, requestSearch2Args);
		requestSearch2Args.Free();
	}

	public static bool IsExcludedSearchTarget(EntityHandle target, RequestSearchArgs args)
	{
		if (args == null || target == null)
		{
			return false;
		}
		if (args.excludePet)
		{
			Entity entity = target.entity;
			if (entity != null && entity.data.entityType == EEntityType.Pet)
			{
				return true;
			}
		}
		if (args.requireAliveTarget)
		{
			if (target.entity?.data is AliveData aliveData)
			{
				return aliveData.aliveState != EEntityAliveState.Alive;
			}
			return true;
		}
		return false;
	}

	public static EntityHandle GetTargetInAttackRange(AliveData aliveData, RequestSearchArgs args, MyVector2 dir)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(aliveData.entityId);
		_ = aliveEntity.entity;
		if (BattleManager.IsInBattle(aliveEntity))
		{
			return GetTargetInBattleAttackRange(aliveData, args, dir, args.targetSelectionManualPreference);
		}
		return GetTargetInBigWorldAttackRange(aliveData, args, dir);
	}

	private static EntityHandle GetTargetInBattleAttackRange(AliveData aliveData, RequestSearchArgs args, MyVector2 dir, ETargetSelectionManualPreference preference)
	{
		ETargetType targetType = args.targetType;
		MyFloat range = args.range;
		MyFloat alertRange = args.alertRange;
		MyFloat myFloat = ((preference == ETargetSelectionManualPreference.Distance) ? ((MyFloat)360) : args.angle);
		bool checkAngle = args.checkAngle;
		List<int> lockPriority = args.lockPriority;
		List<ELockTargetSortType> lockTargetSortTypes = args.lockTargetSortTypes;
		ECampTypeFilter targetCampType = GetTargetCampType(aliveData.campType, targetType);
		bool flag = targetType == ETargetType.Any;
		Vector3 position = aliveData.transform.position;
		tempCollisionTargets.Clear();
		tempSearchTargets.Clear();
		AliveEntity aliveEntity = EntityManager.GetPlayer(aliveData.playerId)?.entity as AliveEntity;
		if (aliveEntity?.data.lookAtLockTarget != null && !IsExcludedSearchTarget(aliveEntity.data.lookAtLockTarget, args))
		{
			return aliveEntity.data.lookAtLockTarget;
		}
		long num = 2305843043256233294L;
		if (lockPriority != null && lockPriority.Count > 0)
		{
			num = 0L;
			foreach (int item in lockPriority)
			{
				num |= 1L << item;
			}
		}
		if (args.excludePet)
		{
			num &= -2049;
		}
		bool flag2 = preference == ETargetSelectionManualPreference.MovementDirection && GetSkillDirectionInput(aliveData) == Vector2.zero;
		ETargetSelectionManualPreference effectiveTargetSelectionPreference = GetEffectiveTargetSelectionPreference(preference, aliveData);
		MyVector2 targetSelectionSortDirection = GetTargetSelectionSortDirection(effectiveTargetSelectionPreference, dir, aliveData);
		if (effectiveTargetSelectionPreference == ETargetSelectionManualPreference.None && aliveData.lockTarget != null && !IsExcludedSearchTarget(aliveData.lockTarget, args) && GetSkillDirectionInput(aliveData) == Vector2.zero)
		{
			return aliveData.lockTarget;
		}
		if (!flag2)
		{
			Vector3 position2 = aliveData.transform.position;
			Quaternion rotation = aliveData.transform.rotation;
			List<CollisionInfo> list = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = alertRange,
				dir = targetSelectionSortDirection.ToVector3XZ(),
				topPos = position2 + rotation * new Vector3(0f, alertRange, 0f),
				botPos = position2 - rotation * new Vector3(0f, alertRange, 0f),
				angle = myFloat,
				rot = rotation
			}, new CollisionFilter
			{
				campMask = targetCampType,
				typeFilter = num
			}, null, draw: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				tempCollisionTargets.Add(list.get_Item(i).entity);
			}
			for (int j = 0; j < tempCollisionTargets.Count; j++)
			{
				Entity entity = tempCollisionTargets.get_Item(j).entity;
				AliveData aliveData2 = entity.data as AliveData;
				if (entity.data.entityType != EEntityType.Throwable && entity.data.entityType != EEntityType.Bullet && aliveData2.aliveState == EEntityAliveState.Alive && aliveData2.entityId != aliveData.entityId && aliveData2.banishProperty.canBeSelected)
				{
					tempSearchTargets.Add(tempCollisionTargets.get_Item(j));
				}
			}
			SortBattleSectorTargets(aliveData, args, targetSelectionSortDirection, effectiveTargetSelectionPreference, alertRange, checkAngle, lockPriority, position);
			if (tempSearchTargets.Count > 0)
			{
				if (effectiveTargetSelectionPreference == ETargetSelectionManualPreference.None && aliveData.lockTarget != null && tempSearchTargets.Contains(aliveData.lockTarget))
				{
					return aliveData.lockTarget;
				}
				if (effectiveTargetSelectionPreference == ETargetSelectionManualPreference.None)
				{
					isLastInput = true;
					lastInput = (UsesRecordedSkillDirection(aliveData) ? EntityManager.GetPlayer(aliveData.playerId).GetEntity<PlayerEntity>().data.playerMoveAxis : EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.playerMoveAxis);
				}
				return tempSearchTargets.get_Item(0);
			}
		}
		isLastInput = false;
		tempSearchTargets.Clear();
		tempCollisionTargets2nd.Clear();
		List<CollisionInfo> list2 = CollisionManager.SphereOverlap(new SphereRaycast
		{
			center = aliveData.transform.position,
			radius = range
		}, new CollisionFilter
		{
			campMask = targetCampType,
			typeFilter = num
		}, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
		for (int k = 0; k < list2.Count; k++)
		{
			tempCollisionTargets2nd.Add(list2.get_Item(k).entity);
		}
		for (int l = 0; l < tempCollisionTargets2nd.Count; l++)
		{
			Entity entity2 = tempCollisionTargets2nd.get_Item(l).entity;
			AliveData aliveData3 = entity2.data as AliveData;
			if (entity2.data.entityType != EEntityType.Throwable && entity2.data.entityType != EEntityType.Bullet && aliveData3.aliveState == EEntityAliveState.Alive && aliveData3.entityId != aliveData.entityId && aliveData3.banishProperty.canBeSelected && (((int)((uint)(1 << (int)aliveData3.campType) & (uint)targetCampType) > 0) | flag))
			{
				tempSearchTargets.Add(tempCollisionTargets2nd.get_Item(l));
			}
		}
		circleCollisionSortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
		circleCollisionSortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
		circleCollisionSortComparer.lockPriority = lockPriority;
		circleCollisionSortComparer.aliveData = aliveData;
		circleCollisionSortComparer.lockTargetSortTypes = lockTargetSortTypes;
		tempSearchTargets.Sort(circleCollisionSortComparer);
		_ = tempSearchTargets.Count;
		_ = 0;
		if (tempSearchTargets.Count <= 0)
		{
			if (!IsExcludedSearchTarget(aliveData.lockTarget, args))
			{
				return aliveData.lockTarget;
			}
			return null;
		}
		return tempSearchTargets.get_Item(0);
	}

	private static ETargetSelectionManualPreference GetEffectiveTargetSelectionPreference(ETargetSelectionManualPreference preference, AliveData aliveData)
	{
		if (preference == ETargetSelectionManualPreference.MovementDirection && GetSkillDirectionInput(aliveData) == Vector2.zero)
		{
			return ETargetSelectionManualPreference.None;
		}
		return preference;
	}

	private static MyVector2 GetTargetSelectionSortDirection(ETargetSelectionManualPreference preference, MyVector2 dir, AliveData aliveData)
	{
		if (preference == ETargetSelectionManualPreference.CameraDirection)
		{
			return GetSkillDirectionCameraForward(aliveData);
		}
		return dir;
	}

	private static void SortBattleSectorTargets(AliveData aliveData, RequestSearchArgs args, MyVector2 dir, ETargetSelectionManualPreference preference, float searchRange, bool checkAngle, List<int> lockPriority, Vector3 position)
	{
		if (preference == ETargetSelectionManualPreference.None)
		{
			sectorCollisionSortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
			sectorCollisionSortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
			sectorCollisionSortComparer.checkAngle = checkAngle;
			sectorCollisionSortComparer.checkAngleApproximate = 30f;
			sectorCollisionSortComparer.dir = dir;
			sectorCollisionSortComparer.lockPriority = lockPriority;
			sectorCollisionSortComparer.position = position;
			tempSearchTargets.Sort(sectorCollisionSortComparer);
			return;
		}
		float distanceWeight = 0f;
		float directionWeight = 0f;
		float stickyWeight = 0f;
		bool useSticky = false;
		switch (preference)
		{
		case ETargetSelectionManualPreference.MovementDirection:
			distanceWeight = BattleConfigManager.Data.movementPreferenceDistanceWeight;
			directionWeight = BattleConfigManager.Data.movementPreferenceDirectionWeight;
			break;
		case ETargetSelectionManualPreference.CameraDirection:
			distanceWeight = BattleConfigManager.Data.cameraPreferenceDistanceWeight;
			directionWeight = BattleConfigManager.Data.cameraPreferenceDirectionWeight;
			break;
		case ETargetSelectionManualPreference.Distance:
			distanceWeight = BattleConfigManager.Data.distancePreferenceDistanceWeight;
			directionWeight = BattleConfigManager.Data.distancePreferenceDirectionWeight;
			stickyWeight = BattleConfigManager.Data.distancePreferenceStickyWeight;
			useSticky = true;
			break;
		}
		playerTargetSelectionPreferenceSortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
		playerTargetSelectionPreferenceSortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
		playerTargetSelectionPreferenceSortComparer.lockPriority = lockPriority;
		playerTargetSelectionPreferenceSortComparer.aliveData = aliveData;
		playerTargetSelectionPreferenceSortComparer.direction = dir;
		playerTargetSelectionPreferenceSortComparer.searchRange = searchRange;
		playerTargetSelectionPreferenceSortComparer.distanceWeight = distanceWeight;
		playerTargetSelectionPreferenceSortComparer.directionWeight = directionWeight;
		playerTargetSelectionPreferenceSortComparer.stickyWeight = stickyWeight;
		playerTargetSelectionPreferenceSortComparer.useSticky = useSticky;
		tempSearchTargets.Sort(playerTargetSelectionPreferenceSortComparer);
		if (Macro.displayPlayerTargetSelectionDebugLog && tempSearchTargets.Count > 0)
		{
			LogPlayerTargetSelectionPreference(preference, aliveData, tempSearchTargets.get_Item(0), dir, searchRange, distanceWeight, directionWeight, stickyWeight, useSticky);
		}
	}

	private static EntityHandle GetTargetInBigWorldAttackRange(AliveData aliveData, RequestSearchArgs args, MyVector2 dir)
	{
		ETargetType targetType = args.targetType;
		List<int> worldLockPriority = args.worldLockPriority;
		MyFloat worldRange = args.worldRange;
		MyFloat worldAngle = args.worldAngle;
		ECampTypeFilter targetCampType = GetTargetCampType(aliveData.campType, targetType);
		bool flag = targetType == ETargetType.Any;
		Vector3 position = aliveData.transform.position;
		long num = 2305843043256233294L;
		if (worldLockPriority != null && worldLockPriority.Count > 0)
		{
			num = 0L;
			foreach (int item in worldLockPriority)
			{
				num |= 1L << item;
			}
			tempSearchTargets.Clear();
			tempCollisionTargets3rd.Clear();
			if (args.excludePet)
			{
				num &= -2049;
			}
			Vector3 position2 = aliveData.transform.position;
			Quaternion rotation = aliveData.transform.rotation;
			List<CollisionInfo> list = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = worldRange * 1.5f,
				dir = dir.ToVector3XZ(),
				topPos = position2 + rotation * new Vector3(0f, worldRange * 1.5f, 0f),
				botPos = position2 - rotation * new Vector3(0f, worldRange * 1.5f, 0f),
				angle = worldAngle,
				rot = rotation
			}, new CollisionFilter
			{
				campMask = targetCampType,
				typeFilter = num
			}, null, draw: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				tempCollisionTargets3rd.Add(list.get_Item(i).entity);
			}
			for (int j = 0; j < tempCollisionTargets3rd.Count; j++)
			{
				Entity entity = tempCollisionTargets3rd.get_Item(j).entity;
				AliveData aliveData2 = entity.data as AliveData;
				if (entity.data.entityType != EEntityType.Throwable && entity.data.entityType != EEntityType.Bullet && aliveData2.aliveState == EEntityAliveState.Alive && aliveData2.entityId != aliveData.entityId && aliveData2.banishProperty.canBeSelected && (((int)((uint)(1 << (int)aliveData2.campType) & (uint)targetCampType) > 0) | flag))
				{
					tempSearchTargets.Add(tempCollisionTargets3rd.get_Item(j));
				}
			}
			sectorCollisionSortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
			sectorCollisionSortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
			sectorCollisionSortComparer.checkAngle = false;
			sectorCollisionSortComparer.checkAngleApproximate = 30f;
			sectorCollisionSortComparer.dir = dir;
			sectorCollisionSortComparer.lockPriority = worldLockPriority;
			sectorCollisionSortComparer.position = position;
			tempSearchTargets.Sort(sectorCollisionSortComparer);
			if (tempSearchTargets.Count > 0)
			{
				return tempSearchTargets.get_Item(0);
			}
			tempSearchTargets.Clear();
			tempCollisionTargets4th.Clear();
			List<CollisionInfo> list2 = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = worldRange,
				dir = dir.ToVector3XZ(),
				topPos = position2 + rotation * new Vector3(0f, worldRange, 0f),
				botPos = position2 - rotation * new Vector3(0f, worldRange, 0f),
				angle = worldAngle,
				rot = rotation
			}, new CollisionFilter
			{
				campMask = targetCampType,
				typeFilter = num
			}, null, draw: false);
			for (int k = 0; k < list2.Count; k++)
			{
				tempCollisionTargets4th.Add(list2.get_Item(k).entity);
			}
			for (int l = 0; l < tempCollisionTargets4th.Count; l++)
			{
				Entity entity2 = tempCollisionTargets4th.get_Item(l).entity;
				AliveData aliveData3 = entity2.data as AliveData;
				if (entity2.data.entityType != EEntityType.Throwable && entity2.data.entityType != EEntityType.Bullet && aliveData3.aliveState == EEntityAliveState.Alive && aliveData3.entityId != aliveData.entityId && aliveData3.banishProperty.canBeSelected && (((int)((uint)(1 << (int)aliveData3.campType) & (uint)targetCampType) > 0) | flag))
				{
					tempSearchTargets.Add(tempCollisionTargets4th.get_Item(l));
				}
			}
			bigWorldSectorCollisionSortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
			bigWorldSectorCollisionSortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
			bigWorldSectorCollisionSortComparer.worldLockAngle = worldAngle;
			bigWorldSectorCollisionSortComparer.worldLockRange = worldRange;
			bigWorldSectorCollisionSortComparer.position = position;
			bigWorldSectorCollisionSortComparer.dir = dir;
			bigWorldSectorCollisionSortComparer.lockPriority = worldLockPriority;
			tempSearchTargets.Sort(bigWorldSectorCollisionSortComparer);
			_ = tempSearchTargets.Count;
			_ = 0;
			if (tempSearchTargets.Count <= 0)
			{
				if (!IsExcludedSearchTarget(aliveData.lockTarget, args))
				{
					return aliveData.lockTarget;
				}
				return null;
			}
			return tempSearchTargets.get_Item(0);
		}
		return null;
	}

	public static EntityHandle GetTargetAnglePriority(AliveData aliveData, RequestSearchArgs args, MyVector2 dir)
	{
		ETargetType targetType = args.targetType;
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(aliveData.entityId);
		_ = aliveEntity.entity;
		MyFloat myFloat = (BattleManager.IsInBattle(aliveEntity) ? args.range : args.worldRange);
		MyFloat myFloat2 = (BattleManager.IsInBattle(aliveEntity) ? args.lockRangeAngle : args.worldLockRangeAngle);
		MyFloat myFloat3 = (BattleManager.IsInBattle(aliveEntity) ? args.alertRange : (args.worldRange * 1.5f));
		MyFloat myFloat4 = (BattleManager.IsInBattle(aliveEntity) ? args.angle : args.worldAngle);
		List<int> lockPriority = args.lockPriority;
		ECampTypeFilter targetCampType = GetTargetCampType(aliveData.campType, targetType);
		Vector3 position = aliveData.transform.position;
		tempCollisionTargets.Clear();
		tempSearchTargets.Clear();
		PlayerEntity playerEntity = EntityManager.GetPlayer(aliveData.playerId).entity as PlayerEntity;
		if (playerEntity?.data.lookAtLockTarget != null && !IsExcludedSearchTarget(playerEntity.data.lookAtLockTarget, args))
		{
			return playerEntity.data.lookAtLockTarget;
		}
		long num = 2305843043256233294L;
		if (lockPriority != null && lockPriority.Count > 0)
		{
			num = 0L;
			foreach (int item in lockPriority)
			{
				num |= 1L << item;
			}
		}
		if (args.excludePet)
		{
			num &= -2049;
		}
		Vector3 position2 = aliveData.transform.position;
		Quaternion rotation = aliveData.transform.rotation;
		List<CollisionInfo> list = CollisionManager.SectorOverlap(new SectorRaycastInfo
		{
			radius = myFloat,
			dir = dir.ToVector3XZ(),
			topPos = position2 + rotation * new Vector3(0f, myFloat, 0f),
			botPos = position2 - rotation * new Vector3(0f, myFloat, 0f),
			angle = myFloat2,
			rot = rotation
		}, new CollisionFilter
		{
			campMask = targetCampType,
			typeFilter = num
		}, null, draw: false, onlyCheckCharacter: true);
		for (int i = 0; i < list.Count; i++)
		{
			tempCollisionTargets.Add(list.get_Item(i).entity);
		}
		float num2 = 2.1474836E+09f;
		EntityHandle entityHandle = null;
		AliveEntity aliveEntity2 = null;
		for (int j = 0; j < tempCollisionTargets.Count; j++)
		{
			AliveEntity aliveEntity3 = tempCollisionTargets.get_Item(j).entity as AliveEntity;
			AliveData data = aliveEntity3.data;
			if (aliveEntity3.data.entityType != EEntityType.Throwable && aliveEntity3.data.entityType != EEntityType.Bullet && data.aliveState == EEntityAliveState.Alive && data.entityId != aliveData.entityId && data.banishProperty.canBeSelected)
			{
				float lockAngle = GetLockAngle(position, aliveEntity3.transform.position, dir);
				if (lockAngle < num2)
				{
					num2 = lockAngle;
					entityHandle = tempCollisionTargets.get_Item(j);
					aliveEntity2 = aliveEntity3;
				}
			}
		}
		if (entityHandle == null)
		{
			return null;
		}
		tempCollisionTargets.Clear();
		Vector3 dir2 = aliveEntity2.transform.position - position;
		List<CollisionInfo> list2 = CollisionManager.SectorOverlap(new SectorRaycastInfo
		{
			radius = myFloat3,
			dir = dir2,
			topPos = position2 + rotation * new Vector3(0f, myFloat3, 0f),
			botPos = position2 - rotation * new Vector3(0f, myFloat3, 0f),
			angle = myFloat4,
			rot = rotation
		}, new CollisionFilter
		{
			campMask = targetCampType,
			typeFilter = num
		}, null, draw: false, onlyCheckCharacter: true);
		for (int k = 0; k < list2.Count; k++)
		{
			tempCollisionTargets.Add(list2.get_Item(k).entity);
		}
		tempSearchTargets.Clear();
		for (int l = 0; l < tempCollisionTargets.Count; l++)
		{
			AliveEntity aliveEntity4 = tempCollisionTargets.get_Item(l).entity as AliveEntity;
			AliveData data2 = aliveEntity4.data;
			if (aliveEntity4.data.entityType != EEntityType.Throwable && aliveEntity4.data.entityType != EEntityType.Bullet && data2.aliveState == EEntityAliveState.Alive && data2.entityId != aliveData.entityId && data2.banishProperty.canBeSelected)
			{
				tempSearchTargets.Add(tempCollisionTargets.get_Item(l));
			}
		}
		if (tempSearchTargets.Count == 0)
		{
			return entityHandle;
		}
		distanceOnlySortComparer.lowerPriorityIfSelected = args.lowerPriorityIfSelected;
		distanceOnlySortComparer.selectionCountByEntityId = args.selectionCountByEntityId;
		distanceOnlySortComparer.position = position;
		tempSearchTargets.Sort(distanceOnlySortComparer);
		return tempSearchTargets.get_Item(0);
	}

	private static float GetPlayerTargetSelectionScore(EntityHandle target, AliveData aliveData, MyVector2 direction, float searchRange, float distanceWeight, float directionWeight, float stickyWeight, bool useSticky)
	{
		Vector3 position = target.GetEntity<AliveEntity>().data.transform.position;
		float playerTargetSelectionDistanceFactor = GetPlayerTargetSelectionDistanceFactor(aliveData.transform.position, position, searchRange);
		float playerTargetSelectionDirectionFactor = GetPlayerTargetSelectionDirectionFactor(aliveData.transform.position, position, direction);
		float num = ((useSticky && target == aliveData.lockTarget) ? 1f : 0f);
		return distanceWeight * playerTargetSelectionDistanceFactor + directionWeight * playerTargetSelectionDirectionFactor + stickyWeight * num;
	}

	private static void LogPlayerTargetSelectionPreference(ETargetSelectionManualPreference preference, AliveData aliveData, EntityHandle selectedTarget, MyVector2 direction, float searchRange, float distanceWeight, float directionWeight, float stickyWeight, bool useSticky)
	{
		AliveData aliveData2 = selectedTarget?.GetEntity<AliveEntity>()?.data;
		Vector3 position = aliveData.transform.position;
		float num = ((aliveData2 != null) ? GetHorizontalDistance(position, aliveData2.transform.position) : 0f);
		float num2 = ((aliveData2 != null) ? GetPlayerTargetSelectionAngle(position, aliveData2.transform.position, direction) : 0f);
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.AppendFormat("[玩家目标选择调试] 方案:{0} 玩家Id:{1} 搜索范围:{2:F2} 方向:({3:F2},{4:F2}) 权重(dist:{5:F2},dir:{6:F2},sticky:{7:F2}) 候选数:{8} 选中:{9}(id:{10})", GetTargetSelectionPreferenceName(preference), aliveData.entityId, searchRange, (float)direction.x, (float)direction.y, distanceWeight, directionWeight, stickyWeight, tempSearchTargets.Count, GetPlayerTargetSelectionDebugName(aliveData2), aliveData2?.entityId ?? 0);
		for (int i = 0; i < tempSearchTargets.Count; i++)
		{
			EntityHandle entityHandle = tempSearchTargets.get_Item(i);
			AliveData data = entityHandle.GetEntity<AliveEntity>().data;
			if (data != null)
			{
				Vector3 position2 = data.transform.position;
				float horizontalDistance = GetHorizontalDistance(position, position2);
				float playerTargetSelectionAngle = GetPlayerTargetSelectionAngle(position, position2, direction);
				float playerTargetSelectionDistanceFactor = GetPlayerTargetSelectionDistanceFactor(position, position2, searchRange);
				float playerTargetSelectionDirectionFactor = GetPlayerTargetSelectionDirectionFactor(position, position2, direction);
				float num3 = ((useSticky && entityHandle == aliveData.lockTarget) ? 1f : 0f);
				float num4 = distanceWeight * playerTargetSelectionDistanceFactor + directionWeight * playerTargetSelectionDirectionFactor + stickyWeight * num3;
				stringBuilder.AppendFormat("\n  {0}. {1}{2}(id:{3}) dist:{4:F2} distDiff:{5:F2} angle:{6:F2} angleDiff:{7:F2} Fdist:{8:F3} Fdir:{9:F3} Fsticky:{10:F1} Score:{11:F3}", i + 1, (entityHandle == selectedTarget) ? "[选中]" : string.Empty, GetPlayerTargetSelectionDebugName(data), data.entityId, horizontalDistance, horizontalDistance - num, playerTargetSelectionAngle, playerTargetSelectionAngle - num2, playerTargetSelectionDistanceFactor, playerTargetSelectionDirectionFactor, num3, num4);
			}
		}
	}

	private static string GetPlayerTargetSelectionDebugName(AliveData data)
	{
		if (data == null)
		{
			return "null";
		}
		if (!string.IsNullOrEmpty(data.configName))
		{
			return data.configName;
		}
		if (data.transform?.gameObject != null && !string.IsNullOrEmpty(data.transform.gameObject.name))
		{
			return data.transform.gameObject.name;
		}
		return data.entityType.ToString();
	}

	private static string GetTargetSelectionPreferenceName(ETargetSelectionManualPreference preference)
	{
		return preference switch
		{
			ETargetSelectionManualPreference.MovementDirection => "移动方向优先", 
			ETargetSelectionManualPreference.CameraDirection => "相机朝向优先", 
			ETargetSelectionManualPreference.Distance => "距离优先", 
			_ => preference.ToString(), 
		};
	}

	private static float GetPlayerTargetSelectionDistanceFactor(Vector3 position, Vector3 targetPosition, float searchRange)
	{
		if (searchRange <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(1f - GetHorizontalDistance(position, targetPosition) / searchRange);
	}

	private static float GetPlayerTargetSelectionAngle(Vector3 position, Vector3 targetPosition, MyVector2 direction)
	{
		Vector2 vector = direction;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			return 180f;
		}
		Vector3 vector2 = targetPosition - position;
		Vector2 to = new Vector2(vector2.x, vector2.z);
		if (to.sqrMagnitude <= 0.0001f)
		{
			return 0f;
		}
		return Vector2.Angle(vector, to);
	}

	private static float GetPlayerTargetSelectionDirectionFactor(Vector3 position, Vector3 targetPosition, MyVector2 direction)
	{
		return Mathf.Clamp01(1f - GetPlayerTargetSelectionAngle(position, targetPosition, direction) / 180f);
	}

	private static float GetHorizontalDistance(Vector3 position, Vector3 targetPosition)
	{
		float num = targetPosition.x - position.x;
		float num2 = targetPosition.z - position.z;
		return Mathf.Sqrt(num * num + num2 * num2);
	}

	private static float GetLockAngle(Vector3 a, Vector3 b, MyVector2 dir)
	{
		Vector3 vector = b - a;
		return Vector2.Angle(new MyVector2(vector.x, vector.z), dir);
	}

	private static int GetLockPriority(List<int> lockPriority, EntityHandle entity)
	{
		for (int i = 0; i < lockPriority?.Count; i++)
		{
			int num = lockPriority.get_Item(i);
			if (entity.GetEntity<AliveEntity>().data.entityType == (EEntityType)num)
			{
				return i;
			}
		}
		return 0;
	}

	public static EntityHandle GetPinchLookAtTarget(EntityHandle lookAtTarget, AliveEntity watcher, bool right, bool focus)
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		float num = 9999f;
		EntityHandle result = null;
		for (int i = 0; i < allMonsters.Count; i++)
		{
			MonsterEntity monsterEntity = allMonsters.get_Item(i).entity as MonsterEntity;
			AliveData data = monsterEntity.data;
			if (data.aliveState != EEntityAliveState.Alive || !data.banishProperty.canBeSelected || monsterEntity.GetMonsterScene() != EEntityScene.Battle)
			{
				continue;
			}
			if (lookAtTarget != null)
			{
				if (data.entityId == lookAtTarget.entity.data.entityId)
				{
					continue;
				}
				Vector3 normalized = (lookAtTarget.entity.transform.position - watcher.transform.position).normalized;
				Vector3 normalized2 = (monsterEntity.transform.position - watcher.transform.position).normalized;
				int num2 = (right ? 1 : (-1));
				Vector3 rhs = Vector3.Cross(normalized, normalized2);
				if ((Vector3.Dot(lookAtTarget.entity.transform.up, rhs) * (float)num2 < 0f) & focus)
				{
					continue;
				}
			}
			MyFloat myFloat = MyVector3.Distance(monsterEntity.transform.position, watcher.transform.position);
			if (!(myFloat > BattleConfigManager.Data.lookAtCameraCircularRadius) && myFloat < num)
			{
				num = myFloat;
				result = allMonsters.get_Item(i);
			}
		}
		return result;
	}

	public static EntityHandle GetLookAtTarget(EntityHandle watcher, bool inBattle = false)
	{
		if (watcher == null)
		{
			return null;
		}
		Vector3 mainCameraForward = CameraManager.mainCamera.transform.forward;
		GetLookAtInRange(dir: new Vector2(mainCameraForward.x, mainCameraForward.z), aliveData: watcher.GetEntity<AliveEntity>().data, range: BattleConfigManager.Data.lookAtCameraCircularRadius, alertRange: BattleConfigManager.Data.lookAtCameraSectorRadius, narrowAngle: BattleConfigManager.Data.lookAtCameraSectorNarrowAngel, angle: BattleConfigManager.Data.lookAtCameraSectorAngel, inBattle: inBattle);
		List<EntityHandle> list = tempSearchTargets;
		Vector3 watcherPosition = watcher.GetEntity<AliveEntity>().data.transform.position;
		list.Sort((EntityHandle a, EntityHandle b) =>
		{
			int num = 0;
			int num2 = (a.GetEntity<AliveEntity>().data as MonsterData)?.config.enemyType ?? 0;
			int value = (b.GetEntity<AliveEntity>().data as MonsterData)?.config.enemyType ?? 0;
			num += num2.CompareTo(value) * 2;
			if (num != 0)
			{
				return num;
			}
			float lookAtTargetSelectionScore = GetLookAtTargetSelectionScore(a, watcherPosition, mainCameraForward);
			num = GetLookAtTargetSelectionScore(b, watcherPosition, mainCameraForward).CompareTo(lookAtTargetSelectionScore);
			if (num != 0)
			{
				return num;
			}
			float sqrMagnitude = (a.GetEntity<AliveEntity>().data.transform.position - watcherPosition).sqrMagnitude;
			float sqrMagnitude2 = (b.GetEntity<AliveEntity>().data.transform.position - watcherPosition).sqrMagnitude;
			return sqrMagnitude.CompareTo(sqrMagnitude2);
		});
		if (list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0);
	}

	public static float GetLookAtLockDistanceFactor(EntityHandle target)
	{
		return GetLookAtLockDistanceFactor(target?.GetEntity<AliveEntity>());
	}

	public static float GetLookAtLockDistanceFactor(AliveEntity target)
	{
		return GetLookAtInBattleMonsterType(target) switch
		{
			EMonsterType.BOSS => BattleConfigManager.Data.lookAtCameraBossLockDistanceFactor, 
			EMonsterType.Elite => BattleConfigManager.Data.lookAtCameraEliteLockDistanceFactor, 
			_ => 1f, 
		};
	}

	private static EMonsterType GetLookAtInBattleMonsterType(AliveEntity target, int ownerDepth = 4)
	{
		if (target == null)
		{
			return EMonsterType.NONE;
		}
		if (target is MonsterEntity monsterEntity)
		{
			if (!monsterEntity.IsInBattle)
			{
				return EMonsterType.NONE;
			}
			return monsterEntity.data.monsterType;
		}
		if (target is ItemEntity itemEntity && ownerDepth > 0)
		{
			return GetLookAtInBattleMonsterType((itemEntity.data.GetOwner() ?? itemEntity.data.owner)?.GetEntity<AliveEntity>(), ownerDepth - 1);
		}
		return EMonsterType.NONE;
	}

	private static float GetLookAtTargetSelectionScore(EntityHandle target, Vector3 watcherPosition, Vector3 cameraForward)
	{
		Vector3 position = target.GetEntity<AliveEntity>().data.transform.position;
		float lookAtTargetSelectionDistanceFactor = GetLookAtTargetSelectionDistanceFactor(watcherPosition, position);
		float lookAtTargetSelectionCameraFactor = GetLookAtTargetSelectionCameraFactor(watcherPosition, position, cameraForward);
		return BattleConfigManager.Data.lookAtCameraTargetSelectionDistanceWeight * lookAtTargetSelectionDistanceFactor + BattleConfigManager.Data.lookAtCameraTargetSelectionCameraWeight * lookAtTargetSelectionCameraFactor;
	}

	private static float GetLookAtTargetSelectionDistanceFactor(Vector3 watcherPosition, Vector3 targetPosition)
	{
		float lookAtCameraMaxDistance = BattleConfigManager.Data.lookAtCameraMaxDistance;
		if (lookAtCameraMaxDistance <= 0f)
		{
			return 0f;
		}
		return Mathf.Clamp01(1f - Vector3.Distance(targetPosition, watcherPosition) / lookAtCameraMaxDistance);
	}

	private static float GetLookAtTargetSelectionCameraFactor(Vector3 watcherPosition, Vector3 targetPosition, Vector3 cameraForward)
	{
		if (cameraForward.sqrMagnitude <= 0.0001f)
		{
			return 0f;
		}
		Vector3 vector = targetPosition - watcherPosition;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			return 1f;
		}
		return Mathf.Clamp01(Vector3.Dot(cameraForward.normalized, vector.normalized));
	}

	public static void GetLookAtInRange(AliveData aliveData, float range, float alertRange, float narrowAngle, float angle, Vector2 dir, bool inBattle = false)
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		tempSearchTargets.Clear();
		List<EntityHandle> allItems = EntityManager.GetAllItems();
		allMonsters = FilterLookAtCameraRangeTargets(aliveData, allMonsters);
		allItems = FilterLookAtCameraRangeTargets(aliveData, allItems);
		if (narrowAngle > 0f)
		{
			CollectLookAtSectorTargets(aliveData, allMonsters, allItems, alertRange, narrowAngle, dir, inBattle);
			if (tempSearchTargets.Count > 0)
			{
				return;
			}
		}
		CollectLookAtSectorTargets(aliveData, allMonsters, allItems, alertRange, angle, dir, inBattle);
		if (tempSearchTargets.Count <= 0)
		{
			CollectLookAtCircleTargets(aliveData, allMonsters, allItems, range, inBattle);
		}
	}

	private static List<EntityHandle> FilterLookAtCameraRangeTargets(AliveData aliveData, List<EntityHandle> targetHandles)
	{
		List<EntityHandle> list = new List<EntityHandle>(targetHandles.Count);
		for (int i = 0; i < targetHandles.Count; i++)
		{
			AliveEntity entity = targetHandles.get_Item(i).GetEntity<AliveEntity>();
			if (entity != null && entity.IsValid() && (IsLookAtTargetInBattle(targetHandles.get_Item(i), entity) || (IsLookAtTargetInCameraRange(entity) && IsLookAtPitchAngleInRange(entity))))
			{
				list.Add(targetHandles.get_Item(i));
			}
		}
		return list;
	}

	private static bool IsLookAtPitchAngleInRange(AliveEntity entity)
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return true;
		}
		Vector3 selectEntityViewPosition = GetSelectEntityViewPosition(entity);
		Vector3 position = mainCamera.transform.position;
		Vector3 vector = selectEntityViewPosition - position;
		float magnitude = new Vector2(vector.x, vector.z).magnitude;
		float num = Mathf.Atan2(vector.y, magnitude) * 57.29578f;
		if (num <= BattleConfigManager.Data.lookAtCameraMaxUpAngle)
		{
			return 0f - num <= BattleConfigManager.Data.lookAtCameraMaxDownAngle;
		}
		return false;
	}

	private static bool IsLookAtTargetInBattle(EntityHandle targetHandle, AliveEntity targetEntity)
	{
		if (targetEntity is MonsterEntity monsterEntity)
		{
			return monsterEntity.IsInBattle;
		}
		if (targetEntity is ItemEntity itemEntity)
		{
			return BattleManager.IsInBattle(itemEntity.BindHandle);
		}
		return BattleManager.IsInBattle(targetHandle);
	}

	private static bool IsLookAtTargetInCameraRange(AliveEntity entity)
	{
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return true;
		}
		Vector3 vector = mainCamera.WorldToViewportPoint(GetSelectEntityViewPosition(entity));
		if (vector.z > 0f && vector.x >= 0f && vector.x <= 1f && vector.y >= 0f)
		{
			return vector.y <= 1f;
		}
		return false;
	}

	private static Vector3 GetSelectEntityViewPosition(AliveEntity entity)
	{
		Vector3 result = entity.data.transform.position + 0.8f * Vector3.up;
		Collider collider = (entity.model as ICollider)?.GetCollider(0);
		if ((bool)collider && collider.enabled)
		{
			result = collider.bounds.center;
		}
		return result;
	}

	private static void CollectLookAtSectorTargets(AliveData aliveData, List<EntityHandle> monsterEntities, List<EntityHandle> itemEntity, float alertRange, float angle, Vector2 dir, bool inBattle)
	{
		Vector2 vector = aliveData.transform.position.ToVector2XZ();
		Vector2 vector2 = Vector2.zero;
		for (int i = 0; i < monsterEntities.Count; i++)
		{
			MonsterEntity entity = monsterEntities.get_Item(i).GetEntity<MonsterEntity>();
			if (!entity.IsValid())
			{
				continue;
			}
			AliveData data = entity.data;
			if (!data.active || data.aliveState != EEntityAliveState.Alive || !data.banishProperty.canBeSelected || !IsEnemy(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.campType, data.campType))
			{
				continue;
			}
			List<string> beHitPoint = entity.data.unitConfig.GetBeHitPoint();
			if (beHitPoint.Count > 0)
			{
				float num = float.MaxValue;
				for (int j = 0; j < beHitPoint.Count; j++)
				{
					Transform transform = entity.model.GetTransform(beHitPoint.get_Item(j));
					if (transform != null)
					{
						Vector2 vector3 = transform.position.ToVector2XZ();
						float num2 = Vector2.SqrMagnitude(vector3 - vector);
						if (num2 < num)
						{
							vector2 = vector3;
							num = num2;
						}
					}
				}
			}
			else
			{
				vector2 = entity.transform.position.ToVector2XZ();
			}
			Vector2 normalized = (vector2 - vector).normalized;
			float num3 = Vector3.Distance(vector2, vector);
			float num4 = alertRange * GetLookAtLockDistanceFactor(entity);
			if (Vector2.Angle(normalized, dir) <= angle / 2f && num3 <= num4)
			{
				tempSearchTargets.Add(monsterEntities.get_Item(i));
			}
		}
		for (int k = 0; k < itemEntity.Count; k++)
		{
			AliveEntity entity2 = itemEntity.get_Item(k).GetEntity<AliveEntity>();
			if (!entity2.IsValid())
			{
				continue;
			}
			AliveData data2 = entity2.data;
			if (data2.aliveState == EEntityAliveState.Alive && data2.banishProperty.canBeSelected && IsEnemy(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.campType, data2.campType))
			{
				vector2 = entity2.transform.position.ToVector2XZ();
				Vector2 normalized2 = (vector2 - vector).normalized;
				float num5 = Vector3.Distance(vector2, vector);
				float num6 = alertRange * GetLookAtLockDistanceFactor(entity2);
				if (Vector2.Angle(normalized2, dir) <= angle / 2f && num5 <= num6)
				{
					tempSearchTargets.Add(itemEntity.get_Item(k));
				}
			}
		}
	}

	private static void CollectLookAtCircleTargets(AliveData aliveData, List<EntityHandle> monsterEntities, List<EntityHandle> itemEntity, float range, bool inBattle)
	{
		for (int i = 0; i < monsterEntities.Count; i++)
		{
			MonsterEntity monsterEntity = monsterEntities.get_Item(i).entity as MonsterEntity;
			AliveData data = monsterEntity.data;
			if (data.active && data.aliveState == EEntityAliveState.Alive && data.banishProperty.canBeSelected && IsEnemy(EntityManager.ControllingEntity.entity.data.campType, data.campType) && Vector3.Distance(monsterEntity.transform.position, aliveData.transform.position) <= range)
			{
				tempSearchTargets.Add(monsterEntities.get_Item(i));
			}
		}
		for (int j = 0; j < itemEntity.Count; j++)
		{
			AliveEntity entity = itemEntity.get_Item(j).GetEntity<AliveEntity>();
			AliveData data2 = entity.data;
			if (data2.aliveState == EEntityAliveState.Alive && data2.banishProperty.canBeSelected && IsEnemy(EntityManager.ControllingEntity.entity.data.campType, data2.campType) && Vector3.Distance(entity.transform.position, aliveData.transform.position) <= range)
			{
				tempSearchTargets.Add(itemEntity.get_Item(j));
			}
		}
	}

	public static bool CheckTargetIsInLookAtRange(EntityHandle watcher, EntityHandle target, float range, float alertRange, float angle, Vector2 dir, bool isInBattle = false)
	{
		if (watcher == null || target == null)
		{
			return false;
		}
		AliveEntity entity = target.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = watcher.entity.data.transform.position.ToVector2XZ();
		if (entity is MonsterEntity monsterEntity)
		{
			if (!monsterEntity.data.banishProperty.canBeSelected)
			{
				return false;
			}
			if (!IsEnemy(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.campType, monsterEntity.data.campType))
			{
				return false;
			}
			if (isInBattle && monsterEntity.GetMonsterScene() != EEntityScene.Battle)
			{
				return false;
			}
			List<string> beHitPoint = monsterEntity.data.unitConfig.GetBeHitPoint();
			if (beHitPoint.Count > 0)
			{
				float num = float.MaxValue;
				for (int i = 0; i < beHitPoint.Count; i++)
				{
					Transform transform = monsterEntity.model.GetTransform(beHitPoint.get_Item(i));
					if (transform != null)
					{
						Vector2 vector3 = transform.position.ToVector2XZ();
						float num2 = Vector2.SqrMagnitude(vector3 - vector2);
						if (num2 < num)
						{
							vector = vector3;
							num = num2;
						}
					}
				}
			}
			else
			{
				vector = monsterEntity.transform.position.ToVector2XZ();
			}
			Vector2 normalized = (vector - vector2).normalized;
			float num3 = Vector3.Distance(vector, vector2);
			if (Vector2.Angle(normalized, dir) <= angle / 2f)
			{
				return num3 <= alertRange;
			}
			return false;
		}
		if (entity is ItemEntity itemEntity)
		{
			if (!itemEntity.data.banishProperty.canBeSelected)
			{
				return false;
			}
			if (!IsEnemy(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.campType, itemEntity.data.campType))
			{
				return false;
			}
			if (isInBattle && !BattleManager.IsInBattle(itemEntity.BindHandle))
			{
				return false;
			}
			vector = itemEntity.transform.position.ToVector2XZ();
			Vector2 normalized2 = (vector - vector2).normalized;
			float num4 = Vector3.Distance(vector, vector2);
			if (Vector2.Angle(normalized2, dir) <= angle / 2f)
			{
				return num4 <= alertRange;
			}
			return false;
		}
		return false;
	}

	public static void GetPreBreakTarget(AliveData aliveData, GetSkillLockDirection2Args skillLockDirectionArgs, ETargetType targetCampType)
	{
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle item in allMonsters)
		{
			MonsterData data = item.GetEntity<MonsterEntity>().data;
			if (data.aliveState == EEntityAliveState.Alive && data.config.isCanBreak && !data.controlProperty.inWeakState && (data.aliveProperty.forceBreak || data.IsCanJointStrike()))
			{
				if (data.monsterType == EMonsterType.BOSS)
				{
					skillLockDirectionArgs.status = SkillLockStatus.LockTarget;
					skillLockDirectionArgs.lockTarget = item;
					return;
				}
				list.Add(item);
			}
		}
		foreach (EntityHandle item2 in list)
		{
			if (aliveData.lockTarget == item2)
			{
				skillLockDirectionArgs.status = SkillLockStatus.LockTarget;
				skillLockDirectionArgs.lockTarget = item2;
				return;
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		EntityHandle lockTarget = list.get_Item(0);
		float num = Vector3.Distance(list.get_Item(0).entity.transform.position, aliveData.transform.position);
		for (int i = 1; i < list.Count; i++)
		{
			float num2 = Vector3.Distance(list.get_Item(i).entity.transform.position, aliveData.transform.position);
			if (num > num2)
			{
				lockTarget = list.get_Item(i);
				num = num2;
			}
		}
		skillLockDirectionArgs.status = SkillLockStatus.LockTarget;
		skillLockDirectionArgs.lockTarget = lockTarget;
	}

	public static EntityHandle GetHasElementTarget(AliveData aliveData, ETargetType targetCampType, List<int> elementIDs, RequestSearchArgs args = null)
	{
		List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(GetTargetCampType(aliveData.campType, targetCampType));
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle item in allEntitiesByCampMask)
		{
			AliveData data = item.GetEntity<AliveEntity>().data;
			if (IsExcludedSearchTarget(item, args) || data.aliveState != EEntityAliveState.Alive || data.aliveProperty.hp <= 0f)
			{
				continue;
			}
			bool flag = true;
			foreach (int elementID in elementIDs)
			{
				if (data.elementProperty.existElements.Find((BaseElement i) => !i.free && i.config != null && i.elementConfigId == elementID) == null)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		elementTargetSortComparer.lowerPriorityIfSelected = args?.lowerPriorityIfSelected ?? false;
		elementTargetSortComparer.selectionCountByEntityId = args?.selectionCountByEntityId;
		elementTargetSortComparer.position = aliveData.transform.position;
		elementTargetSortComparer.currentLockTarget = aliveData.lockTarget;
		list.Sort(elementTargetSortComparer);
		return list.get_Item(0);
	}

	public static EntityHandle GetKiBoLockSearchTarget<T>(EntityHandle tEntity, List<T> aliveHandles) where T : EntityHandle
	{
		AliveEntity entity = tEntity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return null;
		}
		float num = 0f;
		if (tEntity.entity.data.entityType == EEntityType.KiBo && tEntity.entity is KiBoEntity)
		{
			num = (tEntity.entity.data as KiBoData).config.aimRange.get_Item(0);
		}
		else if (tEntity.entity.data.entityType == EEntityType.DefenseTower || tEntity.entity.data.entityType == EEntityType.BaseTower)
		{
			num = (tEntity.entity.data as TowerData).config.aimRange.get_Item(0);
		}
		AIProperty aiProperty = entity.data.aiProperty;
		if (!aiProperty.openElementChangeLock)
		{
			return null;
		}
		float compareValue = ((aiProperty.lockBattlePropertyPriority == EBattlePropertyPriority.Max) ? int.MinValue : int.MaxValue);
		EntityHandle result = null;
		foreach (T aliveHandle in aliveHandles)
		{
			KiBoVersusBaseEntity entity2 = aliveHandle.GetEntity<KiBoVersusBaseEntity>();
			if (entity2.data.aliveState == EEntityAliveState.Alive && entity2.data.elementProperty.HasTargetElementType(aiProperty.lockElementalType) && (int)((uint)(1 << entity2.config.kiboType) & (uint)aiProperty.lockKiBoType) > 0 && !(Vector3.Distance(entity.data.transform.position, entity2.data.transform.position) > num))
			{
				bool flag = false;
				if (aiProperty.lockBattlePropertyType == 10000)
				{
					flag = SetCompareValue(ref compareValue, entity2.data.aliveProperty.hp, aiProperty);
				}
				else if (aiProperty.lockBattlePropertyType == 10002)
				{
					float currentValue = entity2.data.aliveProperty.hp / entity2.data.aliveProperty.maxHp;
					flag = SetCompareValue(ref compareValue, currentValue, aiProperty);
				}
				else if (aiProperty.lockBattlePropertyType > 0)
				{
					float battlePropertyCurrentValue = entity2.data.aliveProperty.GetBattlePropertyCurrentValue(aiProperty.lockBattlePropertyType);
					flag = SetCompareValue(ref compareValue, battlePropertyCurrentValue, aiProperty);
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					result = aliveHandle;
				}
			}
		}
		return result;
	}

	public static bool IsTargetVaild(EntityHandle handle)
	{
		if (!(handle.entity.data is AliveData { entityType: var entityType } aliveData) || (entityType != EEntityType.Hero && entityType != EEntityType.Monster && entityType != EEntityType.Pet && entityType != EEntityType.KiBo && entityType != EEntityType.KiBoMonster && entityType != EEntityType.Item) || aliveData.aliveState != EEntityAliveState.Alive || aliveData.aliveProperty.hp <= 0f || !aliveData.banishProperty.canBeSelected || !aliveData.active)
		{
			return false;
		}
		return true;
	}

	public static EntityHandle GetInRangeTarget(AliveData aliveData, ETargetType targetCampType, ELockSelectTargetType lockSelectTargetType, float range, Vector3 offset, RequestSearchArgs args = null)
	{
		List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(GetTargetCampType(aliveData.campType, targetCampType));
		if (allEntitiesByCampMask.Count == 0)
		{
			return null;
		}
		Vector3 vector = aliveData.transform.position + aliveData.transform.rotation * offset;
		float num = range * range;
		if (lockSelectTargetType == ELockSelectTargetType.Random)
		{
			tempInRangeSelectEntities.Clear();
			foreach (EntityHandle item in allEntitiesByCampMask)
			{
				AliveData aliveData2 = item.entity.data as AliveData;
				if (IsTargetVaild(item) && !IsExcludedSearchTarget(item, args) && !(Vector3.SqrMagnitude(aliveData2.transform.position - vector) > num))
				{
					tempInRangeSelectEntities.Add(item);
				}
			}
			if (tempInRangeSelectEntities.Count == 0)
			{
				return null;
			}
			if (args != null && args.lowerPriorityIfSelected && args.selectionCountByEntityId != null)
			{
				int minCount = int.MaxValue;
				foreach (EntityHandle tempInRangeSelectEntity in tempInRangeSelectEntities)
				{
					int num2 = (args.selectionCountByEntityId.TryGetValue(tempInRangeSelectEntity.GetEntity<AliveEntity>().data.entityId, out var value) ? value : 0);
					if (num2 < minCount)
					{
						minCount = num2;
					}
				}
				tempInRangeSelectEntities.RemoveAll((EntityHandle h) => (args.selectionCountByEntityId.TryGetValue(h.GetEntity<AliveEntity>().data.entityId, out var value2) ? value2 : 0) != minCount);
			}
			return tempInRangeSelectEntities.get_Item(Random.Range(0, tempInRangeSelectEntities.Count));
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (EntityHandle item2 in allEntitiesByCampMask)
		{
			AliveData aliveData3 = item2.entity.data as AliveData;
			if (IsTargetVaild(item2) && !IsExcludedSearchTarget(item2, args) && !(Vector3.SqrMagnitude(aliveData3.transform.position - vector) > num))
			{
				list.Add(item2);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		inRangeTargetSortComparer.lowerPriorityIfSelected = args != null && args.lowerPriorityIfSelected;
		inRangeTargetSortComparer.selectionCountByEntityId = args?.selectionCountByEntityId;
		inRangeTargetSortComparer.startPosition = vector;
		inRangeTargetSortComparer.lockSelectTargetType = lockSelectTargetType;
		list.Sort(inRangeTargetSortComparer);
		return list.get_Item(0);
	}

	private static bool SetCompareValue(ref float compareValue, float currentValue, AIProperty aiProperty)
	{
		if (aiProperty.lockBattlePropertyPriority == EBattlePropertyPriority.Max)
		{
			if (currentValue > compareValue)
			{
				compareValue = currentValue;
				return true;
			}
		}
		else if (aiProperty.lockBattlePropertyPriority == EBattlePropertyPriority.Min && currentValue < compareValue)
		{
			compareValue = currentValue;
			return true;
		}
		return false;
	}

	public static bool IsAlly(ECampType selfCamp, ECampType targetCamp)
	{
		switch (selfCamp)
		{
		case ECampType.Player:
			if (targetCamp != ECampType.Nature)
			{
				return targetCamp == ECampType.Player;
			}
			return true;
		case ECampType.Monster:
			if (targetCamp != ECampType.Nature)
			{
				return targetCamp == ECampType.Monster;
			}
			return true;
		case ECampType.Neutrality:
			if (targetCamp != ECampType.Nature)
			{
				return targetCamp == ECampType.Neutrality;
			}
			return true;
		case ECampType.Nature:
			return true;
		case ECampType.Red:
			if (targetCamp != ECampType.Red)
			{
				return targetCamp == ECampType.Nature;
			}
			return true;
		case ECampType.Blue:
			if (targetCamp != ECampType.Blue)
			{
				return targetCamp == ECampType.Nature;
			}
			return true;
		default:
			return false;
		}
	}

	public static bool IsEnemy(ECampType selfCamp, ECampType targetCamp)
	{
		switch (selfCamp)
		{
		case ECampType.Player:
			if (targetCamp != ECampType.Monster && targetCamp != ECampType.Monster2)
			{
				return targetCamp == ECampType.Neutrality;
			}
			return true;
		case ECampType.Monster:
			if (targetCamp != ECampType.Player)
			{
				return targetCamp == ECampType.Neutrality;
			}
			return true;
		case ECampType.Neutrality:
			if (targetCamp != ECampType.Player && targetCamp != ECampType.Monster && targetCamp != ECampType.Red)
			{
				return targetCamp == ECampType.Blue;
			}
			return true;
		case ECampType.Red:
			if (targetCamp != ECampType.Blue)
			{
				return targetCamp == ECampType.Neutrality;
			}
			return true;
		case ECampType.Blue:
			if (targetCamp != ECampType.Red)
			{
				return targetCamp == ECampType.Neutrality;
			}
			return true;
		default:
			return false;
		}
	}

	public static ECampTypeFilter GetTargetCampType(ECampType selfType, ETargetType targetCampType)
	{
		ECampTypeFilter result = ECampTypeFilter.NONE;
		switch (targetCampType)
		{
		case ETargetType.Enemy:
			switch (selfType)
			{
			case ECampType.Player:
				if (BattleManager.IsInKiBoBattle())
				{
					ECampTypeFilter eCampTypeFilter2 = ((EntityManager.MainPlayer.entity.data.campType == ECampType.Blue) ? ECampTypeFilter.Red : ECampTypeFilter.Blue);
					result = ECampTypeFilter.Neutrality | eCampTypeFilter2;
				}
				else
				{
					result = ((!AzurWorld.popperPartyMgr.IsInPopperPary()) ? (ECampTypeFilter.Monster | ECampTypeFilter.Neutrality | ECampTypeFilter.Monster2) : (ECampTypeFilter.Neutrality | ECampTypeFilter.OtherPlayer));
				}
				break;
			case ECampType.Monster:
				result = ECampTypeFilter.Player | ECampTypeFilter.Neutrality | ECampTypeFilter.Monster2;
				break;
			case ECampType.Neutrality:
				result = ECampTypeFilter.Monster | ECampTypeFilter.Player | ECampTypeFilter.Red | ECampTypeFilter.Blue | ECampTypeFilter.Monster2;
				break;
			case ECampType.Red:
				result = ECampTypeFilter.Neutrality | ECampTypeFilter.Blue;
				break;
			case ECampType.Blue:
				result = ECampTypeFilter.Neutrality | ECampTypeFilter.Red;
				break;
			case ECampType.Monster2:
				result = ECampTypeFilter.Monster | ECampTypeFilter.Player | ECampTypeFilter.Neutrality;
				break;
			}
			break;
		case ETargetType.Ally:
			switch (selfType)
			{
			case ECampType.Player:
				if (BattleManager.IsInKiBoBattle())
				{
					ECampTypeFilter eCampTypeFilter = ((EntityManager.MainPlayer.entity.data.campType == ECampType.Blue) ? ECampTypeFilter.Blue : ECampTypeFilter.Red);
					result = ECampTypeFilter.Neutrality | eCampTypeFilter;
				}
				else
				{
					result = ECampTypeFilter.Player | ECampTypeFilter.Nature;
				}
				break;
			case ECampType.Monster:
				result = ECampTypeFilter.Monster | ECampTypeFilter.Nature;
				break;
			case ECampType.Neutrality:
				result = ECampTypeFilter.Neutrality | ECampTypeFilter.Nature;
				break;
			case ECampType.Nature:
				result = ECampTypeFilter.ALL;
				break;
			case ECampType.Red:
				result = ECampTypeFilter.Nature | ECampTypeFilter.Red;
				break;
			case ECampType.Blue:
				result = ECampTypeFilter.Nature | ECampTypeFilter.Blue;
				break;
			case ECampType.Monster2:
				result = ECampTypeFilter.Nature | ECampTypeFilter.Monster2;
				break;
			}
			break;
		case ETargetType.Any:
			result = ECampTypeFilter.ALL;
			break;
		case ETargetType.Self:
			switch (selfType)
			{
			case ECampType.Player:
				if (BattleManager.IsInKiBoBattle())
				{
					result = ((EntityManager.MainPlayer.entity.data.campType == ECampType.Blue) ? ECampTypeFilter.Blue : ECampTypeFilter.Red);
				}
				else
				{
					result = ECampTypeFilter.Player;
				}
				break;
			case ECampType.Monster:
				result = ECampTypeFilter.Monster;
				break;
			case ECampType.Neutrality:
				result = ECampTypeFilter.Neutrality;
				break;
			case ECampType.Nature:
				result = ECampTypeFilter.Nature;
				break;
			case ECampType.Red:
				result = ECampTypeFilter.Red;
				break;
			case ECampType.Blue:
				result = ECampTypeFilter.Blue;
				break;
			case ECampType.Monster2:
				result = ECampTypeFilter.Monster2;
				break;
			}
			break;
		}
		return result;
	}

	public static MyFloat MyVector3Distance(MyVector3 a, MyVector3 b)
	{
		MyFloat myFloat = a.x - b.x;
		MyFloat myFloat2 = a.y - b.y;
		MyFloat myFloat3 = a.z - b.z;
		return MyMath.Sqrt(myFloat * myFloat + myFloat2 * myFloat2 + myFloat3 * myFloat3);
	}

	public static bool IsPointInRect(MyVector3 point, MyVector2[] rectVertex)
	{
		MyVector2 myVector = rectVertex[3];
		MyVector2 myVector2 = rectVertex[0];
		MyVector2 myVector3 = rectVertex[1];
		MyVector2 myVector4 = rectVertex[2];
		MyFloat myFloat = (myVector2.x - myVector.x) * (point.z - myVector.y) - (myVector2.y - myVector.y) * (point.x - myVector.x);
		MyFloat myFloat2 = (myVector3.x - myVector2.x) * (point.z - myVector2.y) - (myVector3.y - myVector2.y) * (point.x - myVector2.x);
		MyFloat myFloat3 = (myVector4.x - myVector3.x) * (point.z - myVector3.y) - (myVector4.y - myVector3.y) * (point.x - myVector3.x);
		MyFloat myFloat4 = (myVector.x - myVector4.x) * (point.z - myVector4.y) - (myVector.y - myVector4.y) * (point.x - myVector4.x);
		if ((myFloat > 0 && myFloat2 > 0 && myFloat3 > 0 && myFloat4 > 0) || (myFloat < 0 && myFloat2 < 0 && myFloat3 < 0 && myFloat4 < 0))
		{
			return true;
		}
		return false;
	}

	public static bool IsPointInCircularSector(MyFloat cx, MyFloat cy, MyFloat ux, MyFloat uy, MyFloat r, MyFloat theta, MyFloat px, MyFloat py, MyFloat innerR)
	{
		MyFloat myFloat = px - cx;
		MyFloat myFloat2 = py - cy;
		MyFloat myFloat3 = MyMath.Sqrt(myFloat * myFloat + myFloat2 * myFloat2);
		if (myFloat3 > r || myFloat3 < innerR)
		{
			return false;
		}
		myFloat /= myFloat3;
		myFloat2 /= myFloat3;
		return MyMath.Acos(myFloat * ux + myFloat2 * uy) < theta;
	}

	public static bool CheckIsRange(Vector3 pos, Vector3 targetPos, float range)
	{
		return Vector3.Distance(pos, targetPos) <= range;
	}

	public static float GetAngleFromVector2(Vector2 dir)
	{
		MyFloat myFloat = MyMath.Atan2(dir.x, dir.y) * 180 / MyMath.Pi;
		if (myFloat < 0)
		{
			myFloat += (MyFloat)360;
		}
		return myFloat;
	}

	public static int CompareValue(float value1, float value2, float approximate)
	{
		if (Mathf.Abs(value1 - value2) <= approximate)
		{
			return 0;
		}
		if (value1 < value2)
		{
			return -1;
		}
		if (value1 > value2)
		{
			return 1;
		}
		return 0;
	}

	public static void ClearTmpCache()
	{
		tempCollisionTargets.Clear();
		tempCollisionTargets2nd.Clear();
		tempCollisionTargets3rd.Clear();
		tempCollisionTargets4th.Clear();
		tempSearchTargets.Clear();
	}
}
