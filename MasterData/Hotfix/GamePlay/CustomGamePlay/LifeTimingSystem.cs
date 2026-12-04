using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LifeTimingSystem : ExecuteSystemBase<Game>
{
	public LifeTimingSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(14).NoneOfTags(17);
	}

	protected override void Execute(Entity _entity)
	{
		LifeTimingComponent component = _entity.GetComponent<LifeTimingComponent>();
		float num = GetWorld().ConstantCommandFrameInterval * (float)GetWorld().CommandFrame;
		if (component.CreateTime + component.LifeTime < num)
		{
			_entity.RemoveTag(14);
			_entity.AddTag(17);
		}
	}
}
