using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI.Scenario;

public class CellRaisingTipMood : UIModule
{
	protected const string IMG_BG = "img_bg";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_DETAIL = "txt_detail";

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
	}

	public override void Created()
	{
	}

	public void SetMoodID(int moodID)
	{
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetData(moodID);
		if (data != null)
		{
			m_imgBg.Value = data.iconBg[0];
			m_imgIcon.Value = data.iconEmoji[0];
			m_txtDetail.Value = data.moodDesc.value;
		}
	}
}
