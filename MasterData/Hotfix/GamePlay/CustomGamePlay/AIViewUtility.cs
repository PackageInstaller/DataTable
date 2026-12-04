using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class AIViewUtility
{
	public const string HeadSocketName = "Head";

	public const string RootSocketName = "Root";

	public static float GetRadius(Entity entity)
	{
		float result = 0f;
		if (entity != null)
		{
			result = (entity.GetEntityActor<IEntityActor>() as IColliderDetail).GetRadius();
		}
		return result;
	}

	public static float GetCrouchEyeHeight(Entity entity)
	{
		return GetCenterHeight(entity) / 2f;
	}

	public static float GetEyeHeight(Entity entity)
	{
		return GetHeight(entity) * 0.9f;
	}

	public static float GetUIHeight(Entity entity, bool tryUseViewProxy = false)
	{
		return GetHeight(entity, tryUseViewProxy) - 0.4f;
	}

	public static float GetCenterHeight(Entity entity)
	{
		return GetHeight(entity) * 0.5f;
	}

	public static float3 GetCenter(Entity entity)
	{
		return GetFoot(entity) + new float3(0f, GetCenterHeight(entity), 0f);
	}

	public static float3 GetFoot(Entity entity)
	{
		if (entity == null)
		{
			return float3.zero;
		}
		return entity.GetComponent<TransformPositionComponent, Game>()?.LogicPosition ?? float3.zero;
	}

	public static float3 GetEyeHeightPoint(Entity entity)
	{
		float height = GetHeight(entity);
		return GetFoot(entity) + new float3(0f, height * 0.9f, 0f);
	}

	public static float GetHeight(Entity entity, bool tryUseViewProxy = false)
	{
		float result = 1f;
		if (entity != null && entity.GetEntityActor<IEntityActor>() is IColliderDetail colliderDetail)
		{
			result = colliderDetail.GetHeight();
		}
		return result;
	}

	public static float GetDistance(Entity entityA, Entity entityB)
	{
		if (entityA == null || entityB == null)
		{
			return 0f;
		}
		float3 x = ((!(entityA.GetEntityActor<IEntityActor>() is ITransformView transformView)) ? entityA.GetComponent<TransformPositionComponent, Game>().LogicPosition : transformView.GetPosition());
		float3 y = ((!(entityB.GetEntityActor<IEntityActor>() is ITransformView transformView2)) ? entityB.GetComponent<TransformPositionComponent, Game>().LogicPosition : transformView2.GetPosition());
		return math.distance(x, y);
	}

	public static float3 GetCenterPosition(Entity entity)
	{
		return GetEntityPositionByRate(entity, 0.5f);
	}

	public static float3 GetAttackPosition(Entity entity)
	{
		return GetEntityPositionByRate(entity, 0.75f);
	}

	public static float3 GetEntityPositionByRate(Entity entity, float heightRate)
	{
		if (entity == null)
		{
			return float3.zero;
		}
		float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		logicPosition += GetHeight(entity) * heightRate * float3.up;
		if (entity.HasTag(1003))
		{
			MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
			if (component != null)
			{
				logicPosition += new float3(0f, component.TypeInfo.PrefabYOffset, 0f);
			}
		}
		return logicPosition;
	}
}
