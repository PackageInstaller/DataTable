using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckEntityDistance)]
public class ConditionCheck_EntityDistance : ConditionCheckBase
{
	private int condition_CheckLogic;

	private float checkDistance;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		checkDistance = (float)initParam.ParamA.GetByIndex(0) * 0.001f;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		uint selfId = context.SelfId;
		int num = condition_CheckLogic;
		Entity entity = world.GetEntity(targetId);
		Entity entity2 = world.GetEntity(selfId);
		if (entity == null || entity2 == null)
		{
			return false;
		}
		float3 logicPos = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		float3 logicPos2 = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
		float a = math.distance(logicPos, logicPos2);
		return num switch
		{
			0 => BDUtils.ApproximatelyEqual(a, checkDistance), 
			1 => BDUtils.ApproximatelyLess(a, checkDistance), 
			2 => BDUtils.ApproximatelyGreater(a, checkDistance), 
			_ => true, 
		};
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		checkDistance = 0f;
	}
}
