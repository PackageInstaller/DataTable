using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellPamiMenuTab : UIModule
{
	private const string TAB_MENU = "tab_menu";

	private const string TXT_NAME1 = "txt_name1";

	private const string TXT_NAME2 = "txt_name2";

	private const string RED_DOT = "reddot";

	protected BinderWrap<int> p_tabMenu;

	protected BinderWrap2<string> p_textName;

	protected BinderWrap<bool> p_redDot;

	public int menuId => p_tabMenu.value;

	public bool isRed => p_redDot.value;

	public override void BindComponent()
	{
		base.BindComponent();
		p_tabMenu = new BinderWrap<int>("tab_menu", bind);
		p_textName = new BinderWrap<string>("txt_name1", bind).AddBind("txt_name2", bind);
		p_redDot = new BinderWrap<bool>("reddot", bind);
	}

	public override void Created()
	{
	}

	public void SetMenuData(TDPamiLetterCategory menu)
	{
		p_tabMenu.value = menu.id;
		p_textName.value = menu.name.value;
		p_redDot.value = PamiMailManager.ShowCategoryRedDot(menu.id);
	}
}
