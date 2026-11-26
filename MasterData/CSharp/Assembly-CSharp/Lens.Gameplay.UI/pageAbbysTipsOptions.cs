using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class pageAbbysTipsOptions : UIOptions
{
	public string title;

	public string content;

	public override void OnReset()
	{
		base.OnReset();
		title = string.Empty;
		content = string.Empty;
	}
}
