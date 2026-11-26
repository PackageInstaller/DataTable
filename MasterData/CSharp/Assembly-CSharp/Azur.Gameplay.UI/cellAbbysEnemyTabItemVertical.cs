using Azur.Gameplay.Table;
using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class cellAbbysEnemyTabItemVertical : UIModule
{
	private const string TEXT_OFF_NAME = "text_off_name";

	private const string TEXT_ON_NAME = "text_on_name";

	private const string TABID = "tab_id";

	private LTextMeshProUGUIBinderWrap<string> m_textOffName;

	private LTextMeshProUGUIBinderWrap<string> m_textOnName;

	private LTabItemBinderWrapInt m_tabId;

	private const string TAB_ITEM = "tabItem";

	private LTabItem m_tabItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textOffName = new LTextMeshProUGUIBinderWrap<string>("text_off_name", bind);
		m_textOnName = new LTextMeshProUGUIBinderWrap<string>("text_on_name", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
	}

	public override void Created()
	{
		m_tabItem.Group = gameObject.transform.parent.GetComponent<LTabGroup>();
	}

	public void OnInit(int tabId)
	{
		m_textOffName.Value = TDWordsTable.Get("cell_abbys_enemy_tab_room_1", tabId + 1);
		m_textOnName.Value = TDWordsTable.Get("cell_abbys_enemy_tab_room_2", tabId + 1);
		m_tabId.Value = tabId;
	}

	public int OnGetTabId()
	{
		return m_tabId.Value;
	}
}
