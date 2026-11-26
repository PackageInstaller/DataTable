using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleSubillustratedhandbookBase : UIModule, IEscSystem, IUISystem
{
	public override void Created()
	{
	}

	public void RefreshData(string enterKey, UIOptions uiOptions = null)
	{
	}

	private void OnEnterBtnClick()
	{
	}

	public void OnEsc()
	{
		OnQuitBtnClick();
	}

	private void OnQuitBtnClick()
	{
	}
}
