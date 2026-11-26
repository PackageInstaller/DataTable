using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustWeeklyBossRecommandIcon : UIModule
{
	private const string IMG_RECOMMAND = "img_recommand";

	private LImageBinderWrap<string> m_image_recommand;

	public override void BindComponent()
	{
		base.BindComponent();
		m_image_recommand = new LImageBinderWrap<string>("img_recommand", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public void SetData(string imgPath)
	{
		m_image_recommand.Value = imgPath;
	}
}
