using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRogueRecommendItem : UIModule
{
	private const string TXT_RECOMMEND = "txt_recommend";

	private const string TXT_RECOMMENDVALUE = "txt_recommendValue";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommend;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRecommendValue;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtRecommend = new LTextMeshProUGUIBinderWrap<string>("txt_recommend", bind);
		m_txtRecommendValue = new LTextMeshProUGUIBinderWrap<string>("txt_recommendValue", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void Refresh(int id)
	{
	}
}
