namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSetActiveSimpleAction : WorldItemSimpleActionBase<WorldItemSetActiveSimpleActionConfig>
{
	protected override void OnExecute(WorldItemSetActiveSimpleActionConfig config)
	{
		gameObject.SetActive(config.isActive);
	}
}
