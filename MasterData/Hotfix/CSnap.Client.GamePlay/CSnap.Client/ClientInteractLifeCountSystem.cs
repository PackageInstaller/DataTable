using CSnap.Core;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class ClientInteractLifeCountSystem : MonoUpdateSystemBase<Game>
{
	public ClientInteractLifeCountSystem()
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		InteractLifeCountSingleComponent singletonComponent = world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent == null || singletonComponent.LifeCountChangeList.Count == 0)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		foreach (InteractLifeCountData lifeCountChange in singletonComponent.LifeCountChangeList)
		{
			Entity entity2 = world.GetEntity(lifeCountChange.EntityId);
			if (entity2 != null && DoShowUI(world, entity, entity2))
			{
				break;
			}
		}
	}

	private bool DoShowUI(World _world, Entity _localRole, Entity _interactEntity)
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("OverheatBarPanelController"))
		{
			return true;
		}
		BoundaryListenerComponent component = _interactEntity.GetComponent<BoundaryListenerComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (!component.CheckInBoundary(_localRole))
		{
			return false;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(_interactEntity);
		if (combatActor == null)
		{
			return false;
		}
		InteractInstance instanceXls = combatActor.GetInstanceXls();
		if (instanceXls == null)
		{
			return false;
		}
		if (1000 != instanceXls.HudDisplay)
		{
			return false;
		}
		InteractOccupyUIParamData param = new InteractOccupyUIParamData(_interactEntity.ID, 1);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("OverheatBarPanelController", param);
		return true;
	}
}
