using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.CreateFollowSummoned, 10)]
public class BulletCreateFollowSummoned : BulletBenchMarkBehaviorBase
{
	public int SummonedInstanceId;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		SummonedInstanceId = paramA.GetByIndex(0);
	}

	protected override void OnReset()
	{
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		if (entity == null)
		{
			return;
		}
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		if (component == null)
		{
			return;
		}
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component2 != null)
		{
			BulletNetOwnerComponent component3 = entity.GetComponent<BulletNetOwnerComponent>();
			if (component3 != null && !BulletUtil.IsBulletAutonomous(OwnerWorld, entity))
			{
				EntitySpawnUtil.SpawnSummonedEntity(OwnerWorld, component.Position, component.Rotation, component.ForwardVector, BulletEntityId, component.OwnerEntityId, SummonedInstanceId, _bindBullet: true, entity.ID);
				component.bIsNeedTransportInfo = false;
			}
		}
	}
}
