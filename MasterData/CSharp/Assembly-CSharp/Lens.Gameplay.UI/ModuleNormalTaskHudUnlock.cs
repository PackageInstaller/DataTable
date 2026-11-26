namespace Lens.Gameplay.UI;

public sealed class ModuleNormalTaskHudUnlock : ModuleTaskHudUnlock
{
	protected override bool ShowDungeonTask => false;

	public ModuleNormalTaskHudUnlock()
		: base("moduleTask")
	{
	}
}
