namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSetTransformSimpleAction : WorldItemSimpleActionBase<WorldItemSetTransformSimpleActionConfig>
{
	protected override void OnExecute(WorldItemSetTransformSimpleActionConfig config)
	{
		if (config.applyPosition)
		{
			transform.localPosition = config.localPosition;
		}
		if (config.applyRotation)
		{
			transform.localEulerAngles = config.localEulerAngles;
		}
	}
}
