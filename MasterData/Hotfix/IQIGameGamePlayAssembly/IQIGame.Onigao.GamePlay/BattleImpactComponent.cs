using Cysharp.Threading.Tasks;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleImpactComponent : TComponent
{
	private UnitView unit;

	public async UniTaskVoid Impact(LVector2 targetPos, LFloat speed, LVector2 dir)
	{
		BattleTimelineComponent rTimelineComp = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		rTimelineComp.Loop();
		if (await unit.GetComponent<BattleMoveComponent>(ETComponentType.BattleMoveComponent).Impact(targetPos, speed, dir) && unit != null && !unit.disposed)
		{
			rTimelineComp.ExitLoop();
			unit.pos = targetPos;
			await unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).SyncPos();
		}
	}

	protected override void OnDispose()
	{
		unit = null;
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}
}
