using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEffectPlaySimpleAction : WorldItemSimpleActionBase<WorldItemEffectPlaySimpleActionConfig>
{
	protected override void OnExecute(WorldItemEffectPlaySimpleActionConfig config)
	{
		ItemEffectControl component = gameObject.GetComponent<ItemEffectControl>();
		if (component != null && config.isPlay && !gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		if (component != null && !config.isPlay && component.ReleaseEffectAndDeactivate())
		{
			return;
		}
		EffectControl effectControl = ((component != null) ? component.EffectControl : null);
		if (effectControl == null)
		{
			effectControl = gameObject.GetComponent<EffectControl>();
		}
		if (effectControl == null)
		{
			effectControl = gameObject.GetComponentInChildren<EffectControl>();
			if (effectControl == null)
			{
				if (component != null && !config.isPlay)
				{
					gameObject.SetActive(value: false);
				}
				return;
			}
		}
		if (config.isPlay)
		{
			effectControl.ResetFadeState();
			((IEffect)effectControl).Play();
		}
		else
		{
			((IEffect)effectControl).ToFree();
		}
	}
}
