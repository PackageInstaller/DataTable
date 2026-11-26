using Azur.Gameplay.CommonSettle;

namespace Azur.Gameplay.UI;

public sealed class ModulePlayableCommonSettleFailOptions : UIModuleOptions
{
	public bool PlaySettleAudio;

	public EPlayableSettleStyle Style;

	public override void OnReset()
	{
		base.OnReset();
		Style = EPlayableSettleStyle.Default;
		PlaySettleAudio = false;
	}
}
