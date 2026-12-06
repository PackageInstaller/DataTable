namespace GameLogic.UI;

public class UIComponent_CatalogContext : UIComponentBase
{
	public UILabel uiLabel_title;

	public UILabel uiLabel_context;

	public override void Reset()
	{
	}

	public void RefreshData(string title, string content)
	{
		uiLabel_title.text = title;
		uiLabel_context.text = content;
	}

	public void Show(float delay)
	{
	}
}
