using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterTipSelected : UIModule
{
	private const string TXT_NAME = "txt_name";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void SetData(ModuleAccessorySmeltingSortFilter.FilterElementData data)
	{
		m_txtName.Value = data.Name;
	}
}
