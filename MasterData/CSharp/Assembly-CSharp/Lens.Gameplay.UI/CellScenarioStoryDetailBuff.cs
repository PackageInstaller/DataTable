using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioStoryDetailBuff : UIModule
{
	private const string TXT_BUFF_DESC = "txtBuffDesc";

	private const string TXT_BUFF_DETAIL = "txtBuffDetail";

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuffDetail;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBuffDesc = new LTextMeshProUGUIBinderWrap<string>("txtBuffDesc", bind);
		m_txtBuffDetail = new LTextMeshProUGUIBinderWrap<string>("txtBuffDetail", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string name)
	{
		m_txtBuffDetail.Value = name;
	}
}
