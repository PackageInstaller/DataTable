using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Option;

public class ModuleOptionSubView : UIModule
{
	protected const string DETAILED_INFO_TITLE = "detailedInfoTitle";

	protected const string DETAILED_INFO_TITLE_E = "detailedInfoTitle_E";

	protected LTextMeshProUGUIBinderWrap<string> m_detailedInfoTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_detailedInfoTitleE;

	public override void BindComponent()
	{
		base.BindComponent();
		m_detailedInfoTitle = new LTextMeshProUGUIBinderWrap<string>("detailedInfoTitle", bind);
		m_detailedInfoTitleE = new LTextMeshProUGUIBinderWrap<string>("detailedInfoTitle_E", bind);
	}

	public override void Created()
	{
	}

	public void SetData(TDOptionData config)
	{
		if (!(config == default(TDOptionData)))
		{
			m_detailedInfoTitle.Value = config.optionclassification2Name.value;
			m_detailedInfoTitleE.Value = TDUiDecorateTable.GetValue(config.optionclassification2Name.value);
		}
	}
}
