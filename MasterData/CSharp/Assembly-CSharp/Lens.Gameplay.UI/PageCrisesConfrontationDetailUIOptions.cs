using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageCrisesConfrontationDetailUIOptions : UIOptions
{
	public int ConfigId;

	public override void OnReset()
	{
		base.OnReset();
		ConfigId = 0;
	}
}
