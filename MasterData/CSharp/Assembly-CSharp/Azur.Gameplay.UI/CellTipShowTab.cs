namespace Azur.Gameplay.UI;

public class CellTipShowTab : UIModule
{
	private const string ICON = "icon";

	private const string TITLE = "title";

	private LImageBinderWrap<string> m_icon;

	private LTextBinderWrap<string> m_title;

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_title = new LTextBinderWrap<string>("title", bind);
	}

	public override void Created()
	{
	}

	public void InitData(string path, string title)
	{
		m_icon.Value = path;
		m_title.Value = title;
	}
}
