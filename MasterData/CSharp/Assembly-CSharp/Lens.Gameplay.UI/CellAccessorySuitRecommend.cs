using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAccessorySuitRecommend : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void InitCell(string content)
	{
		m_txtName.Value = content;
	}
}
