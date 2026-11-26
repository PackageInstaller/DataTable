using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class CellGachaGfit : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string CELL_GACHA_GFIT = "cellGachaGfit";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTabItemBinderWrapInt m_cellGachaGfit;

	protected const string TAB_GIFT = "tab_gift";

	protected LTabItem m_tabGift;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabGift = bind.GetComponent<LTabItem>("tab_gift");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_cellGachaGfit = new LTabItemBinderWrapInt("cellGachaGfit", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetData(string icon, int tabIndex, LTabGroup tabGroup)
	{
		m_imgIcon.Value = icon;
		m_cellGachaGfit.Value = tabIndex;
		m_tabGift.Group = tabGroup;
	}

	public void SetContent(string content)
	{
	}
}
