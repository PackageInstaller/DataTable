using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellRaisingTipActorMood : UIModule
{
	protected const string IMG_BG = "img_bg";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_DESC = "txt_desc";

	protected LImageBinderWrap<string> m_imgBg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
	}

	public override void Created()
	{
	}

	public void Init(int moodCfgId)
	{
		TDGameEventsCulMood data = TDBaseTable<TDGameEventsCulMoodTable, TDGameEventsCulMood, int>.GetData(moodCfgId);
		if (data != null)
		{
			if (data.iconBg != null && data.iconBg.Length != 0)
			{
				m_imgBg.Value = data.iconBg[0];
			}
			if (data.iconEmoji != null && data.iconEmoji.Length != 0)
			{
				m_imgIcon.Value = data.iconEmoji[0];
			}
			m_txtDesc.Value = data.moodDesc.value;
		}
	}
}
