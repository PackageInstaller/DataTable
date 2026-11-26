using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using NativeTrees;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIHelper
{
	private static float m_CacheAoiProxyBoxHeight = -9999f;

	public static int CreateWorldEntity(WorldInstanceCreationData creationData, LoadPriority loadPriority)
	{
		if (AOIItemCreateCondMgr.noCreateEntity)
		{
			return 1;
		}
		return EntityManager.CreateWorldEntity(creationData, loadPriority);
	}

	public static int CreateAvatarHero(ulong guId, int configId, Vector3 position, Quaternion rotation, InjectData.ChampionFormationData championData, AvatarData avatarData, Action<EntityHandle> callBack, Action cancelCallback = null, bool isPhotoHero = false, int aiId = 0, LoadPriority loadPriority = LoadPriority.High, bool isAIControl = false, int objID = 0)
	{
		if (AOIItemCreateCondMgr.noCreateEntity)
		{
			return 1;
		}
		return EntityManager.CreateAvatarHero(guId, configId, position, rotation, championData, avatarData, callBack, cancelCallback, isPhotoHero, aiId, loadPriority, isAIControl, objID);
	}

	public static int CreateMonsterEntity(EntityManager.CreateMonsterData createData, Action<EntityHandle> callBack, LoadPriority loadPriority)
	{
		if (AOIItemCreateCondMgr.noCreateEntity)
		{
			return 1;
		}
		return EntityManager.CreateMonsterEntity(createData, callBack, ExternalManager.ELoadMode.Async, null, loadPriority);
	}

	public static int CreateKiboBossEntity(EntityManager.CreateKiBoBossData createData, Action<EntityHandle> callBack)
	{
		return AzurWorld.NestCoopKiboDuelMgr.CreateKiboBossEntity(createData, callBack);
	}

	public static void RemoveEntityWithEntityId(int entityId)
	{
		if (!AOIItemCreateCondMgr.noCreateEntity)
		{
			EntityManager.RemoveEntityWithEntityId(entityId);
		}
	}

	public static EntityHandle GetEntity(int entityId)
	{
		if (AOIItemCreateCondMgr.noCreateEntity)
		{
			return null;
		}
		return EntityManager.GetEntity(entityId);
	}

	public static bool IsEntityVisible(int entityId)
	{
		if (AOIItemCreateCondMgr.noCreateEntity)
		{
			return entityId > 0;
		}
		return AzurWorld.visbleMgr.IsEntityVisible(entityId);
	}

	public static bool IsItemIgnorePlayerRange(AOIItemBase itemBase)
	{
		if (itemBase is IAOIRangeCheck iAOIRangeCheck)
		{
			return iAOIRangeCheck.IsIgnorePlayerRange();
		}
		return false;
	}

	public static EAOICalcType GetAOICalcType(AOIItemBase itemBase)
	{
		if (itemBase is IAOIRangeCheck iAOIRangeCheck)
		{
			return iAOIRangeCheck.GetCalcType();
		}
		return EAOICalcType.Circle;
	}

	public static EAOIExcludeType GetExcludeType(AOIItemBase itemBase)
	{
		if (itemBase is IExcludeDataAccessor excludeDataAccessor)
		{
			return excludeDataAccessor.excludeType;
		}
		return EAOIExcludeType.None;
	}

	public static int GetExcludeId(AOIItemBase itemBase)
	{
		if (itemBase is IExcludeDataAccessor excludeDataAccessor)
		{
			return excludeDataAccessor.excludeId;
		}
		return 0;
	}

	public static EAOILevel CalcAOILevel(bool curVisible, float dist, EAOILevel invisibleLevel = EAOILevel.Level_2)
	{
		if (!curVisible)
		{
			return invisibleLevel;
		}
		return GetAOILevel(dist);
	}

	public static bool CalcDist(in AOICalcInputParam checkData, AOICalcData data, int invisibleHeight)
	{
		AABB2D range = checkData.range;
		Vector3 vector = range.Pos - data.Bounds.Pos;
		float rangeScale = checkData.rangeScale;
		float num = data.Bounds.Radius * rangeScale;
		data.dist3D = Mathf.Max(0f, vector.magnitude - num);
		vector.y = 0f;
		data.dist2D = Calc2DDist(range, data.Bounds, rangeScale);
		vector = checkData.camView.camPos - data.Bounds.Pos;
		data.camDist3D = Mathf.Max(0f, vector.magnitude - num);
		vector.y = 0f;
		data.camDist2D = Mathf.Max(0f, vector.magnitude - num);
		if (data.isAlways)
		{
			return Calc2DVisible(in checkData.alwaysRange, data, rangeScale);
		}
		bool result = Calc2DVisible(in range, data, rangeScale) && CalcHeightVisible(range.Pos.y, data, invisibleHeight);
		Vector3 pos = data.Bounds.Pos;
		data.inViewCone = TestFrustumAabb(extents: new Vector3(data.Bounds.range, data.Bounds.range, data.Bounds.range), planes: checkData.camView.planes, center: pos);
		data.viewAngleDeg = CalcAngleDegByCamera(in checkData.camView, pos);
		return result;
	}

	public static bool CalcHeightVisible(float probeY, AOICalcData data, int invisibleHeight)
	{
		if (data.ignoreHeight)
		{
			return true;
		}
		if (data.heightDist > 0)
		{
			invisibleHeight = data.heightDist;
		}
		return Mathf.Abs(probeY - data.Bounds.Pos.y) <= (float)invisibleHeight;
	}

	public static bool Calc2DVisible(AABB2D range, AABB2D itemRange, bool ignorePlayerRange = false)
	{
		float aOIRangeScale = WorldAOIMgr.AOIRangeScale;
		float dist2D = Calc2DDist(range, itemRange, aOIRangeScale);
		return Calc2DVisible(in range, itemRange.range, dist2D, aOIRangeScale, ignorePlayerRange);
	}

	public static float Calc2DDist(AABB2D range, AABB2D itemRange, float rangeScale)
	{
		Vector3 vector = range.Pos - itemRange.Pos;
		float num = itemRange.Radius * rangeScale;
		vector.y = 0f;
		return Mathf.Max(0f, vector.magnitude - num);
	}

	public static bool Calc2DVisible(in AABB2D range, AOICalcData data, float rangeScale)
	{
		return Calc2DVisible(in range, data.Bounds.range, data.dist2D, rangeScale, data.ignorePlayerRange);
	}

	public static bool Calc2DVisible(in AABB2D range, float itemRange, float dist2D, float rangeScale, bool ignorePlayerRange)
	{
		float num = itemRange;
		if (!ignorePlayerRange)
		{
			num += range.range;
		}
		return dist2D <= num * rangeScale;
	}

	public static bool Calc3DVisible(in AABB2D range, in AABB2D noRange, AOICalcData data)
	{
		float num = data.Bounds.range;
		if (!data.ignorePlayerRange)
		{
			num += range.range;
		}
		return data.dist3D <= num;
	}

	private static bool TestFrustumAabb(Plane[] planes, Vector3 center, Vector3 extents)
	{
		if (planes == null || planes.Length < 6)
		{
			return true;
		}
		for (int i = 0; i < 6; i++)
		{
			Vector3 normal = planes[i].normal;
			Vector3 point = center;
			point.x += ((normal.x >= 0f) ? extents.x : (0f - extents.x));
			point.y += ((normal.y >= 0f) ? extents.y : (0f - extents.y));
			point.z += ((normal.z >= 0f) ? extents.z : (0f - extents.z));
			if (planes[i].GetDistanceToPoint(point) < 0f)
			{
				return false;
			}
		}
		return true;
	}

	private static float CalcAngleDegByCamera(in CameraViewData camView, Vector3 targetPos)
	{
		Vector3 to = targetPos - camView.camPos;
		to.y = 0f;
		Vector3 camForward = camView.camForward;
		camForward.y = 0f;
		if (to.sqrMagnitude < 1E-06f || camForward.sqrMagnitude < 1E-06f)
		{
			return 0f;
		}
		return Vector3.SignedAngle(camForward, to, Vector3.up);
	}

	private static EAOILevel GetAOILevel(float dist)
	{
		if (dist <= 15f)
		{
			return EAOILevel.Level_0;
		}
		if (dist <= 20f)
		{
			return EAOILevel.Level_0_1;
		}
		if (dist <= 50f)
		{
			return EAOILevel.Level_0_2;
		}
		return EAOILevel.Level_1;
	}

	public static bool IsAOILevelChanged(AOIItemBase itemBase, EAOILevel newLevel)
	{
		if (itemBase == null)
		{
			return false;
		}
		if (itemBase.GetAOILevel() != newLevel)
		{
			return true;
		}
		if (itemBase.GetRealAOILevel() == EAOILevel.Level_2 && newLevel == EAOILevel.Level_2)
		{
			return true;
		}
		return false;
	}

	public static bool IsItemNeedUpdate(EAOILevel aoiLevel)
	{
		if (aoiLevel > EAOILevel.None)
		{
			return aoiLevel < EAOILevel.Level_3;
		}
		return false;
	}

	public static bool IsItemShouldDestroy(EAOILevel aoiLevel)
	{
		return aoiLevel == EAOILevel.Level_3;
	}

	public static bool IsNearByPlayer(EAOILevel aoiLevel)
	{
		return aoiLevel == EAOILevel.Level_0;
	}

	public static bool IsFlying()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return false;
		}
		return controllingEntity.GetEntity<AliveEntity>()?.state?.IsFlying() == true;
	}

	public static bool IsItemShouldCreateByLevel(IAOIItem item)
	{
		if (item == null)
		{
			return false;
		}
		return IsItemShouldCreateByLevel(item.GetAOILevel());
	}

	public static bool IsItemShouldCreateByLevel(EAOILevel aoiLevel)
	{
		if (aoiLevel > EAOILevel.None)
		{
			return aoiLevel < EAOILevel.Level_2;
		}
		return false;
	}

	public static int GetEntityId(IAOIItem item)
	{
		if (item is IAOICreateEntity iAOICreateEntity)
		{
			return iAOICreateEntity.GetEntityID();
		}
		return 0;
	}

	public static void SetAoiProxyBoxHeight(float boxHeight)
	{
		m_CacheAoiProxyBoxHeight = boxHeight;
	}

	public static float GetAoiProxyBoxHeight()
	{
		float cacheAoiProxyBoxHeight = m_CacheAoiProxyBoxHeight;
		m_CacheAoiProxyBoxHeight = -9999f;
		return cacheAoiProxyBoxHeight;
	}

	public static void TryAttachAoiProxyBoxIfNeeded(WorldInstanceCreationData data, float dist3D, AABB2D aoiBounds, AzurUnit ownerUnit)
	{
	}

	private static float TableAabbPivotRadius(in WorldInstanceCreationData data, TDWorldItem tdItem)
	{
		Vector3 worldItemAABBCenter = tdItem.GetWorldItemAABBCenter();
		Vector3 vector = tdItem.GetWorldItemAABBSize() * 0.5f;
		Vector3 vector2 = data.scale;
		if (vector2 == Vector3.zero)
		{
			vector2 = Vector3.one;
		}
		float num = 0f;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector3 = worldItemAABBCenter;
			if ((i & 1) != 0)
			{
				vector3.x += vector.x;
			}
			else
			{
				vector3.x -= vector.x;
			}
			if ((i & 2) != 0)
			{
				vector3.y += vector.y;
			}
			else
			{
				vector3.y -= vector.y;
			}
			if ((i & 4) != 0)
			{
				vector3.z += vector.z;
			}
			else
			{
				vector3.z -= vector.z;
			}
			float num2 = vector3.x * vector2.x;
			float num3 = vector3.y * vector2.y;
			float num4 = vector3.z * vector2.z;
			float num5 = num2 * num2 + num3 * num3 + num4 * num4;
			if (num5 > num)
			{
				num = num5;
			}
		}
		return Mathf.Sqrt(num);
	}

	private static bool CtrlInsideTableAabb(in WorldInstanceCreationData data, TDWorldItem tdItem)
	{
		Vector3 playerPos = WorldAOIMgr.GetPlayerPos();
		Vector3 vector = Quaternion.Inverse(data.rot) * (playerPos - data.pos);
		Vector3 vector2 = data.scale;
		if (vector2 == Vector3.zero)
		{
			vector2 = Vector3.one;
		}
		Vector3 vector3 = new Vector3(vector.x / vector2.x, vector.y / vector2.y, vector.z / vector2.z);
		Vector3 worldItemAABBCenter = tdItem.GetWorldItemAABBCenter();
		Vector3 vector4 = tdItem.GetWorldItemAABBSize() * 0.5f;
		if (Mathf.Abs(vector3.x - worldItemAABBCenter.x) <= vector4.x && Mathf.Abs(vector3.y - worldItemAABBCenter.y) <= vector4.y)
		{
			return Mathf.Abs(vector3.z - worldItemAABBCenter.z) <= vector4.z;
		}
		return false;
	}
}
