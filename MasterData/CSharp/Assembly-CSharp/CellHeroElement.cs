using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

public class CellHeroElement : UIModule
{
	private const string IMG_ELEMENT = "img_element";

	private LImageBinderWrap<string> m_imgElement;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgElement = new LImageBinderWrap<string>("img_element", bind);
	}

	public override void Created()
	{
	}

	public void SetData(TDElementType element)
	{
		if (!(element == null) && element.elementIcon.Length >= 3)
		{
			m_imgElement.Value = element.elementIcon[2];
		}
	}
}
