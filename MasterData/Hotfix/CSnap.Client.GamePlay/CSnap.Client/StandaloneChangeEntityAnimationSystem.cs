using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class StandaloneChangeEntityAnimationSystem : ReactiveSystemBase<Game>
{
	private bool _isStop;

	protected override void OnCreate()
	{
		Signals.Get<FlowChangeEntityAnimStatusSignal>().AddListener(ChangeStatus);
	}

	public void TearDown()
	{
		Signals.Get<FlowChangeEntityAnimStatusSignal>().RemoveListener(ChangeStatus);
	}

	private void ChangeStatus(bool isStop)
	{
		_isStop = isStop;
		UpdateEntitiesAnimation();
		ChangeAllBotStatus();
		MonsterUtility.AllAIBehaviorEnable(GetWorld(), !_isStop);
	}

	private void UpdateEntitiesAnimation()
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(1003);
		Entity[] entities = GetWorld().GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		for (int i = 0; i < entities.Length; i++)
		{
			MonsterEntityActor4Client monsterEntityActor4Client = entities[i].GetEntityActor<IEntityActor>() as MonsterEntityActor4Client;
			if (_isStop)
			{
				monsterEntityActor4Client?.animationLogicSocket.PauseAnimation();
			}
			else
			{
				monsterEntityActor4Client?.animationLogicSocket.ResumeAnimation();
			}
		}
		IAllOfMatcher matcher2 = Matcher<Game>.AllOf<BotPerceptionComponent>();
		entities = GetWorld().GetContexts().GetContext<Game>().GetGroup(matcher2)
			.GetEntities();
		for (int i = 0; i < entities.Length; i++)
		{
			RoleEntityActor4Client roleEntityActor4Client = entities[i].GetEntityActor<IEntityActor>() as RoleEntityActor4Client;
			if (_isStop)
			{
				roleEntityActor4Client?.animationData.PauseAnimation();
			}
			else
			{
				roleEntityActor4Client?.animationData.ResumeAnimation();
			}
		}
	}

	private void ChangeAllBotStatus()
	{
		IAllOfMatcher matcher = Matcher<Game>.AllOf<BotPerceptionComponent>();
		Entity[] entities = GetWorld().GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(46))
			{
				IBrain brain = entity.GetEntityActor<IEntityActor>() as IBrain;
				if (_isStop)
				{
					brain?.Stop();
					(entity.GetEntityActor<IEntityActor>() as IAICommand)?.ClearNavMeshPath();
				}
				else
				{
					brain?.StartAction();
				}
			}
		}
	}

	private void StartAllBot()
	{
		IAllOfMatcher matcher = Matcher<Game>.AllOf<BotPerceptionComponent>();
		Entity[] entities = GetWorld().GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.HasTag(46))
			{
				(entity.GetEntityActor<IEntityActor>() as IBrain).StartAction();
			}
		}
	}
}
