using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.DestroySelf)]
public class AoeDestroySelfBehavior : AoeBenchMarkBehavior
{
	private float _delayTime;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		_delayTime = ((paramA.Count > 0) ? ((float)paramA[0] * 0.001f) : 0f);
	}

	public override void OnReset()
	{
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		if (entity != null && entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor is CombatActorAoe combatActorAoe)
		{
			if (_delayTime == 0f)
			{
				combatActorAoe.DestroyAoeImmediately();
			}
			else
			{
				combatActorAoe.DestroyAoeDelay(_delayTime);
			}
		}
	}
}
