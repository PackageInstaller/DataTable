using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleChatBackgroundInfo : UIModule
{
	private const string IMG_TITLE_BG = "img_titleBg";

	private const string TXT_TITLE = "txt_title";

	private const string TXT_HER_BACKGROUND_BUBBLE_CONTENT = "txt_herBackground_bubble_Content";

	private const string TXT_HER_BACKGROUND_BUBBLE_NAME = "txt_herBackground_bubble_Name";

	private const string GO_UN_LOCK = "go_unLock";

	private const string GO_LOCK_LST = "go_lockLst";

	private const string IMG_BACKGROUND_BG = "img_backgroundBg";

	private const string IMG_INFO_BUBBLE = "img_infoBubble";

	private LImageBinderWrapColor m_imgTitleBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtHerBackgroundBubbleContent;

	private LTextMeshProUGUIBinderWrap<string> m_txtHerBackgroundBubbleName;

	private GameObjectBinderWrapBool m_goUnLock;

	private GameObjectBinderWrapBool m_goLockLst;

	private LImageBinderWrap<string> m_imgBackgroundBg;

	private LImageBinderWrap<string> m_imgInfoBubble;

	private const string BACKGROUND_VIEW = "background_view";

	private const string LOCK_LIST = "lock_list";

	private const string CELL_CHAT_MESSAGE = "cellChatMessage";

	private LGridView m_backgroundView;

	private LList m_lockList;

	private RectTransform m_cellChatMessage;

	private TableComponent<CellChatBackground> m_tableBackground;

	private TableComponent<CellChatItemAccess> m_tableBackground_UnLockCondition;

	private int m_curSelectChatBackgroundId = -1;

	private Action<int> m_onChangeBackground;

	private TDChatBg m_chatBackground;

	private Dictionary<int, BubbleBackGroundStatus> m_isDirtyIdDic = new Dictionary<int, BubbleBackGroundStatus>();

	private List<ChatBubbleBackgroundOptions> m_backgroundLst;

	private CellChatMessage m_curChatMessage;

	private const int maxBackgroundCount = 12;

	private bool hasEmptyState;

	private string m_bubbleDefault = "UI/Atlas/ChatBubble/tex_chat_bg_frame_000.png";

	private ChatStore m_chatStore => StoreManager.GetStore<ChatStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_backgroundView = bind.GetComponent<LGridView>("background_view");
		m_lockList = bind.GetComponent<LList>("lock_list");
		m_cellChatMessage = bind.GetComponent<RectTransform>("cellChatMessage");
		m_imgTitleBg = new LImageBinderWrapColor("img_titleBg", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtHerBackgroundBubbleContent = new LTextMeshProUGUIBinderWrap<string>("txt_herBackground_bubble_Content", bind);
		m_txtHerBackgroundBubbleName = new LTextMeshProUGUIBinderWrap<string>("txt_herBackground_bubble_Name", bind);
		m_goUnLock = new GameObjectBinderWrapBool("go_unLock", bind);
		m_goLockLst = new GameObjectBinderWrapBool("go_lockLst", bind);
		m_imgBackgroundBg = new LImageBinderWrap<string>("img_backgroundBg", bind);
		m_imgInfoBubble = new LImageBinderWrap<string>("img_infoBubble", bind);
	}

	public override void Created()
	{
		m_curChatMessage = AddModule<CellChatMessage, GameObject>(this, m_cellChatMessage.gameObject);
		m_tableBackground = AddComponent<TableComponent<CellChatBackground>>();
		m_tableBackground_UnLockCondition = AddComponent<TableComponent<CellChatItemAccess>>();
		LGridView backgroundView = m_backgroundView;
		backgroundView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(backgroundView.cellOnUseDelegate, new CellOnUseDelegate(OnTableView_BackgroundInfo));
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
		EventAdapter<EChatStoreEvent>.instance.Listen(EChatStoreEvent.RefreshChatBackground, OnEventRefreshBackground);
	}

	public override void OnClose()
	{
		base.OnClose();
		LGridView backgroundView = m_backgroundView;
		backgroundView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(backgroundView.cellOnUseDelegate, new CellOnUseDelegate(OnTableView_BackgroundInfo));
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
		EventAdapter<EChatStoreEvent>.instance.Cancel(EChatStoreEvent.RefreshChatBackground, OnEventRefreshBackground);
	}

	private void OnEventRefreshBackground(EChatStoreEvent e, VarList varList)
	{
		if (m_backgroundLst == null)
		{
			return;
		}
		foreach (ChatBubbleBackgroundOptions item in m_backgroundLst)
		{
			BubbleBackGroundStatus byConfigBackgroundInfoStatus = m_chatStore.GetByConfigBackgroundInfoStatus(item.m_id);
			if (item.m_status != byConfigBackgroundInfoStatus)
			{
				item.m_status = byConfigBackgroundInfoStatus;
				item.m_isDirty = true;
			}
		}
		RefreshBackgroundStatus();
		OnRefreshSelectStatus();
	}

	public void OnChangeBackground(Action<int> onChangeBackground)
	{
		m_onChangeBackground = onChangeBackground;
	}

	public int GetByBubbleId()
	{
		return m_curSelectChatBackgroundId;
	}

	public void OnSetBackground()
	{
		if (m_backgroundLst == null)
		{
			m_txtHerBackgroundBubbleContent.Value = TDWordsTable.GetValue("ui_chat_bubble_preview_text");
			m_txtHerBackgroundBubbleName.Value = TDWordsTable.GetValue("ui_chat_bubble_preview_name");
			m_backgroundLst = new List<ChatBubbleBackgroundOptions>();
		}
		m_backgroundLst.Clear();
		foreach (int item in m_chatStore.GetByBackgroundInfoConfigId())
		{
			BubbleBackGroundStatus byConfigBackgroundInfoStatus = m_chatStore.GetByConfigBackgroundInfoStatus(item);
			if (byConfigBackgroundInfoStatus != BubbleBackGroundStatus.None)
			{
				BubbleShowType byConfigBackgroundInfoType = m_chatStore.GetByConfigBackgroundInfoType(item);
				if (byConfigBackgroundInfoType != BubbleShowType.NotOpen && byConfigBackgroundInfoType != BubbleShowType.None)
				{
					TDChatBg data = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(item);
					ChatBubbleBackgroundOptions chatBubbleBackgroundOptions = ClassManager.Get<ChatBubbleBackgroundOptions>();
					chatBubbleBackgroundOptions.OnReset();
					chatBubbleBackgroundOptions.m_id = item;
					chatBubbleBackgroundOptions.m_sortValue = data.sort;
					chatBubbleBackgroundOptions.m_showType = (BubbleShowType)data.showType;
					chatBubbleBackgroundOptions.m_status = byConfigBackgroundInfoStatus;
					m_backgroundLst.Add(chatBubbleBackgroundOptions);
				}
			}
		}
		if (m_backgroundLst != null && m_backgroundLst.Count > 0)
		{
			m_backgroundLst.Sort((ChatBubbleBackgroundOptions a, ChatBubbleBackgroundOptions b) =>
			{
				bool flag = a.m_status == BubbleBackGroundStatus.Lock;
				bool flag2 = b.m_status == BubbleBackGroundStatus.Lock;
				return (flag != flag2) ? (flag ? 1 : (-1)) : a.m_sortValue.CompareTo(b.m_sortValue);
			});
		}
		if (m_curSelectChatBackgroundId == -1)
		{
			m_curSelectChatBackgroundId = m_chatStore.GetNowChatBackground();
		}
		RefreshRightInfo();
		int count = m_backgroundLst.Count;
		hasEmptyState = false;
		if (count < 12)
		{
			hasEmptyState = true;
			m_backgroundView.totalCount = 12;
		}
		else
		{
			m_backgroundView.totalCount = count;
		}
		m_backgroundView.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("isSender", value: true);
		luaTable.Set("txt_message", TDWordsTable.GetValue("ui_chat_bubble_preview_text"));
		luaTable.Set("bubbleConfigId", PlayerPrefsUtility.GetInt("ChatBubble"));
		m_curChatMessage.scriptObject.DoAction("csSetData", luaTable);
	}

	private void RefreshBackgroundStatus()
	{
		m_isDirtyIdDic.Clear();
		if (m_backgroundLst != null)
		{
			foreach (ChatBubbleBackgroundOptions item in m_backgroundLst)
			{
				if (item != null && item.m_isDirty)
				{
					if (!m_isDirtyIdDic.ContainsKey(item.m_id))
					{
						m_isDirtyIdDic.Add(item.m_id, item.m_status);
					}
					item.m_isDirty = false;
				}
			}
		}
		if (m_isDirtyIdDic.Count == 0)
		{
			return;
		}
		Dictionary<GameObject, CellChatBackground> dictionary = m_tableBackground?.GetCells();
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellChatBackground> item2 in dictionary)
		{
			if (item2.Value == null)
			{
				continue;
			}
			CellChatBackground value = item2.Value;
			if (!value.HasEmptyState())
			{
				int byId = value.GetById();
				if (m_isDirtyIdDic.TryGetValue(byId, out var value2))
				{
					value.RefreshDataStatus(value2);
					m_isDirtyIdDic.Remove(byId);
				}
				else
				{
					value.RefreshDataStatus(value.GetByStatus());
				}
			}
		}
	}

	private void OnTableView_BackgroundInfo(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellChatBackground cellChatBackground = m_tableBackground.Spawn(cell.gameObject, id);
		if (hasEmptyState && id >= m_backgroundLst.Count)
		{
			cellChatBackground.OnSetData(null, null, hasEmptyState);
			return;
		}
		cellChatBackground.OnSetData(m_backgroundLst.get_Item(id), OnBackgroundClick);
		cellChatBackground.OnInitSelect(m_curSelectChatBackgroundId);
	}

	private void OnBackgroundClick(int id)
	{
		if (m_curSelectChatBackgroundId == id)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellChatBackground> cell in m_tableBackground.GetCells())
		{
			CellChatBackground value = cell.Value;
			if (!value.HasEmptyState())
			{
				int byId = value.GetById();
				if (byId == id)
				{
					value.OnSetSelect(isShow: true);
					m_curSelectChatBackgroundId = byId;
				}
				else
				{
					value.OnSetSelect(isShow: false);
				}
			}
		}
		RefreshRightInfo();
	}

	private void RefreshRightInfo()
	{
		m_chatBackground = TDBaseTable<TDChatBgTable, TDChatBg, int>.GetData(m_curSelectChatBackgroundId);
		if (!(m_chatBackground == null))
		{
			OnRefreshSelectStatus();
			OnSetBackgroundQuality();
			OnAcquisitionMethod();
		}
	}

	private void OnRefreshSelectStatus()
	{
		if (m_curSelectChatBackgroundId == -1)
		{
			return;
		}
		ChatBubbleBackgroundOptions chatBubbleBackgroundOptions = null;
		if (m_backgroundLst != null)
		{
			foreach (ChatBubbleBackgroundOptions item in m_backgroundLst)
			{
				if (item.m_id == m_curSelectChatBackgroundId)
				{
					chatBubbleBackgroundOptions = item;
					break;
				}
			}
		}
		if (chatBubbleBackgroundOptions != null)
		{
			m_onChangeBackground?.Invoke((int)chatBubbleBackgroundOptions.m_status);
		}
	}

	private void OnSetBackgroundQuality()
	{
		if (m_chatBackground != null)
		{
			m_txtTitle.Value = m_chatBackground.name.value;
			m_imgBackgroundBg.Value = m_chatBackground.resSmallPreview[0];
			m_imgInfoBubble.Value = m_bubbleDefault;
		}
	}

	private void OnAcquisitionMethod()
	{
		m_goLockLst.Value = false;
		m_goUnLock.Value = false;
		List<int> wayList = m_chatBackground.GetWayList();
		if (wayList.Count == 0)
		{
			m_goUnLock.Value = true;
			return;
		}
		m_goLockLst.Value = true;
		m_lockList.totalCount = wayList.Count;
		m_lockList.ReloadData();
	}

	private void OnGenerateLockLst(GameObject go, int index, bool isAnim)
	{
		CellChatItemAccess cellChatItemAccess = m_tableBackground_UnLockCondition.Spawn(go, index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		List<int> wayList = m_chatBackground.GetWayList();
		List<LangString> wayDescList = m_chatBackground.GetWayDescList();
		luaTable.Set("systemId", wayList.get_Item(index));
		luaTable.Set("txt_access", wayDescList.get_Item(index).value);
		cellChatItemAccess.scriptObject.DoAction("setDataContent", luaTable);
	}
}
