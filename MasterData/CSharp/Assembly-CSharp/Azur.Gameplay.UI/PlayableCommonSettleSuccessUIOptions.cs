using Azur.Gameplay.CommonSettle;

namespace Azur.Gameplay.UI;

public sealed class PlayableCommonSettleSuccessUIOptions : UIModuleOptions
{
	public PlayableCommonSettleSuccessData Data;

	public EPlayableSettleStyle Style;

	public override void OnReset()
	{
		base.OnReset();
		Style = EPlayableSettleStyle.Default;
		Data = default;
	}
}
