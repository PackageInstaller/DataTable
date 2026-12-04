using System.Collections.Generic;
using Entitas;

namespace CustomGamePlay;

public abstract class AoeBenchMarkBehavior : AoeBehaviorBase
{
	public EAoeBehaviorType BehaviorType;

	public bool EntityEnter_IsAllEntity;

	public bool EntityExit_IsAllEntity;

	public float UpdateTime;

	public abstract void DoExecute(EAoeBehaviorType executeType);

	protected virtual void OnUpdate()
	{
	}

	public sealed override void Reset()
	{
		EntityEnter_IsAllEntity = false;
		UpdateTime = 0f;
		EntityExit_IsAllEntity = false;
		base.Reset();
	}

	public void Update()
	{
		OnUpdate();
	}

	public void SetBehaviorType(EAoeBehaviorType behaviorType)
	{
		BehaviorType = behaviorType;
	}

	public virtual void AnalysisLogicParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, EAoeBehaviorType behaviorType, List<int> logicParamA, List<int> logicParamB, List<int> logicParamC, List<int> logicParamD)
	{
		switch (behaviorType)
		{
		case EAoeBehaviorType.AoeOnEntityEnter:
			EntityEnter_IsAllEntity = ((logicParamA.Count > 0 && logicParamA[0] == 1) ? true : false);
			break;
		case EAoeBehaviorType.AoeOnEntityExit:
			EntityExit_IsAllEntity = ((logicParamA.Count > 0 && logicParamA[0] == 1) ? true : false);
			break;
		case EAoeBehaviorType.AoeOnUpdate:
			UpdateTime = ((logicParamA.Count > 0) ? ((float)logicParamA[0]) : 0f);
			break;
		}
	}
}
