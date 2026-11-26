using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleStandBy : UIModule
{
	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
		gameObject.SetActive(value: false);
	}

	public override void OnClose()
	{
	}
}
