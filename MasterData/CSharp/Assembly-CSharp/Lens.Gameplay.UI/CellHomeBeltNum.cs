using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellHomeBeltNum : UIModule
{
	private LTabItem m_tabItem;

	public override void Created()
	{
		InitBindComponents();
	}

	public void OnAdded(CellHomeBeltNumReloadData cellHomeBeltNumReloadData)
	{
		m_tabItem.id = cellHomeBeltNumReloadData.TabId;
	}

	public void InitBindComponents()
	{
		m_tabItem = gameObject.GetComponent<LTabItem>();
	}
}
