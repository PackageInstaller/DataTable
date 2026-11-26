using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class ModuleNetCheckList : UIModule
{
	protected const string L_CONTENT = "LContent";

	protected const string SCROLL_CHECK_LIST = "scroll_checkList";

	protected LList m_lcontent;

	protected LScrollView m_scrollCheckList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_lcontent = bind.GetComponent<LList>("LContent");
		m_scrollCheckList = bind.GetComponent<LScrollView>("scroll_checkList");
	}

	public override void Created()
	{
		m_lcontent.totalCount = 4;
		m_lcontent.ReloadData();
	}
}
