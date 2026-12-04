using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class SummonedPositionSystem : ExecuteSystemBase<Game>
{
	public SummonedPositionSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, TransformPositionComponent>.value).AnyOfTags(1004);
	}

	protected override void Execute(Entity _entity)
	{
		float3 position = (GetWorld().GetEntityActor<IEntityActor>(_entity) as ITransformView).GetPosition();
		_entity.GetComponent<TransformPositionComponent>().LogicPosition = position;
		_entity.GetEntityActor<IEntityActor>();
		_entity.GetComponent<VelocityComponent>();
	}
}
