using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace GamePlay.Systems.DriftPlatformSystem;

public class DriftCarrierSystem : ExecuteSystemBase<Game>
{
	private List<uint> mTmpList = new List<uint>(16);

	public DriftCarrierSystem()
		: base((IMatcher)null)
	{
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		m_Matcher = Matcher.AllOfTags(1013);
	}

	protected override void Execute(Entity carryEntity)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		DriftCarrierComponent component = carryEntity.GetComponent<DriftCarrierComponent, Game>();
		if (component == null || (component.CarryingNormalEntityList.Count == 0 && component.CarryingKCCEntityList.Count == 0))
		{
			return;
		}
		BoundaryListenerComponent component2 = carryEntity.GetComponent<BoundaryListenerComponent, Game>();
		if (component2 == null)
		{
			return;
		}
		mTmpList.Clear();
		foreach (uint carryingNormalEntity in component.CarryingNormalEntityList)
		{
			if (CheckRoleVisual(world, carryingNormalEntity))
			{
				CheckInBoundary(component2, carryingNormalEntity);
			}
		}
		foreach (uint mTmp in mTmpList)
		{
			MoveUtil.RemoveCarryingEntity(world, carryEntity.ID, component, mTmp);
		}
	}

	private bool CheckRoleVisual(World world, uint carriedEntityId)
	{
		Entity entity = world.GetEntity(carriedEntityId);
		if (entity == null)
		{
			mTmpList.Add(carriedEntityId);
			return false;
		}
		if (!PawnUtil.IsRole(entity))
		{
			return true;
		}
		RoleAvatarStateComponent component = entity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component == null || component.visualState != 1)
		{
			mTmpList.Add(carriedEntityId);
			return false;
		}
		return true;
	}

	private void CheckInBoundary(BoundaryListenerComponent _boundaryCom, uint _carryingEntityId)
	{
		if (!_boundaryCom.CheckInBoundary(_carryingEntityId) && !PawnUtil.CheckEntityType(GetWorld().GetEntity(_carryingEntityId), GameTagEnumExtend.InteractTag))
		{
			mTmpList.Add(_carryingEntityId);
		}
	}
}
