#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class BulletDataComponent : BaseComponent
{
	public enum BulletState
	{
		Normal = 1,
		Lock = 2,
		Missing = 4
	}

	public float3 Position;

	public float3 LastPosition;

	public float3 Rotation;

	public float3 ForwardVector;

	public float3 SpawnForwardVector;

	public uint OwnerEntityId;

	public int OwnerTeamId;

	public uint CasterEntityId;

	public int BulletId;

	public int FireIndex;

	public bool bIsFirstCreate;

	public float AccumulateDistance;

	public float existTime;

	public bool bIsNeedToRemove;

	public bool bIsNeedTransportInfo;

	public bool bIsOtherLifeBinded;

	public bool bIsBindLifeEnd;

	public List<FCollisionEntityInfo> collisionIgnoreList = new List<FCollisionEntityInfo>();

	public List<ImpactInfo> hitResultList = new List<ImpactInfo>();

	public List<List<FDamagedEntityInfo>> damagedEntityTypeList = new List<List<FDamagedEntityInfo>>();

	public List<ImpactInfo> impactHelpInfo = new List<ImpactInfo>();

	public BulletDynamicParams DynParam;

	public BulletState BulletCurState;

	private List<FDamagedEntityInfo> GetBulletIgnoreCheckList(EBulletIgnoreCheckType type)
	{
		if ((uint)type >= 2u)
		{
			Log.Error($"[GetBulletIgnoreCheckList][exception] error type {type}");
			return null;
		}
		while (damagedEntityTypeList.Count <= (int)type)
		{
			damagedEntityTypeList.Add(CollectionPool<List<FDamagedEntityInfo>, FDamagedEntityInfo>.Get());
		}
		return damagedEntityTypeList[(int)type];
	}

	public bool CheckCanDamage(uint entityId, float currentTime, float timeBetween, EBulletIgnoreCheckType type)
	{
		List<FDamagedEntityInfo> bulletIgnoreCheckList = GetBulletIgnoreCheckList(type);
		for (int i = 0; i < bulletIgnoreCheckList.Count; i++)
		{
			FDamagedEntityInfo fDamagedEntityInfo = bulletIgnoreCheckList[i];
			if (fDamagedEntityInfo.entityId == entityId && currentTime - fDamagedEntityInfo.damagedTime <= timeBetween)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckAlreadyDamaged(uint entityId, EBulletIgnoreCheckType type)
	{
		List<FDamagedEntityInfo> bulletIgnoreCheckList = GetBulletIgnoreCheckList(type);
		for (int i = 0; i < bulletIgnoreCheckList.Count; i++)
		{
			if (bulletIgnoreCheckList[i].entityId == entityId)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveAlreadyDamageInfo(uint entityId, EBulletIgnoreCheckType type)
	{
		List<FDamagedEntityInfo> bulletIgnoreCheckList = GetBulletIgnoreCheckList(type);
		for (int num = bulletIgnoreCheckList.Count - 1; num >= 0; num--)
		{
			if (bulletIgnoreCheckList[num].entityId == entityId)
			{
				bulletIgnoreCheckList.RemoveAt(num);
			}
		}
	}

	public void UpdateDamagedTime(uint entityId, float currentTime, EBulletIgnoreCheckType type)
	{
		bool flag = false;
		List<FDamagedEntityInfo> bulletIgnoreCheckList = GetBulletIgnoreCheckList(type);
		for (int num = bulletIgnoreCheckList.Count - 1; num >= 0; num--)
		{
			FDamagedEntityInfo value = bulletIgnoreCheckList[num];
			if (value.entityId == entityId)
			{
				value.damagedTime = currentTime;
			}
			bulletIgnoreCheckList[num] = value;
			flag = true;
		}
		if (!flag)
		{
			FDamagedEntityInfo item = new FDamagedEntityInfo
			{
				entityId = entityId,
				damagedTime = currentTime
			};
			bulletIgnoreCheckList.Add(item);
		}
	}

	public void UpdateCollisionIgnoreInfo(uint entityId, float currentTime, float ignoreTime)
	{
		bool flag = false;
		for (int num = collisionIgnoreList.Count - 1; num >= 0; num--)
		{
			FCollisionEntityInfo value = collisionIgnoreList[num];
			if (value.entityId == entityId)
			{
				value.resumeCollisionDetectionTime = currentTime + ignoreTime;
				collisionIgnoreList[num] = value;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			FCollisionEntityInfo item = new FCollisionEntityInfo
			{
				entityId = entityId,
				resumeCollisionDetectionTime = currentTime + ignoreTime
			};
			collisionIgnoreList.Add(item);
		}
	}

	public bool CheckIgnoreCollision(uint entityId, float currentTime)
	{
		for (int i = 0; i < collisionIgnoreList.Count; i++)
		{
			FCollisionEntityInfo fCollisionEntityInfo = collisionIgnoreList[i];
			if (fCollisionEntityInfo.entityId == entityId)
			{
				return currentTime < fCollisionEntityInfo.resumeCollisionDetectionTime;
			}
		}
		return false;
	}

	public override void OnReset()
	{
		Position = float3.zero;
		LastPosition = float3.zero;
		Rotation = float3.zero;
		ForwardVector = float3.zero;
		OwnerEntityId = 0u;
		CasterEntityId = 0u;
		BulletId = 0;
		AccumulateDistance = 0f;
		existTime = 0f;
		bIsFirstCreate = false;
		bIsNeedToRemove = false;
		bIsNeedTransportInfo = false;
		bIsOtherLifeBinded = false;
		bIsBindLifeEnd = false;
		hitResultList.Clear();
		DynParam = default;
		impactHelpInfo.Clear();
		collisionIgnoreList.Clear();
		BulletCurState = BulletState.Normal;
		if (damagedEntityTypeList.Count > 0)
		{
			foreach (List<FDamagedEntityInfo> damagedEntityType in damagedEntityTypeList)
			{
				CollectionPool<List<FDamagedEntityInfo>, FDamagedEntityInfo>.Release(damagedEntityType);
			}
		}
		damagedEntityTypeList.Clear();
	}
}
