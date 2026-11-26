using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioDayChangeDay : UIModule
{
	private const string IMG_ICON = "img_icon";

	private LImageBinderWrap<string> m_imgIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
	}
}
