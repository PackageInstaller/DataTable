using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.AlwaysRep, true)]
[ComponentTypeQualifiers(EComponentTypeQualifiers.UseDirtyInfoFromEntityManager)]
public class DriftCarrierComponent : BaseComponent
{
	public VersionList<uint> CarryingKCCEntityList = new VersionList<uint>();

	public VersionList<uint> CarryingNormalEntityList = new VersionList<uint>();

	public VersionList<float3> CarryEntityLocalPositionList = new VersionList<float3>();

	public VersionList<float3> CarryEntityLocalRotationList = new VersionList<float3>();

	[DontSerialize]
	private HashSet<uint> mCarryingEntitySet = new HashSet<uint>();

	[DontSerialize]
	private HashSet<int> mLegalEntityTypeSet = new HashSet<int>();

	[DontSerialize]
	private List<int> mBDList;

	public void Init(DriftPlatformInstance _platformInstanceXls)
	{
		mLegalEntityTypeSet = _platformInstanceXls.LegalEntityType;
		for (int i = 0; i < CarryingNormalEntityList.Count; i++)
		{
			mCarryingEntitySet.Add(CarryingNormalEntityList.get_Item(i));
		}
		mBDList = _platformInstanceXls.BDList;
	}

	public override void OnReset()
	{
		CarryingKCCEntityList.Clear();
		CarryingNormalEntityList.Clear();
		mCarryingEntitySet.Clear();
		CarryEntityLocalPositionList.Clear();
		CarryEntityLocalRotationList.Clear();
		mLegalEntityTypeSet = null;
		mBDList = null;
	}

	public bool CheckCarryEntityTypeLegal(Entity _entity)
	{
		if (mLegalEntityTypeSet == null || mLegalEntityTypeSet.Count == 0)
		{
			return true;
		}
		if (PawnUtil.CheckEntityType(_entity, GameTagEnumExtend.RolePawnTag))
		{
			return mLegalEntityTypeSet.Contains(1);
		}
		if (PawnUtil.CheckEntityType(_entity, GameTagEnumExtend.MonsterTag))
		{
			return mLegalEntityTypeSet.Contains(2);
		}
		if (PawnUtil.CheckEntityType(_entity, GameTagEnumExtend.InteractTag))
		{
			return mLegalEntityTypeSet.Contains(3);
		}
		return false;
	}

	public bool AddNormalCarryingEntity(Entity carrierEntity, Entity _carriedEntity, float3 localPosition, quaternion localRotation)
	{
		if (!CheckCarryEntityTypeLegal(_carriedEntity))
		{
			return false;
		}
		if (!mCarryingEntitySet.Add(_carriedEntity.ID))
		{
			int num = CarryingNormalEntityList.IndexOf(_carriedEntity.ID);
			if (num != -1)
			{
				float3 x = CarryEntityLocalPositionList.get_Item(num);
				float3 x2 = CarryEntityLocalRotationList.get_Item(num);
				if (math.distance(x, localPosition) > 0.1f || math.distance(x2, localRotation.ToEular()) > 0.1f)
				{
					CarryEntityLocalPositionList.set_Item(num, new float3(localPosition.x, CarryEntityLocalPositionList.get_Item(num).y, localPosition.z));
					CarryEntityLocalRotationList.set_Item(num, localRotation.ToEular());
					carrierEntity.ModifyComponent<DriftCarrierComponent, Game>(1);
				}
			}
			return false;
		}
		CarryingNormalEntityList.Add(_carriedEntity.ID);
		CarryEntityLocalPositionList.Add(localPosition);
		CarryEntityLocalRotationList.Add(localRotation.ToEular());
		OnAddEntity(carrierEntity, _carriedEntity);
		return true;
	}

	public void UpdateNormalCarryingEntity(uint _entityId, float3 localPosition, quaternion localRotation)
	{
		int num = CarryingNormalEntityList.IndexOf(_entityId);
		if (num != -1)
		{
			CarryEntityLocalPositionList.set_Item(num, new float3(localPosition.x, CarryEntityLocalPositionList.get_Item(num).y, localPosition.z));
			CarryEntityLocalRotationList.set_Item(num, localRotation.ToEular());
		}
	}

	public bool RemoveNormalCarryingEntity(Entity carrierEntity, Entity _carriedEntity)
	{
		if (_carriedEntity == null)
		{
			return false;
		}
		uint iD = _carriedEntity.ID;
		if (!mCarryingEntitySet.Remove(iD))
		{
			return false;
		}
		int num = CarryingNormalEntityList.IndexOf(iD);
		if (-1 == num)
		{
			return false;
		}
		CarryingNormalEntityList.RemoveAt(num);
		CarryEntityLocalPositionList.RemoveAt(num);
		CarryEntityLocalRotationList.RemoveAt(num);
		OnRemoveEntity(carrierEntity, _carriedEntity);
		return true;
	}

	public bool RemoveEntityById(uint carryEntityID, uint carriedEntityID)
	{
		if (!mCarryingEntitySet.Remove(carriedEntityID))
		{
			return false;
		}
		for (int i = 0; i < CarryingKCCEntityList.Count; i++)
		{
			if (carriedEntityID == CarryingKCCEntityList.get_Item(i))
			{
				CarryingKCCEntityList.RemoveAt(i);
				return true;
			}
		}
		int num = CarryingNormalEntityList.IndexOf(carriedEntityID);
		if (num != -1)
		{
			CarryingNormalEntityList.RemoveAt(num);
			CarryEntityLocalPositionList.RemoveAt(num);
			CarryEntityLocalRotationList.RemoveAt(num);
			return true;
		}
		return false;
	}

	public bool CheckCarryingEntity(uint _entityId)
	{
		return mCarryingEntitySet.Contains(_entityId);
	}

	public bool CheckCarryingEntity(Entity _entity)
	{
		if (_entity == null)
		{
			return false;
		}
		return CheckCarryingEntity(_entity.ID);
	}

	private void OnAddEntity(Entity _carrierEntity, Entity _carriedEntity)
	{
		if (_carrierEntity == null || _carriedEntity == null)
		{
			return;
		}
		_carriedEntity.AddTag(10);
		if (mBDList == null || !PawnUtil.IsRole(_carriedEntity) || mBDList.Count <= 0)
		{
			return;
		}
		World world = _carriedEntity.GetEntityWorld() as World;
		foreach (int mBD in mBDList)
		{
			PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
			passiveGroupFromParams.CasterEntityId = _carrierEntity.ID;
			passiveGroupFromParams.TargetEntityID = _carriedEntity.ID;
			passiveGroupFromParams.PassiveGroupID = mBD;
			PassiveGroupFromParams pParams = passiveGroupFromParams;
			PassiveSkillUtils.AddPassiveSkillGroup(world, pParams);
		}
	}

	private void OnRemoveEntity(Entity _carrierEntity, Entity _carriedEntity)
	{
		if (_carrierEntity == null || _carriedEntity == null)
		{
			return;
		}
		_carriedEntity.RemoveTag(10);
		if (mBDList == null || !PawnUtil.IsRole(_carriedEntity) || mBDList.Count <= 0)
		{
			return;
		}
		World world = _carriedEntity.GetEntityWorld() as World;
		foreach (int mBD in mBDList)
		{
			PassiveSkillUtils.RemovePassiveSkillGroup(world, _carriedEntity.ID, _carrierEntity.ID, mBD);
		}
	}
}
