using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSoulEssenceLvupItem : UIModule
{
	protected const string ACTIVE_ICON = "active_icon";

	protected const string TOGGLE_STATE = "toggle_state";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_CUR_ATT = "txt_curAtt";

	protected const string TXT_NEXT_ATT = "txt_nextAtt";

	protected GameObjectBinderWrapBool m_activeIcon;

	protected LToggleBinderWrapBool m_toggleState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurAtt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextAtt;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
		m_toggleState = new LToggleBinderWrapBool("toggle_state", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtCurAtt = new LTextMeshProUGUIBinderWrap<string>("txt_curAtt", bind);
		m_txtNextAtt = new LTextMeshProUGUIBinderWrap<string>("txt_nextAtt", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(CellSoulEssenceLvupItemParams row)
	{
		if (row != null)
		{
			m_activeIcon.Value = row.activeIcon;
			m_toggleState.Value = row.toggleState;
			m_txtName.Value = row.name;
			m_imgIcon.Value = row.icon;
			m_txtCurAtt.Value = row.curAtt;
			m_txtNextAtt.Value = row.nextAtt;
		}
	}
}
