using UnityEngine.Events;

namespace Azur.Gameplay.CommonSettle;

public readonly struct PlayableFailSettlePageOptions(bool playSettleAudio = false, UnityAction exitAction = null, UnityAction restartAction = null, UnityAction closeAction = null, EPlayableSettleStyle style = EPlayableSettleStyle.Default)
{
	public readonly bool PlaySettleAudio = playSettleAudio;

	public readonly UnityAction ExitAction = exitAction;

	public readonly UnityAction RestartAction = restartAction;

	public readonly UnityAction CloseAction = closeAction;

	public readonly EPlayableSettleStyle Style = style;
}
