using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Azur.Gameplay.CommonSettle;

public class PlayableCommonSettleUIOptions : UIModuleOptions
{
	public UnityAction SuccessAction;

	public UnityAction FailAction;

	public UnityAction ResetAction;

	public bool IsSuccess;

	public bool PlaySettleAudio;

	public float CompleteUICloseDelay;

	public int StarCount;

	public int PrevStarCount;

	public EPlayableSettleStyle Style;

	public override void OnReset()
	{
		base.OnReset();
		Style = EPlayableSettleStyle.Default;
		SuccessAction = null;
		FailAction = null;
		ResetAction = null;
		IsSuccess = false;
		PlaySettleAudio = false;
		CompleteUICloseDelay = 0f;
		StarCount = 0;
		PrevStarCount = 0;
	}
}
