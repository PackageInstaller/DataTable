using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.FleeRun;

public class FleeRunResetComponent : PlayableUnitComponent
{
	public override bool removeWhenPlayableNodeDispose => false;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}
}
