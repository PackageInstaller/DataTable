using UnityEngine.Events;

namespace Azur.Gameplay.CommonSettle;

public readonly struct PlayableSuccessSettlePageOptions(PlayableCommonSettleSuccessData successData, EPlayableCommonSettleDetailType detailType = EPlayableCommonSettleDetailType.None, PlayableCommonSettleDetailData detailData = default(PlayableCommonSettleDetailData), UnityAction exitAction = null, UnityAction restartAction = null, UnityAction closeAction = null, EPlayableSettleStyle style = EPlayableSettleStyle.Default)
{
	public readonly PlayableCommonSettleSuccessData SuccessData = successData;

	public readonly EPlayableCommonSettleDetailType DetailType = detailType;

	public readonly PlayableCommonSettleDetailData DetailData = detailData;

	public readonly UnityAction ExitAction = exitAction;

	public readonly UnityAction RestartAction = restartAction;

	public readonly UnityAction CloseAction = closeAction;

	public readonly EPlayableSettleStyle Style = style;
}
