using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageChatTip")]
public class PageChatTip : Page
{
	private const string BTN_CLOSE = "btn_close";

	private const string ON_SELECT_CHAT_TIP_TYPE_TAB = "onSelectChatTipTypeTab";

	private const string CUR_SELECT_TAD_CHAT_TYPE_TAB = "cur_select_tad_chat_type_tab";

	private const string MODULE_BUBBLE_INFO = "moduleBubbleInfo";

	private const string MODULE_BACKGROUND_INFO = "moduleBackgroundInfo";

	private const string BTN_LOCK = "btn_lock";

	private const string BTN_USING = "btn_using";

	private const string BTN_CANCEL = "btn_cancel";

	private const string BTN_CONFIRM = "btn_confirm";

	private const string GO_LOCK = "go_lock";

	private const string GO_USING = "go_using";

	private const string GO_CANCEL = "go_cancel";

	private const string GO_CONFIRM = "go_confirm";

	private const string GO_BUBBLE_INFO = "go_BubbleInfo";

	private const string GO_BACKGROUND_INFO = "go_BackgroundInfo";

	private const string BTN_BG = "btn_bg";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectChatTipTypeTab;

	private LTabGroupBinderWrapInt m_curSelectTadChatTypeTab;

	private UIBindingBinderWrap<ModuleChatBubbleInfo> m_moduleBubbleInfo;

	private UIBindingBinderWrap<ModuleChatBackgroundInfo> m_moduleBackgroundInfo;

	private LButtonBinderWrap<UnityAction> m_btnLock;

	private LButtonBinderWrap<UnityAction> m_btnUsing;

	private LButtonBinderWrap<UnityAction> m_btnCancel;

	private LButtonBinderWrap<UnityAction> m_btnConfirm;

	private GameObjectBinderWrapBool m_goLock;

	private GameObjectBinderWrapBool m_goUsing;

	private GameObjectBinderWrapBool m_goCancel;

	private GameObjectBinderWrapBool m_goConfirm;

	private GameObjectBinderWrapBool m_goBubbleInfo;

	private GameObjectBinderWrapBool m_goBackgroundInfo;

	private LButtonBinderWrap<UnityAction> m_btnBg;

	private const string LIST_TYPE_GROUP = "list_typeGroup";

	private LList m_listTypeGroup;

	private int m_tabId;

	private TableComponent<CellChatTipTab> m_tableTab;

	private List<int> m_tabIdLst = new List<int>();

	private ChatStore m_chatStore => StoreManager.GetStore<ChatStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTypeGroup = bind.GetComponent<LList>("list_typeGroup");
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_onSelectChatTipTypeTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectChatTipTypeTab", bind);
		m_curSelectTadChatTypeTab = new LTabGroupBinderWrapInt("cur_select_tad_chat_type_tab", bind);
		m_moduleBubbleInfo = new UIBindingBinderWrap<ModuleChatBubbleInfo>("moduleBubbleInfo", bind, this);
		m_moduleBackgroundInfo = new UIBindingBinderWrap<ModuleChatBackgroundInfo>("moduleBackgroundInfo", bind, this);
		m_btnLock = new LButtonBinderWrap<UnityAction>("btn_lock", bind);
		m_btnUsing = new LButtonBinderWrap<UnityAction>("btn_using", bind);
		m_btnCancel = new LButtonBinderWrap<UnityAction>("btn_cancel", bind);
		m_btnConfirm = new LButtonBinderWrap<UnityAction>("btn_confirm", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goUsing = new GameObjectBinderWrapBool("go_using", bind);
		m_goCancel = new GameObjectBinderWrapBool("go_cancel", bind);
		m_goConfirm = new GameObjectBinderWrapBool("go_confirm", bind);
		m_goBubbleInfo = new GameObjectBinderWrapBool("go_BubbleInfo", bind);
		m_goBackgroundInfo = new GameObjectBinderWrapBool("go_BackgroundInfo", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBubbleInfo.Dispose();
		m_moduleBackgroundInfo.Dispose();
	}

	public override void Created()
	{
		m_tableTab = AddComponent<TableComponent<CellChatTipTab>>();
		m_btnClose.Add = OnClickClose;
		m_btnConfirm.Add = OnClickConfirm;
		m_btnLock.Add = OnClickLock;
		m_btnUsing.Add = OnClickUsing;
		m_btnCancel.Add = OnClickClose;
		m_btnBg.Add = OnClickClose;
		m_onSelectChatTipTypeTab.Add = OnSelectTabId;
		LList listTypeGroup = m_listTypeGroup;
		listTypeGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTypeGroup.onAddHandler, new Action<GameObject, int, bool>(SetTypeGroup));
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_tabIdLst.Clear();
		foreach (KeyValuePair<int, TDChatSettingTab> item in TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>.GetInstance())
		{
			TDChatSettingTab value = item.Value;
			m_tabIdLst.Add(value.id);
		}
		m_listTypeGroup.totalCount = m_tabIdLst.Count;
		m_listTypeGroup.ReloadData();
		m_moduleBubbleInfo.Value.OnChangeBubble(OnBubbleChangeById);
		m_moduleBackgroundInfo.Value.OnChangeBackground(OnBackgroundChangeById);
		gameObject.GetComponent<UINavigationBinding>()?.SetSkipAutoSubmitOnRestoreSelected(skip: true);
		m_curSelectTadChatTypeTab.Value = m_tabIdLst.get_Item(0);
	}

	public override void OnClose()
	{
		base.OnClose();
		LuaShitManager.L_ChatStore.DoAction("call", "chatStore_refreshChatMessageBubbleOrBg");
		m_btnClose.Remove = OnClickClose;
		m_btnConfirm.Remove = OnClickConfirm;
		m_btnLock.Remove = OnClickLock;
		m_btnUsing.Remove = OnClickUsing;
		m_btnCancel.Remove = OnClickClose;
		m_btnBg.Remove = OnClickClose;
		LList listTypeGroup = m_listTypeGroup;
		listTypeGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTypeGroup.onAddHandler, new Action<GameObject, int, bool>(SetTypeGroup));
		m_onSelectChatTipTypeTab.Remove = OnSelectTabId;
	}

	private void SetTypeGroup(GameObject go, int index, bool isAnim)
	{
		CellChatTipTab cellChatTipTab = m_tableTab.Spawn(go, index);
		ChatTipTabOptions chatTipTabOptions = ClassManager.Get<ChatTipTabOptions>();
		chatTipTabOptions.OnReset();
		chatTipTabOptions.tabName = TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>.GetData(m_tabIdLst.get_Item(index)).name.value;
		chatTipTabOptions.id = m_tabIdLst.get_Item(index);
		cellChatTipTab.OnSetTab(chatTipTabOptions);
		ClassManager.Free(chatTipTabOptions);
	}

	private void OnSelectTabId(int tabId)
	{
		if (m_tabId != tabId)
		{
			m_tabId = tabId;
			m_goCancel.Value = true;
			m_moduleBubbleInfo.Value?.SetActive(m_tabId == 1);
			m_moduleBackgroundInfo.Value?.SetActive(m_tabId == 2);
			UINavigationBinding component = gameObject.GetComponent<UINavigationBinding>();
			if (component != null)
			{
				component.DisableAllArea(shouldCleanCachedSelected: true);
				string text = name;
				ChatTipTabStatus tabId2 = (ChatTipTabStatus)m_tabId;
				component.SelectArea(text + tabId2);
			}
			switch ((ChatTipTabStatus)m_tabId)
			{
			case ChatTipTabStatus.Bubble:
				m_moduleBubbleInfo.Value?.OnSetBubble();
				break;
			case ChatTipTabStatus.Background:
				m_moduleBackgroundInfo.Value?.OnSetBackground();
				break;
			case ChatTipTabStatus.PermissionSettings:
				m_goLock.Value = false;
				m_goUsing.Value = false;
				m_goConfirm.Value = false;
				m_goCancel.Value = false;
				break;
			}
		}
	}

	private void OnSetPermissionSettings()
	{
	}

	private void OnStatusActiveBtn(BubbleBackGroundStatus status)
	{
		m_goLock.Value = false;
		m_goUsing.Value = false;
		m_goConfirm.Value = false;
		switch (status)
		{
		case BubbleBackGroundStatus.Lock:
			m_goLock.Value = true;
			break;
		case BubbleBackGroundStatus.NotInUse:
			m_goConfirm.Value = true;
			break;
		case BubbleBackGroundStatus.InUse:
			m_goUsing.Value = true;
			break;
		}
	}

	private void OnClickConfirm()
	{
		switch ((ChatTipTabStatus)m_tabId)
		{
		case ChatTipTabStatus.Bubble:
		{
			int byBubbleId2 = m_moduleBubbleInfo.Value.GetByBubbleId();
			if (byBubbleId2 != -1 && byBubbleId2 != m_chatStore.GetNowChatBubble())
			{
				m_chatStore.Req_CSProtoChatBubbleChange((uint)byBubbleId2);
			}
			break;
		}
		case ChatTipTabStatus.Background:
		{
			int byBubbleId = m_moduleBackgroundInfo.Value.GetByBubbleId();
			if (byBubbleId != -1 && byBubbleId != m_chatStore.GetNowChatBackground())
			{
				m_chatStore.Req_CSProtoChatBackgroundChange((uint)byBubbleId);
			}
			break;
		}
		}
	}

	private void OnClickLock()
	{
		switch ((ChatTipTabStatus)m_tabId)
		{
		case ChatTipTabStatus.Bubble:
		{
			string value2 = TDWordsTable.GetValue("ui_chat_tips_bubble_lock");
			if (!string.IsNullOrEmpty(value2))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value2);
			}
			break;
		}
		case ChatTipTabStatus.Background:
		{
			string value = TDWordsTable.GetValue("ui_chat_tips_bg_lock");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
			break;
		}
		}
	}

	private void OnClickUsing()
	{
		switch ((ChatTipTabStatus)m_tabId)
		{
		case ChatTipTabStatus.Bubble:
		{
			string value2 = TDWordsTable.GetValue("ui_chat_tips_bubble_using");
			if (!string.IsNullOrEmpty(value2))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value2);
			}
			break;
		}
		case ChatTipTabStatus.Background:
		{
			string value = TDWordsTable.GetValue("ui_chat_tips_bg_using");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
			break;
		}
		}
	}

	private void OnBubbleChangeById(int status)
	{
		OnStatusActiveBtn((BubbleBackGroundStatus)status);
	}

	private void OnBackgroundChangeById(int status)
	{
		OnStatusActiveBtn((BubbleBackGroundStatus)status);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}
}
