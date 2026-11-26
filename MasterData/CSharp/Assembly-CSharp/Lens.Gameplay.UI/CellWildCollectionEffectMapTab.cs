using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;

namespace Lens.Gameplay.UI;

public class CellWildCollectionEffectMapTab : UIModule
{
	protected const string TAB_ID = "tabId";

	protected const string TXT_OFF_NAME = "txtOffName";

	protected const string TXT_ON_NAME = "txtOnName";

	protected const string ACTIVE_ON_LINE = "active_on_line";

	protected const string ACTIVE_OFF_LINE2 = "active_off_line2";

	protected LTabItemBinderWrapInt m_tabId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOffName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOnName;

	protected GameObjectBinderWrapBool m_activeOnLine;

	protected GameObjectBinderWrapBool m_activeOffLine2;

	protected const string TAB_ITEM = "tabItem";

	protected LTabItem m_tabItem;

	private int m_areaId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_tabId = new LTabItemBinderWrapInt("tabId", bind);
		m_txtOffName = new LTextMeshProUGUIBinderWrap<string>("txtOffName", bind);
		m_txtOnName = new LTextMeshProUGUIBinderWrap<string>("txtOnName", bind);
		m_activeOnLine = new GameObjectBinderWrapBool("active_on_line", bind);
		m_activeOffLine2 = new GameObjectBinderWrapBool("active_off_line2", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int index, int areaId, bool isEndIndex = false)
	{
		m_areaId = areaId;
		m_tabId.Value = areaId;
		TDArea data = TDBaseTable<TDAreaTable, TDArea, int>.GetData(m_areaId);
		string value = ((data.areaId != 0) ? data.areaName.value : "");
		m_txtOffName.Value = value;
		m_txtOnName.Value = value;
		m_activeOnLine.Value = !isEndIndex;
		m_activeOffLine2.Value = !isEndIndex;
	}
}
