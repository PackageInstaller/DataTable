using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellAttUpgrate : UIModule
{
	protected const string TOGGLE_STATE = "toggle_state";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_ICON = "img_icon";

	protected const string ACTIVE_CURR_ATT = "active_currAtt";

	protected const string ACTIVE_ARROW_IMG = "active_arrowImg";

	protected const string TXT_CURR_ATT = "txt_currAtt";

	protected const string TXT_NEXT_ATT = "txt_nextAtt";

	protected LToggleBinderWrapBool m_toggleState;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_activeCurrAtt;

	protected GameObjectBinderWrapBool m_activeArrowImg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrAtt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextAtt;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleState = new LToggleBinderWrapBool("toggle_state", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_activeCurrAtt = new GameObjectBinderWrapBool("active_currAtt", bind);
		m_activeArrowImg = new GameObjectBinderWrapBool("active_arrowImg", bind);
		m_txtCurrAtt = new LTextMeshProUGUIBinderWrap<string>("txt_currAtt", bind);
		m_txtNextAtt = new LTextMeshProUGUIBinderWrap<string>("txt_nextAtt", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(CellAttUpgrateParams data, int index)
	{
		if (data != null)
		{
			m_toggleState.Value = index % 2 != 0;
			m_txtName.Value = data.name;
			if (data.attId > 0)
			{
				string[] icon = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(data.attId).icon;
				m_imgIcon.Value = ((icon != null && icon.Length != 0) ? icon[0] : string.Empty);
			}
			else
			{
				m_imgIcon.Value = string.Empty;
			}
			m_activeCurrAtt.Value = data.bCompare;
			m_activeArrowImg.Value = data.bCompare;
			m_txtCurrAtt.Value = data.curAttr;
			m_txtNextAtt.Value = data.nextAttr;
		}
	}
}
