using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellAbbysLevelConditionItem : UIModule
{
	private const string TGGOLE_CODITION = "toggle_condition";

	private const string TXT_NAME = "txt_name";

	private const string TXT_NAME_GRAY = "txt_nameGray";

	private LToggleBinderWrapBool m_toggleCondition;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameGray;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleCondition = new LToggleBinderWrapBool("toggle_condition", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameGray = new LTextMeshProUGUIBinderWrap<string>("txt_nameGray", bind);
	}

	public override void Created()
	{
	}

	public void OnRefreshUI(bool isOn, string name)
	{
		m_toggleCondition.Value = isOn;
		m_txtName.Value = name;
		m_txtNameGray.Value = name;
	}
}
