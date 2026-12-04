using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 12, 10)]
public class BulletTargetFilterTween : BulletTweenBehaviorBase
{
	private int _targetFilterId;

	private bool _isOverrideRadius;

	private float _radius;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		_targetFilterId = ((paramA.Count > 0) ? paramA[0] : 0);
		_isOverrideRadius = paramB.Count > 0 && paramB[0] != 0;
		_radius = ((paramB.Count > 1) ? ((float)paramB[1] * 0.001f) : 0f);
	}

	protected override void OnReset()
	{
		_targetFilterId = 0;
		_isOverrideRadius = false;
		_radius = 0f;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDynamicParamComponent component = entity.GetComponent<BulletDynamicParamComponent, Game>();
		if (component.TargetEntityId != 0)
		{
			return float3.zero;
		}
		BulletDataComponent component2 = entity.GetComponent<BulletDataComponent, Game>();
		entity.GetComponent<BulletModelDataComponent, Game>();
		if (_targetFilterId != 0)
		{
			component.TargetEntityId = ApplyCheckTargetFilter(component2.Position, component2.ForwardVector, component2.OwnerEntityId);
		}
		return float3.zero;
	}

	private uint ApplyCheckTargetFilter(float3 position, float3 direction, uint ownerId)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		new ColliderBindFilterParamsExtend();
		int targetFilterId = _targetFilterId;
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, BulletEntityId, ownerId, position, BDUtils.NormalizeSafe(direction));
		if (_isOverrideRadius)
		{
			targetFilterContext.CustomRadius(_radius);
		}
		uint result = 0u;
		TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, targetFilterId, targetFilterContext, list);
		if (list.Count > 0)
		{
			result = list[0].ID;
		}
		list?.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
		return result;
	}
}
