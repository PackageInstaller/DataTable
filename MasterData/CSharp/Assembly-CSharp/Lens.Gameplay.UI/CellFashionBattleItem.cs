using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellFashionBattleItem : UIModule
{
	private const string TXT_TITLE = "txt_title";

	private const string IMG_SHOW = "img_show";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LImageBinderWrap<string> m_imgShow;

	private string m_img;

	private string m_title;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_imgShow = new LImageBinderWrap<string>("img_show", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string img, string title = "")
	{
		m_img = img;
		m_imgShow.Value = m_img;
		if (title != "")
		{
			m_title = title;
			m_txtTitle.Value = m_title;
		}
	}
}
