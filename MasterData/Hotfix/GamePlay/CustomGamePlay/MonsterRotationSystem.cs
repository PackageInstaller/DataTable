using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class MonsterRotationSystem : ExecuteSystemBase<Game>
{
	public MonsterRotationSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1003);
	}

	protected override void Execute(Entity entity)
	{
		if (!LevelUtils.ChecKWorldValid(GetWorld()))
		{
			return;
		}
		ITransformView transformView = (ITransformView)GetWorld().GetEntityActor<IEntityActor>(entity);
		if (transformView != null)
		{
			quaternion rotation = transformView.GetRotation();
			TransformRotationComponent component = entity.GetComponent<TransformRotationComponent>();
			if (component != null)
			{
				component.LogicRotation = math.degrees(rotation.ToEular());
				transformView.SetRotation(rotation);
			}
		}
	}
}
