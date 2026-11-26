using Azur.Gameplay.CommonSettle;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public sealed class PagePlayableCommonSettleFailOptions : UIOptions
{
	public bool PlaySettleAudio;

	public EPlayableSettleStyle Style;

	public UnityAction ExitAction;

	public UnityAction RestartAction;

	public UnityAction PageClosedAction;

	public override void OnReset()
	{
		base.OnReset();
		Style = EPlayableSettleStyle.Default;
		PlaySettleAudio = false;
		ExitAction = null;
		RestartAction = null;
		PageClosedAction = null;
	}
}
