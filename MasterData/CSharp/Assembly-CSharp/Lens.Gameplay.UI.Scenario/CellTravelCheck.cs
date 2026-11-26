using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Scenario;

public class CellTravelCheck : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_VALUE = "txt_value";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtValue;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtValue = new LTextMeshProUGUIBinderWrap<string>("txt_value", bind);
	}

	public override void Created()
	{
	}

	public void SetName(string name)
	{
		m_txtName.Value = name;
	}

	public void SetValue(string value)
	{
		m_txtValue.Value = value;
	}
}
