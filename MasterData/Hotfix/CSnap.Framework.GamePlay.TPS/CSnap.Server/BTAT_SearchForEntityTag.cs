using CSnap.Core;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("Bot SearchForEntityTag", 0)]
[Category("行为树/Bot")]
public class BTAT_SearchForEntityTag : BT_ActionTask
{
	public BBParameter<GameTagEnumExtend> targetEntityTag;

	public BBParameter<Vector3> Position;

	private bool isFind;

	protected override void OnExecute()
	{
		isFind = false;
		Position.value = Vector3.zero;
		if (Context.OwnerEntity != null)
		{
			BotPerceptionComponent component = Context.OwnerEntity.GetComponent<BotPerceptionComponent, Game>();
			_ = component.TaskEntityId;
			component.TaskEntityId = 0u;
			if (targetEntityTag.value == GameTagEnumExtend.TurretTag)
			{
				SearchForTurret(component);
			}
			else if (targetEntityTag.value == GameTagEnumExtend.CarTag)
			{
				SearchForCar(component);
			}
			if (component.TaskEntityId != 0)
			{
				isFind = true;
				Entity entity = Context.AttachedEntityWorld.GetEntity(component.TaskEntityId);
				if (entity != null && entity.HasComponent<TransformPositionComponent, Game>())
				{
					Position.value = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToUnityVector3();
				}
			}
		}
		EndAction(isFind);
	}

	protected void SearchForTurret(BotPerceptionComponent botPerceptionComp)
	{
		INoneOfMatcher matcher = Matcher.AllOfTags(1018).NoneOfTags(17);
		Entity[] entities = Context.AttachedEntityWorld.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (TeamUtils.IsHostile(Context.AttachedEntityWorld, Context.OwnerEntity, entity))
			{
				CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
				if (combatActor != null && combatActor is CombatActorMonster combatActorMonster && !combatActorMonster.IsPreviousTowerExists(Context.AttachedEntityWorld, entity))
				{
					botPerceptionComp.TaskEntityId = entity.ID;
					break;
				}
			}
		}
	}

	protected void SearchForCar(BotPerceptionComponent botPerceptionComp)
	{
		PayloadGameModeComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			botPerceptionComp.TaskEntityId = singletonComponent.PayloadEntityId;
		}
	}
}
