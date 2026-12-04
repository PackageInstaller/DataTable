#define LOG_PUBLISH
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace Model;

public class ModelObstacleItem : ModelDerivativeInfoBase
{
	protected override void Ctor()
	{
		base.Ctor();
		Signals.Get<OnSpawnObstacleItem>().AddListener(OnSpawnObstacleItem);
		Signals.Get<OnDeSpawnObstacleItem>().AddListener(OnDeSpawnObstacleItem);
	}

	protected override void Dtor()
	{
		base.Dtor();
		Signals.Get<OnSpawnObstacleItem>().RemoveListener(OnSpawnObstacleItem);
		Signals.Get<OnDeSpawnObstacleItem>().RemoveListener(OnDeSpawnObstacleItem);
	}

	private void OnSpawnObstacleItem(uint entityId)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = world.GetEntity(entityId);
		if (entity == null || !entity.HasTag(1023) || !PawnUtil.IsAlive(entity))
		{
			return;
		}
		ObstacleItemNetDataComponent component = entity.GetComponent<ObstacleItemNetDataComponent>();
		if (component == null)
		{
			Log.Error($"[OnSpawnObstacleItem] entity:{entityId} not found ObstacleItemNetDataComponent");
			return;
		}
		uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
		if (component.OwnerEntityId != localRoleEntityId)
		{
			return;
		}
		ObstacleItemInfoComponent component2 = entity.GetComponent<ObstacleItemInfoComponent>();
		if (component2 != null && component2.obstacleItemConfig.ShowInfoPanel != 0)
		{
			FocusEntityId = entityId;
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ObstacleItemInfoPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ObstacleItemInfoPanelController");
			}
			else
			{
				Signals.Get<OnFocusObstacleItemChange>().Dispatch();
			}
		}
	}

	private void OnDeSpawnObstacleItem(uint entityId)
	{
		if (entityId != FocusEntityId)
		{
			return;
		}
		FocusEntityId = 0u;
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		foreach (uint obstacleEntityId in entity.GetComponent<RoleDerivativeBindComponent>().ObstacleEntityIdList)
		{
			Entity entity2 = world.GetEntity(obstacleEntityId);
			if (entity2 != null && PawnUtil.IsAlive(entity2) && entity2.HasTag(1023))
			{
				ObstacleItemInfoComponent component = entity2.GetComponent<ObstacleItemInfoComponent>();
				if (component != null && component.obstacleItemConfig.ShowInfoPanel != 0)
				{
					FocusEntityId = obstacleEntityId;
					break;
				}
			}
		}
		Signals.Get<OnFocusObstacleItemChange>().Dispatch();
	}
}
