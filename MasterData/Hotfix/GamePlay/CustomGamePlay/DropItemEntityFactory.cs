using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class DropItemEntityFactory : EntityFactory
{
	public DropItemEntityFactory()
	{
		SpawnParametersType = typeof(DropItemSpawnParameter);
	}

	protected override void InitEntityFullArchetype()
	{
		EntityArchetype = EntityTypeNameToArchetype("DropItem");
	}

	protected override void OnInitComponent_Common(World world, Entity entity)
	{
		base.OnInitComponent_Common(world, entity);
		InitCombatActorDropItemComponent(world, entity);
		entity.AddComponent<DropItemShowDataComponent>(1);
		entity.AddTag(1008);
	}

	protected override void OnInitComponent_Authority(World world, Entity entity)
	{
		base.OnInitComponent_Authority(world, entity);
		DropItemSpawnParameter dropItemSpawnParameter = (DropItemSpawnParameter)m_SpawnParameter;
		entity.AddComponent<DropItemNetDataComponent, Game>(0, (DropItemNetDataComponent comp) =>
		{
			comp.StartPosition = dropItemSpawnParameter.StartPosition;
			comp.Position = dropItemSpawnParameter.SpawnPosition;
			comp.Rotation = dropItemSpawnParameter.SpawnRotation;
			comp.DropItemId = dropItemSpawnParameter.DropItemId;
			comp.VisibleEntityId = dropItemSpawnParameter.VisibleEntityId;
			comp.ActualId = dropItemSpawnParameter.ActualId;
		});
		entity.AddComponent<TransformPositionComponent, Game>(0, (TransformPositionComponent comp) =>
		{
			comp.LogicPosition = dropItemSpawnParameter.SpawnPosition;
			comp.EnableInterpolate = true;
		});
	}

	protected override void OnInitComponent_OnlyServer(World world, Entity entity)
	{
		base.OnInitComponent_OnlyServer(world, entity);
		DropItemSpawnParameter dropItemSpawnParameter = (DropItemSpawnParameter)m_SpawnParameter;
		TbDropItemConfig tbDropItemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig;
		DropItemConfig dropItemConfig = tbDropItemConfig.Get(dropItemSpawnParameter.DropItemId);
		entity.AddComponent<DropItemDataComponent, Game>(0, (DropItemDataComponent comp) =>
		{
			comp.DropItemId = dropItemSpawnParameter.DropItemId;
			comp.Position = dropItemSpawnParameter.SpawnPosition;
			comp.Rotation = dropItemSpawnParameter.SpawnRotation;
			comp.CasterEntityId = dropItemSpawnParameter.CasterEntityId;
			comp.DropItemType = dropItemConfig.DropType;
			comp.PickUpCD = dropItemConfig.PickUpCD;
			comp.AdsorbAnimTime = ((dropItemConfig.AdsorbAnimTime == 0f) ? 0.2f : dropItemConfig.AdsorbAnimTime);
			comp.DropItemWay = ((dropItemSpawnParameter.dropItemWay != EDropItemWayEnum.None) ? dropItemSpawnParameter.dropItemWay : dropItemConfig.DropWay);
			comp.Radius = dropItemConfig.CheckRadius;
			comp.LifeTime = dropItemConfig.LifeTime;
			comp.ExistTime = 0f;
			comp.bIsNeedRemove = false;
			comp.DropItemPickUp = DropItemFuncLibrary.PickUpFunc[comp.DropItemType];
			comp.DropWayFunc = DropItemFuncLibrary.DropWayFunc[comp.DropItemWay];
			comp.CasterEntityId = dropItemSpawnParameter.CasterEntityId;
			comp.OwnerEntityId = dropItemSpawnParameter.OwnerEntityId;
			DeepCopyList(comp.CanPickType, dropItemConfig.CanPickType);
			DeepCopyList(comp.TypeParamA, dropItemConfig.TypeParamA);
			DeepCopyList(comp.TypeParamB, dropItemConfig.TypeParamB);
			DeepCopyList(comp.TypeParamC, dropItemConfig.TypeParamC);
			DeepCopyList(comp.WayParamA, dropItemConfig.WayParamA);
			DeepCopyList(comp.WayParamB, dropItemConfig.WayParamB);
		});
	}

	private void InitCombatActorDropItemComponent(World world, Entity entity)
	{
		BaseCombatActorComponent baseCombatActorComponent = entity.GetComponent<BaseCombatActorComponent>();
		if (baseCombatActorComponent == null)
		{
			baseCombatActorComponent = entity.AddComponent<BaseCombatActorComponent>(1);
		}
		if (baseCombatActorComponent.BaseCombatActor == null)
		{
			baseCombatActorComponent.BaseCombatActor = new CombatActorDropItem(world, entity);
		}
	}

	private void DeepCopyList(List<int> toList, List<int> fromList)
	{
		if (toList != null && fromList != null)
		{
			toList.Clear();
			for (int i = 0; i < fromList.Count; i++)
			{
				toList.Add(fromList[i]);
			}
		}
	}
}
