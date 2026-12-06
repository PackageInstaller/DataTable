using Framework.Helper;
using Framework.Signal;

namespace GameLogic.UI;

public class UI_CameraFocus : UIBase
{
	private static readonly string ANIM_FOCUS = "Focus";

	private static readonly float FOCUS_SMOOTH_DEFAULT = 3f;

	private static readonly float FOCUS_TIME_DEFAULT = -1f;

	private bool _focus;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial_Combat_FocusOn>(CallBack_FocusOn);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial_Combat_FocusOn>(CallBack_FocusOn);
		if (_focus)
		{
			_focus = false;
			SetAnimState(ANIM_FOCUS, val: false);
			Singleton<SignalManager>.Get().Find<Signal_World__CameraLagChange>()?.Invoke(0f, FOCUS_SMOOTH_DEFAULT, FOCUS_TIME_DEFAULT);
		}
	}

	private void CallBack_FocusOn(float lag, float smooth)
	{
		_focus = lag != 0f;
		SetAnimState(ANIM_FOCUS, _focus);
		Singleton<SignalManager>.Get().Find<Signal_World__CameraLagChange>()?.Invoke(lag, smooth, FOCUS_TIME_DEFAULT);
	}
}
