using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellChatTipTab : UIModule
{
	private const string TAB_MENU = "tab_menu";

	private const string TXT_NAME1 = "txt_name1";

	private const string TXT_NAME2 = "txt_name2";

	private const string ITEM_ID = "item_id";

	private LTabItemBinderWrapInt m_tabMenu;

	private LTextMeshProUGUIBinderWrap<string> m_txtName1;

	private LTextMeshProUGUIBinderWrap<string> m_txtName2;

	private LTabItemBinderWrapInt m_itemId;

	private const string REDDOT_NORMAL = "reddotNormal";

	private RectTransform m_reddotNormal;

	private string m_RedDotKeyBubble;

	private string m_RedDotKeyBackground;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_tabMenu = new LTabItemBinderWrapInt("tab_menu", bind);
		m_txtName1 = new LTextMeshProUGUIBinderWrap<string>("txt_name1", bind);
		m_txtName2 = new LTextMeshProUGUIBinderWrap<string>("txt_name2", bind);
		m_itemId = new LTabItemBinderWrapInt("item_id", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		UnBindRedDotRenderer();
	}

	public void OnSetById(int id)
	{
		m_itemId.Value = id;
	}

	public void OnSetTab(ChatTipTabOptions options)
	{
		OnSetById(options.id);
		if (options.id == 1)
		{
			RefreshRedDotBubble();
		}
		else if (options.id == 2)
		{
			RefreshRedDotBackground();
		}
		m_txtName1.Value = options.tabName;
		m_txtName2.Value = options.tabName;
	}

	private void RefreshRedDotBubble()
	{
		m_RedDotKeyBubble = "FriendChatTipBubble";
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_RedDotKeyBubble, m_reddotNormal.gameObject);
	}

	private void RefreshRedDotBackground()
	{
		m_RedDotKeyBackground = "FriendChatTipBackground";
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_RedDotKeyBackground, m_reddotNormal.gameObject);
	}

	private void UnBindRedDotRenderer()
	{
		if (m_RedDotKeyBubble != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_RedDotKeyBubble);
		}
		if (m_RedDotKeyBackground != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_RedDotKeyBackground);
		}
	}
}
