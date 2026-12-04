using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class WorldDirectionComponent : TComponent
{
	public Unit unit;

	protected override void OnDispose()
	{
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
	}

	public bool CheckDirection(EWorldDirection directionType, LVector2 worldPosition)
	{
		return (WorldDirectionUtil.GetDirectionByDirection(worldPosition - unit.pos) & directionType) != 0;
	}

	public EWorldDirection GetDirection(LVector2 worldPosition)
	{
		return WorldDirectionUtil.GetDirectionByDirection(worldPosition - unit.pos);
	}
}
