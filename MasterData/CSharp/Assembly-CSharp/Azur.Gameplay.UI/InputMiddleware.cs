using Lens.Framework.Managers;

namespace Azur.Gameplay.UI;

public class InputMiddleware : IMiddleware
{
	public void Initialize()
	{
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
	}

	public void TrySetAllPlayerInput(bool isEnable)
	{
		InputManager.TrySetPlayerInput(isEnable);
	}
}
