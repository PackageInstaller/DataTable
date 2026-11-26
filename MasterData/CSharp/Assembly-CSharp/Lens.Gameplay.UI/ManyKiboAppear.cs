using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ManyKiboAppear : UIModule
{
	private const string TXT_DESC = "txtDesc";

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txtDesc", bind);
	}

	public override void Created()
	{
		gameObject.SetActive(value: false);
	}

	public void SetDataContent(ManyKiboAppearData data)
	{
		m_txtDesc.Value = TDWordsTable.Get("ui_kibo_area_tips_06");
	}
}
