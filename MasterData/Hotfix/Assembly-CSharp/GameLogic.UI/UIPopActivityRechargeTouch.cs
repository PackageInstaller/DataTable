using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.UI;

public class UIPopActivityRechargeTouch : UserTouchSensor
{
	private Ctrl_ActivityRecharge _ctrl;

	private void Start()
	{
		RegisterSwipeAction((float swipeX) =>
		{
			if (swipeX > 0f)
			{
				_ctrl?.RP_SwitchPage(-1);
			}
			else
			{
				_ctrl?.RP_SwitchPage(1);
			}
			swipping = false;
		}, null);
	}

	public void Init()
	{
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityRecharge>();
	}
}
