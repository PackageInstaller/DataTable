namespace Lens.Gameplay.UI;

public sealed class ModuleDungeonTaskHudUnlock : ModuleTaskHudUnlock
{
	protected override bool ShowDungeonTask => true;

	public ModuleDungeonTaskHudUnlock()
		: base("dungeonTask")
	{
	}
}
