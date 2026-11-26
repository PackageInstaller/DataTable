using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellCommonTab : UIModule
{
	private const string TXT_BTN = "txt_btn";

	private const string TXT_BTN_NORMAL = "txt_btnNormal";

	private const string TXT_BTN_E = "txt_btnE";

	private const string TXT_BTN_E_NORMAL = "txt_btnENormal";

	private const string TAB_ID = "tab_id";

	private LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnNormal;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnE;

	private LTextMeshProUGUIBinderWrap<string> m_txtBtnEnormal;

	private LTabItemBinderWrapInt m_tabId;

	private const string REDDOT = "reddot";

	private const string RECT_TAB = "rect_tab";

	private RectTransform m_reddot;

	private RectTransform m_rectTab;

	private LTabItem lTabItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_rectTab = bind.GetComponent<RectTransform>("rect_tab");
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_txtBtnNormal = new LTextMeshProUGUIBinderWrap<string>("txt_btnNormal", bind);
		m_txtBtnE = new LTextMeshProUGUIBinderWrap<string>("txt_btnE", bind);
		m_txtBtnEnormal = new LTextMeshProUGUIBinderWrap<string>("txt_btnENormal", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
	}

	public override void Created()
	{
		lTabItem = m_rectTab.GetComponent<LTabItem>();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void SetContent(string btnName, string decorateStr, int tabId, LTabGroup tabGroup)
	{
		m_txtBtn.Value = btnName;
		m_txtBtnNormal.Value = btnName;
		m_txtBtnE.Value = decorateStr;
		m_txtBtnEnormal.Value = decorateStr;
		m_tabId.Value = tabId;
		lTabItem.Group = tabGroup;
	}
}
