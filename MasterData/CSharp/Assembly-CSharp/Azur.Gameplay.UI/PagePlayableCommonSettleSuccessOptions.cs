using Azur.Gameplay.CommonSettle;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public sealed class PagePlayableCommonSettleSuccessOptions : UIOptions
{
	public PlayableCommonSettleSuccessData SuccessData;

	public EPlayableCommonSettleDetailType DetailType;

	public PlayableCommonSettleDetailData DetailData;

	public EPlayableSettleStyle Style;

	public UnityAction ExitAction;

	public UnityAction RestartAction;

	public UnityAction CloseAction;

	public UnityAction PageClosedAction;

	public override void OnReset()
	{
		base.OnReset();
		Style = EPlayableSettleStyle.Default;
		SuccessData = default;
		DetailType = EPlayableCommonSettleDetailType.None;
		DetailData = default;
		ExitAction = null;
		RestartAction = null;
		CloseAction = null;
		PageClosedAction = null;
	}
}
