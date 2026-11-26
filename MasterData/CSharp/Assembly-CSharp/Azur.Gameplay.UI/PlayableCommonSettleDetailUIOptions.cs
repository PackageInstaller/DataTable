using Azur.Gameplay.CommonSettle;

namespace Azur.Gameplay.UI;

public class PlayableCommonSettleDetailUIOptions : UIModuleOptions
{
	public PlayableCommonSettleDetailData Data;

	public override void OnReset()
	{
		base.OnReset();
		Data = default;
	}
}
