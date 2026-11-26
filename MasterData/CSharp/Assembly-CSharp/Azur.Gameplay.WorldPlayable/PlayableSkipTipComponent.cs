using Azur.Gameplay.SkipTip;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableSkipTipComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.SkipTip;

	public override bool removeWhenPlayableNodeDispose => true;

	public void SetVisible(bool visible)
	{
		PlayableSkipTipUIOptions playableSkipTipUIOptions = ClassManager.Get<PlayableSkipTipUIOptions>();
		playableSkipTipUIOptions.visible = visible;
		UpdateModuleData(playableSkipTipUIOptions);
	}

	public void ShowSkipTip(PlayableSkipTipUIOptions option)
	{
		option.visible = true;
		UpdateModuleData(option);
	}
}
