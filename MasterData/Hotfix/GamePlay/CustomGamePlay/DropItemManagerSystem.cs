using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using GamePlay;
using cfg.common;

namespace CustomGamePlay;

public class DropItemManagerSystem : ExecuteSystemBase<Game>
{
	public List<DropItemChangeData> NotifyClientEntityList = new List<DropItemChangeData>();

	private IMatcher _playerMather;

	public DropItemManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, DropItemDataComponent>.value, ComponentIndex<Game, DropItemNetDataComponent>.value))
	{
		_playerMather = Matcher.AnyOfTags(1001);
	}

	public DropItemManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, DropItemDataComponent>.value, ComponentIndex<Game, DropItemNetDataComponent>.value);
		_playerMather = Matcher.AnyOfTags(1001);
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		Entity[] entities2 = m_Context.GetEntities(_playerMather);
		NotifyClientEntityList.Clear();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			Entity entity = entities[num];
			DropItemDataComponent component = entity.GetComponent<DropItemDataComponent, Game>();
			TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
			DropItemNetDataComponent component3 = entity.GetComponent<DropItemNetDataComponent, Game>();
			(bool, DropItemChangeData) tuple = HandleSingleDropItem(world, entity, entities2);
			if (tuple.Item1)
			{
				NotifyClientEntityList.Add(tuple.Item2);
			}
			HandleCopyPosition(component, component2);
			HandleCopyNetData(component, component3);
			if (component.bIsNeedRemove)
			{
				DropItemUtils.UnmarkDropEntityId(entity.ID);
				world.DestroyEntity(entity);
			}
		}
		if (NotifyClientEntityList.Count <= 0 || !(ReliableMsgManager.Alloc(ReliableEventIndex<DropItemNotifyReliable>.Index) is DropItemNotifyReliable dropItemNotifyReliable))
		{
			return;
		}
		VersionList<DropItemChangeData> versionList = new VersionList<DropItemChangeData>();
		foreach (DropItemChangeData notifyClientEntity in NotifyClientEntityList)
		{
			versionList.Add(notifyClientEntity);
		}
		dropItemNotifyReliable.DataList = versionList;
		ReliableEventUtil.ServerSendReliableEvent(world, dropItemNotifyReliable);
	}

	private (bool, DropItemChangeData) HandleSingleDropItem(World world, Entity dropItem, Entity[] playerGroup)
	{
		DropItemDataComponent component = dropItem.GetComponent<DropItemDataComponent, Game>();
		component.ExistTime += world.CurrentFrameCommandFrameInterval;
		DropItemShowDataComponent component2 = dropItem.GetComponent<DropItemShowDataComponent>();
		bool item = ChangePickUpState(component, component2);
		ChangePickEffectState(component);
		ChangePickRemoveState(component);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		CollectCheckEntity(list, playerGroup, component);
		CheckDropItemPickUp(world, dropItem, component, component2, list);
		DoPickAction(world, dropItem, component2, component);
		CollectionPool<List<Entity>, Entity>.Release(list);
		return (item, component2.DropItemChangeData);
	}

	private void DoPickAction(World world, Entity dropItem, DropItemShowDataComponent showDataComponent, DropItemDataComponent dropItemDataComp)
	{
		if (showDataComponent == null || showDataComponent.FollowEntityID == 0 || !dropItemDataComp.bTakeEffect)
		{
			return;
		}
		if (dropItemDataComp.DropItemPickUp != null && showDataComponent != null && showDataComponent.FollowEntityID != 0)
		{
			Entity entity = world.GetEntity(showDataComponent.FollowEntityID);
			if (entity != null)
			{
				dropItemDataComp.DropItemPickUp(world, dropItem, entity, dropItemDataComp.TypeParamA, dropItemDataComp.TypeParamB, dropItemDataComp.TypeParamC, showDataComponent.pickUpParam);
				DropItemConfig dropItemConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(dropItemDataComp.DropItemId);
				if (dropItemConfig != null && dropItemConfig.ExtraPickUpParam.Count != 0)
				{
					DropItemFuncLibrary.ExecuteExtraPickUpParam(world, entity, dropItemConfig.ExtraPickUpParam);
				}
			}
		}
		dropItemDataComp.bIsNeedRemove = true;
	}

	private void CheckDropItemPickUp(World world, Entity dropItem, DropItemDataComponent dropItemDataComp, DropItemShowDataComponent showDataComponent, List<Entity> targetEntityList)
	{
		if (!dropItemDataComp.bCanPickUp)
		{
			return;
		}
		if (showDataComponent.FollowEntityID == 0 && dropItemDataComp.DropItemWay != EDropItemWayEnum.HUDClickGet)
		{
			float num = float.MaxValue;
			for (int i = 0; i < targetEntityList.Count; i++)
			{
				Entity entity = targetEntityList[i];
				float? num2 = CalDistance(entity, dropItemDataComp);
				if (!num2.HasValue || !(num2.Value <= dropItemDataComp.Radius) || !(num2 < num))
				{
					continue;
				}
				if (PawnUtil.IsRolePawn(entity))
				{
					uint? num3 = entity.GetComponent<RoleAvatarInfoComponent>()?.PlayerEntityId;
					if (num3.HasValue)
					{
						showDataComponent.FollowEntityID = num3.Value;
					}
				}
				else
				{
					showDataComponent.FollowEntityID = entity.ID;
				}
				num = num2.Value;
				dropItemDataComp.PickUpTime = dropItemDataComp.ExistTime;
			}
		}
		else
		{
			Entity entity2 = world.GetEntity(showDataComponent.FollowEntityID);
			float? num4 = CalDistance(entity2, dropItemDataComp);
			if (!dropItemDataComp.PickUpTime.HasValue && num4.HasValue && num4.Value <= dropItemDataComp.Radius && dropItemDataComp.bCanPickUp)
			{
				dropItemDataComp.PickUpTime = dropItemDataComp.ExistTime;
			}
		}
	}

	private float? CalDistance(Entity targetEntity, DropItemDataComponent dropItemDataComp)
	{
		if (targetEntity == null || targetEntity.GetComponent<BaseCombatActorComponent, Game>() == null || targetEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor == null)
		{
			return null;
		}
		return math.distance(targetEntity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos(), dropItemDataComp.Position);
	}

	private void ShowDropItemInPickUpHUD(List<Entity> targetEntityList, DropItemDataComponent dropItemDataComp, DropItemShowDataComponent showDataComponent, Entity dropItem)
	{
		if (dropItemDataComp.DropItemWay != EDropItemWayEnum.HUDClickGet)
		{
			return;
		}
		showDataComponent.DropItemID = dropItemDataComp.DropItemId;
		showDataComponent.curNeedToShow.Clear();
		if (showDataComponent.FollowEntityID != 0)
		{
			showDataComponent.ShowInHUDEntities.Clear();
			showDataComponent.curNeedToShow.Clear();
			return;
		}
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			Entity entity = targetEntityList[i];
			float? num = CalDistance(entity, dropItemDataComp);
			if (!PawnUtil.IsMonster(entity) && num.HasValue && num.Value <= dropItemDataComp.Radius && PawnUtil.IsRolePawn(entity) && !PawnUtil.IsDead(entity))
			{
				uint playerEntityId = entity.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId;
				showDataComponent.curNeedToShow.Add(playerEntityId);
			}
		}
		for (int num2 = showDataComponent.ShowInHUDEntities.Count - 1; num2 >= 0; num2--)
		{
			if (!showDataComponent.curNeedToShow.Contains(showDataComponent.ShowInHUDEntities.get_Item(num2)))
			{
				showDataComponent.ShowInHUDEntities.RemoveAt(num2);
			}
		}
		foreach (uint item in showDataComponent.curNeedToShow)
		{
			if (!showDataComponent.ShowInHUDEntities.Contains(item))
			{
				showDataComponent.ShowInHUDEntities.Add(item);
			}
		}
	}

	private void CollectCheckEntity(List<Entity> targetEntityList, Entity[] playerGroup, DropItemDataComponent dropItemDataComp)
	{
		if (dropItemDataComp.CanPickType.Contains(1))
		{
			for (int i = 0; i < playerGroup.Length; i++)
			{
				targetEntityList.Add(playerGroup[i]);
			}
		}
	}

	private void DoShift(World world, Entity dropItem, DropItemDataComponent dropItemDataComp)
	{
		if (dropItemDataComp.bTakeEffect && dropItemDataComp.DropWayFunc != null)
		{
			dropItemDataComp.DropWayFunc(world, dropItem, dropItemDataComp.WayParamA, dropItemDataComp.WayParamB);
		}
	}

	private void ChangePickRemoveState(DropItemDataComponent dropItemDataComp)
	{
		if (!dropItemDataComp.PickUpTime.HasValue && dropItemDataComp.ExistTime >= dropItemDataComp.LifeTime)
		{
			dropItemDataComp.bIsNeedRemove = true;
		}
	}

	private void ChangePickEffectState(DropItemDataComponent dropItemDataComp)
	{
		if (dropItemDataComp.PickUpTime.HasValue && dropItemDataComp.ExistTime >= dropItemDataComp.PickUpTime + dropItemDataComp.AdsorbAnimTime)
		{
			dropItemDataComp.bTakeEffect = true;
		}
	}

	private bool ChangePickUpState(DropItemDataComponent dropItemDataComp, DropItemShowDataComponent dropItemShowDataComponent)
	{
		if (dropItemDataComp.ExistTime >= dropItemDataComp.PickUpCD)
		{
			dropItemDataComp.bCanPickUp = true;
			if (dropItemShowDataComponent.DropItemChangeData.CanPickUp != dropItemDataComp.bCanPickUp)
			{
				dropItemShowDataComponent.DropItemChangeData.CanPickUp = dropItemDataComp.bCanPickUp;
				dropItemShowDataComponent.DropItemChangeData.DropItemWay = dropItemDataComp.DropItemWay;
				return dropItemDataComp.DropItemWay == EDropItemWayEnum.HUDClickGet;
			}
		}
		return false;
	}

	private void HandleCopyPosition(DropItemDataComponent dropItemDataComp, TransformPositionComponent transformPositionComp)
	{
		transformPositionComp.LogicPosition = dropItemDataComp.Position;
	}

	private void HandleCopyNetData(DropItemDataComponent dropItemDataComp, DropItemNetDataComponent netDataComp)
	{
		netDataComp.Position = dropItemDataComp.Position;
		netDataComp.Rotation = dropItemDataComp.Rotation;
		netDataComp.CheckRadius = (int)(dropItemDataComp.Radius * 1000f);
		netDataComp.DropItemId = dropItemDataComp.DropItemId;
	}
}
