using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class EntityInstanceManagerSystem : ExecuteSystemBase<Game>
{
	public EntityInstanceManagerSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		GetWorld().GetSingletonComponent<EntityInstanceComponent>().FrameDeadEntitySet.Clear();
	}
}
