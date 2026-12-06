using Framework.Helper;
using Framework.Signal;

namespace GameLogic.UI;

public class StartButton : ButtonBase
{
	protected override void DoClick(bool isPressed)
	{
		if (!isPressed)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__KeyRelease>()?.Invoke(0, (int)button);
		}
	}
}
