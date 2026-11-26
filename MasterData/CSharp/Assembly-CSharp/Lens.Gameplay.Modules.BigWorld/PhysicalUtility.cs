using Azur.Gameplay.Table;
using Lens.Gameplay.Managers.WorldScene;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public static class PhysicalUtility
{
	public delegate bool TryValidatePositionDelegate(Vector3 position, out Vector3 validPosition);

	private const float kDefaultGroundStepDistance = 1.8f;

	private const int kDefaultGroundStepCount = 2;

	private const float kDefaultGroundDownwardDepth = 10f;

	private const float kDefaultGroundCheckHeight = 2f;

	private const float kDefaultGroundSphereRadius = 0.1f;

	private static RaycastHit[] s_raycastHits = new RaycastHit[64];

	[BlackList]
	public static bool TryFindNearbyValidPosition(Vector3 position, Vector3 searchExtent, int sampleCount, TryValidatePositionDelegate tryValidatePosition, out Vector3 validPosition)
	{
		validPosition = position;
		if (tryValidatePosition == null || !IsFinite(position) || !IsFinite(searchExtent) || searchExtent.x <= 0f || searchExtent.y <= 0f || searchExtent.z <= 0f || sampleCount <= 0)
		{
			return false;
		}
		bool flag = false;
		float num = float.MaxValue;
		for (int i = 0; i < sampleCount; i++)
		{
			float3 float5 = ULowDiscrepancySequences.Hammersley3D((uint)i, (uint)sampleCount);
			Vector3 vector = Vector3.Scale(new Vector3(float5.x * 2f - 1f, float5.y * 2f - 1f, float5.z * 2f - 1f), searchExtent);
			if (tryValidatePosition(position + vector, out var validPosition2) && IsFinite(validPosition2))
			{
				float sqrMagnitude = (validPosition2 - position).sqrMagnitude;
				if (!(sqrMagnitude >= num))
				{
					flag = true;
					num = sqrMagnitude;
					validPosition = validPosition2;
				}
			}
		}
		if (!flag)
		{
			validPosition = position;
		}
		return flag;
	}

	[BlackList]
	public static bool ValidateWalkableSurface(Collider collider, out string reason)
	{
		if (!collider)
		{
			reason = TDWordsTable.Get("bigworld_ground_collider_invalid");
			return false;
		}
		CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(collider) ?? collider.GetComponentInParent<CollisionSoundTag>();
		if ((bool)collisionSoundTag && (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) != 0)
		{
			reason = TDWordsTable.Get("bigworld_ground_not_walkable");
			return false;
		}
		if ((bool)collisionSoundTag && (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) != 0)
		{
			reason = TDWordsTable.Get("bigworld_ground_cannot_step_on");
			return false;
		}
		reason = string.Empty;
		return true;
	}

	[BlackList]
	public static bool CheckPosBySteps(Vector3 pos, out Vector3 target, float stepDistance = 1.8f, int stepCount = 2, float downwardDepth = 10f, bool forceToGround = false, float checkHeight = 2f, float sphereRadius = 0.1f)
	{
		target = pos;
		if (!IsFinite(pos) || !float.IsFinite(stepDistance) || !float.IsFinite(downwardDepth) || !float.IsFinite(checkHeight) || !float.IsFinite(sphereRadius) || stepDistance <= 0f || stepCount <= 0 || downwardDepth <= 0f || checkHeight < 0f || sphereRadius <= 0f || !WorldSceneManager.IsInCollisionArea(pos))
		{
			return false;
		}
		int layerMask = 4609;
		for (int i = 0; i < stepCount; i++)
		{
			int physicsHitCount = Physics.SphereCastNonAlloc(pos + Vector3.up * (checkHeight + stepDistance * (float)i), sphereRadius, Vector3.down, s_raycastHits, downwardDepth, layerMask, QueryTriggerInteraction.Ignore);
			if (TryGetClosestWalkableSurfaceHit(pos, physicsHitCount, out var groundPoint))
			{
				float num = groundPoint.y - pos.y;
				target = ((num <= 0f && !forceToGround) ? pos : groundPoint);
				return true;
			}
		}
		return false;
	}

	[BlackList]
	public static bool TryGetClosestWalkableGround(Vector3 position, out Vector3 target, float searchRadius = 5f)
	{
		target = position;
		if (!IsFinite(position) || !float.IsFinite(searchRadius) || searchRadius < 0f || (Object)(object)AstarPath.active == null || PathFinder.IsApplying || !PathFinder.IsStreamingAreaLoaded(PathFinder.GraphType.World, position) || !WorldSceneManager.FindNearestNavGroundPoint(position, out var nearestPos, searchRadius) || !IsFinite(nearestPos))
		{
			return false;
		}
		target = nearestPos;
		return true;
	}

	private static bool TryGetClosestWalkableSurfaceHit(Vector3 sourcePosition, int physicsHitCount, out Vector3 groundPoint)
	{
		groundPoint = sourcePosition;
		bool result = false;
		float num = float.MaxValue;
		for (int i = 0; i < physicsHitCount && i < s_raycastHits.Length; i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			if ((bool)raycastHit.collider && ValidateWalkableSurface(raycastHit.collider, out var _))
			{
				float num2 = Mathf.Abs(raycastHit.point.y - sourcePosition.y);
				if (!(num2 >= num))
				{
					num = num2;
					groundPoint = raycastHit.point;
					result = true;
				}
			}
		}
		return result;
	}

	private static bool IsFinite(Vector3 value)
	{
		if (float.IsFinite(value.x) && float.IsFinite(value.y))
		{
			return float.IsFinite(value.z);
		}
		return false;
	}

	[BlackList]
	public static float GetGroundHeight(Vector3 pos)
	{
		Vector3 vector = pos + UniversalRenderPipeline.rootNode.position;
		RaycastHit[] array = new RaycastHit[8];
		int num = Physics.RaycastNonAlloc(vector + 1.5f * Vector3.up, Vector3.down, array, 100f, LayerMask.GetMask("Terrain", "Default"), QueryTriggerInteraction.Ignore);
		float num2 = vector.y - 100f;
		bool flag = false;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(array[i].collider);
				if (collisionSoundTag == null)
				{
					collisionSoundTag = array[i].collider.GetComponentInParent<CollisionSoundTag>();
				}
				if (!collisionSoundTag || ((collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) <= ECollisionForceBehavior.NoForceBehavior && (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) <= ECollisionForceBehavior.NoForceBehavior))
				{
					flag = true;
					if (num2 < array[i].point.y)
					{
						num2 = array[i].point.y;
					}
				}
			}
			if (flag)
			{
				return num2;
			}
		}
		return vector.y;
	}

	[BlackList]
	public static CollisionSoundTag CheckAudioTerrain(Vector3 _curPos, Vector3 _direction, float _maxDistance, bool ignoreDistance, out Vector3 point, Vector3 _srcPos)
	{
		point = Vector3.zero;
		float num = float.MaxValue;
		if (!Application.isPlaying)
		{
			return null;
		}
		_curPos = _curPos;
		int a = Physics.RaycastNonAlloc(_curPos, _direction, s_raycastHits, _maxDistance);
		CollisionSoundTag result = null;
		for (int i = 0; i < Mathf.Min(a, s_raycastHits.Length); i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			Collider collider = raycastHit.collider;
			if (!(collider != null) || collider.isTrigger)
			{
				continue;
			}
			CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(collider);
			if (collisionSoundTag == null)
			{
				collisionSoundTag = collider.GetComponentInParent<CollisionSoundTag>();
			}
			if (!(collisionSoundTag == null))
			{
				float num2 = Vector3.Distance(raycastHit.point, _srcPos);
				if (num2 < num)
				{
					result = collisionSoundTag;
					num = num2;
					point = raycastHit.point;
				}
			}
		}
		return result;
	}

	public static bool CheckPosIsValid(Vector3 pos)
	{
		Vector3 target;
		return CheckPosIsValid(pos, out target);
	}

	public static bool CheckPosIsValid(Vector3 pos, out Vector3 target, float height = 1.5f, bool forceToGround = false)
	{
		target = pos;
		if (!WorldSceneManager.IsInCollisionArea(pos))
		{
			return false;
		}
		int layerMask = 4609;
		int num = Physics.RaycastNonAlloc(pos + 38f * Vector3.up, Vector3.down, s_raycastHits, 300f, layerMask, QueryTriggerInteraction.Ignore);
		if (num < 1)
		{
			WorldSceneManager.IsInCollisionArea(pos);
			return false;
		}
		target = s_raycastHits[0].point;
		float num2 = target.y - pos.y;
		float num3 = num2;
		for (int i = 1; i < num && i < s_raycastHits.Length; i++)
		{
			CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(s_raycastHits[i].collider);
			if (collisionSoundTag == null)
			{
				collisionSoundTag = s_raycastHits[i].collider.GetComponentInParent<CollisionSoundTag>();
			}
			if (!collisionSoundTag || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) <= ECollisionForceBehavior.NoForceBehavior || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) <= ECollisionForceBehavior.NoForceBehavior)
			{
				num3 = s_raycastHits[i].point.y - pos.y;
				if (num3 < height && num3 > Mathf.Max(0f, num2))
				{
					target = s_raycastHits[i].point;
					num2 = num3;
					_ = s_raycastHits[i].collider?.transform.parent?.name + "/" + s_raycastHits[i].collider?.name;
				}
				else if (Mathf.Abs(num3) < Mathf.Abs(num2))
				{
					target = s_raycastHits[i].point;
					num2 = num3;
					_ = s_raycastHits[i].collider?.transform.parent?.name + "/" + s_raycastHits[i].collider?.name;
				}
			}
		}
		if (num2 <= 0f && !forceToGround)
		{
			target = pos;
		}
		return true;
	}

	[BlackList]
	public static bool CheckPosIsValid(Vector3 _curPos, Vector3 _direction, float _maxDistance, int layer, out Vector3 _hitPos)
	{
		_hitPos = Vector3.zero;
		float num = float.MinValue;
		bool result = false;
		int a = Physics.RaycastNonAlloc(_curPos, _direction, s_raycastHits, _maxDistance, layer, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < Mathf.Min(a, s_raycastHits.Length); i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(raycastHit.collider);
			if (collisionSoundTag == null)
			{
				collisionSoundTag = raycastHit.collider.GetComponentInParent<CollisionSoundTag>();
			}
			if ((!collisionSoundTag || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) <= ECollisionForceBehavior.NoForceBehavior || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) <= ECollisionForceBehavior.NoForceBehavior) && raycastHit.point.y > num)
			{
				result = true;
				num = raycastHit.point.y;
				_hitPos = raycastHit.point;
			}
		}
		return result;
	}

	[BlackList]
	public static bool CheckTerrian(Vector3 _curPos, Vector3 _direction, float _maxDistance, out Vector3 _hitPos)
	{
		_hitPos = Vector3.zero;
		float num = float.MaxValue;
		if (!Application.isPlaying)
		{
			return false;
		}
		bool result = false;
		int a = Physics.RaycastNonAlloc(_curPos, _direction, s_raycastHits, _maxDistance, 4097, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < Mathf.Min(a, s_raycastHits.Length); i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			Collider collider = raycastHit.collider;
			if (!(collider != null))
			{
				continue;
			}
			CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(collider);
			if (collisionSoundTag == null)
			{
				collisionSoundTag = collider.GetComponentInParent<CollisionSoundTag>();
			}
			if (!(collisionSoundTag == null) && (collisionSoundTag.colliderType & EColliderDefinitionType.Terrain) != 0)
			{
				float num2 = Vector3.Distance(raycastHit.point, _curPos);
				if (num2 < num)
				{
					result = true;
					_hitPos = raycastHit.point;
					num = num2;
				}
			}
		}
		return result;
	}

	[BlackList]
	public static bool CheckHitColliderIsValid(Vector3 curPlayerPos, Vector3 targetPos, out Vector3 hitPos, float heightDiff = 10f)
	{
		hitPos = Vector3.zero;
		int layerMask = 4609;
		int num = Physics.RaycastNonAlloc(targetPos + 100f * Vector3.up, Vector3.down, s_raycastHits, 101f, layerMask, QueryTriggerInteraction.Ignore);
		if (num == 0)
		{
			return false;
		}
		bool result = false;
		int num2 = Mathf.Min(num, s_raycastHits.Length);
		float num3 = 0f;
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = s_raycastHits[i];
			if (WorldSceneManager.IsInCollisionArea(raycastHit.point) && (i <= 0 || !(raycastHit.point.y <= num3)))
			{
				num3 = raycastHit.point.y;
				hitPos = raycastHit.point;
				result = heightDiff > Mathf.Abs(curPlayerPos.y - raycastHit.point.y);
			}
		}
		return result;
	}
}
