using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellEntries : UIModule
{
	private const string CELL_ROOT = "cell_root";

	private const string CELL_ICON = "cell_icon";

	private GameObjectBinderWrapBool m_cellRoot;

	private LImageBinderWrap<string> m_cellIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellRoot = new GameObjectBinderWrapBool("cell_root", bind);
		m_cellIcon = new LImageBinderWrap<string>("cell_icon", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string iconPath)
	{
		bool flag = !string.IsNullOrEmpty(iconPath);
		m_cellRoot.Value = flag;
		m_cellIcon.Value = (flag ? iconPath : string.Empty);
	}
}
