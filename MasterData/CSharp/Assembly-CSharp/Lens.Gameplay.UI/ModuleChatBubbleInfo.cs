using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleChatBubbleInfo : UIModule
{
	private const string IMG_BUBBLE_BG = "img_bubbleBg";

	private const string IMG_TITLE_BG = "img_titleBg";

	private const string TXT_BUBBLE = "txt_bubble";

	private const string TXT_TITLE = "txt_title";

	private const string GO_UN_LOCK = "go_unLock";

	private const string GO_LOCK_LST = "go_lockLst";

	private const string COLOR_BUBBLE = "color_bubble";

	private LImageBinderWrap<string> m_imgBubbleBg;

	private LImageBinderWrapColor m_imgTitleBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtBubble;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_goUnLock;

	private GameObjectBinderWrapBool m_goLockLst;

	private LTextMeshProUGUIBinderWrapColor m_colorBubble;

	private const string BUBBLE_VIEW = "bubble_view";

	private const string LOCK_LIST = "lock_list";

	private LGridView m_bubbleView;

	private LList m_lockList;

	private TableComponent<CellChatBubble> m_tableBubble;

	private TableComponent<CellChatItemAccess> m_tableBubble_UnLockCondition;

	private int m_curSelectChatBubbleId = -1;

	private TDChatBubble m_chatBubble;

	private Action<int> m_onChangeBubble;

	private Dictionary<int, BubbleBackGroundStatus> m_isDirtyIdDic = new Dictionary<int, BubbleBackGroundStatus>();

	private List<ChatBubbleBackgroundOptions> m_bubbleLst;

	private Color m_bubbleTxtColor = new Color(79f / 255f, 82f / 255f, 93f / 255f, 1f);

	private const int maxBubbleCount = 12;

	private bool hasEmptyState;

	private readonly Dictionary<int, Color> m_qualityColor = new Dictionary<int, Color>
	{
		{
			1,
			new Color(0.5608f, 0.6157f, 0.6431f)
		},
		{
			2,
			new Color(0.1725f, 0.8275f, 0.5412f)
		},
		{
			3,
			new Color(0.2314f, 0.702f, 1f)
		},
		{
			4,
			new Color(0.5569f, 0.4078f, 1f)
		},
		{
			5,
			new Color(0.9569f, 0.6627f, 0.1451f)
		}
	};

	private ChatStore m_chatStore => StoreManager.GetStore<ChatStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_bubbleView = bind.GetComponent<LGridView>("bubble_view");
		m_lockList = bind.GetComponent<LList>("lock_list");
		m_imgBubbleBg = new LImageBinderWrap<string>("img_bubbleBg", bind);
		m_imgTitleBg = new LImageBinderWrapColor("img_titleBg", bind);
		m_txtBubble = new LTextMeshProUGUIBinderWrap<string>("txt_bubble", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goUnLock = new GameObjectBinderWrapBool("go_unLock", bind);
		m_goLockLst = new GameObjectBinderWrapBool("go_lockLst", bind);
		m_colorBubble = new LTextMeshProUGUIBinderWrapColor("color_bubble", bind);
	}

	public override void Created()
	{
		m_tableBubble = AddComponent<TableComponent<CellChatBubble>>();
		m_tableBubble_UnLockCondition = AddComponent<TableComponent<CellChatItemAccess>>();
		LGridView bubbleView = m_bubbleView;
		bubbleView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(bubbleView.cellOnUseDelegate, new CellOnUseDelegate(OnTableView_BubbleInfo));
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
		EventAdapter<EChatStoreEvent>.instance.Listen(EChatStoreEvent.RefreshChatBubble, OnEventRefreshBubble);
	}

	public override void OnClose()
	{
		base.OnClose();
		EventAdapter<EChatStoreEvent>.instance.Cancel(EChatStoreEvent.RefreshChatBubble, OnEventRefreshBubble);
		LGridView bubbleView = m_bubbleView;
		bubbleView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(bubbleView.cellOnUseDelegate, new CellOnUseDelegate(OnTableView_BubbleInfo));
		LList lockList = m_lockList;
		lockList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lockList.onAddHandler, new Action<GameObject, int, bool>(OnGenerateLockLst));
	}

	private void OnEventRefreshBubble(EChatStoreEvent e, VarList varList)
	{
		if (m_bubbleLst == null)
		{
			return;
		}
		foreach (ChatBubbleBackgroundOptions item in m_bubbleLst)
		{
			BubbleBackGroundStatus byConfigBubbleInfoStatus = m_chatStore.GetByConfigBubbleInfoStatus(item.m_id);
			if (item.m_status != byConfigBubbleInfoStatus)
			{
				item.m_status = byConfigBubbleInfoStatus;
				item.m_isDirty = true;
			}
		}
		RefreshBubbleStatus();
		OnRefreshSelectStatus();
	}

	public void OnChangeBubble(Action<int> onChangeBubble)
	{
		m_onChangeBubble = onChangeBubble;
	}

	public int GetByBubbleId()
	{
		return m_curSelectChatBubbleId;
	}

	public void OnSetBubble()
	{
		if (m_bubbleLst == null)
		{
			m_txtBubble.Value = TDWordsTable.GetValue("ui_chat_bubble_preview_text");
			m_bubbleLst = new List<ChatBubbleBackgroundOptions>();
		}
		m_bubbleLst.Clear();
		foreach (int item in m_chatStore.GetByBubbleInfoConfigId())
		{
			BubbleBackGroundStatus byConfigBubbleInfoStatus = m_chatStore.GetByConfigBubbleInfoStatus(item);
			if (byConfigBubbleInfoStatus != BubbleBackGroundStatus.None)
			{
				BubbleShowType byConfigBubbleInfoType = m_chatStore.GetByConfigBubbleInfoType(item);
				if (byConfigBubbleInfoType != BubbleShowType.NotOpen && byConfigBubbleInfoType != BubbleShowType.None)
				{
					TDChatBubble data = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(item);
					ChatBubbleBackgroundOptions chatBubbleBackgroundOptions = ClassManager.Get<ChatBubbleBackgroundOptions>();
					chatBubbleBackgroundOptions.OnReset();
					chatBubbleBackgroundOptions.m_id = item;
					chatBubbleBackgroundOptions.m_sortValue = data.sort;
					chatBubbleBackgroundOptions.m_showType = byConfigBubbleInfoType;
					chatBubbleBackgroundOptions.m_status = byConfigBubbleInfoStatus;
					m_bubbleLst.Add(chatBubbleBackgroundOptions);
				}
			}
		}
		if (m_bubbleLst != null && m_bubbleLst.Count > 0)
		{
			m_bubbleLst.Sort((ChatBubbleBackgroundOptions a, ChatBubbleBackgroundOptions b) =>
			{
				bool flag = a.m_status == BubbleBackGroundStatus.Lock;
				bool flag2 = b.m_status == BubbleBackGroundStatus.Lock;
				return (flag != flag2) ? (flag ? 1 : (-1)) : a.m_sortValue.CompareTo(b.m_sortValue);
			});
		}
		if (m_curSelectChatBubbleId == -1)
		{
			m_curSelectChatBubbleId = m_chatStore.GetNowChatBubble();
		}
		RefreshRightInfo();
		int count = m_bubbleLst.Count;
		hasEmptyState = false;
		if (count < 12)
		{
			hasEmptyState = true;
			m_bubbleView.totalCount = 12;
		}
		else
		{
			m_bubbleView.totalCount = m_bubbleLst.Count;
		}
		m_bubbleView.ReloadData(0, fillViewRect: true, refreshImmediately: true);
	}

	private void RefreshBubbleStatus()
	{
		m_isDirtyIdDic.Clear();
		if (m_bubbleLst != null)
		{
			foreach (ChatBubbleBackgroundOptions item in m_bubbleLst)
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
		Dictionary<GameObject, CellChatBubble> dictionary = m_tableBubble?.GetCells();
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellChatBubble> item2 in dictionary)
		{
			if (item2.Value == null)
			{
				continue;
			}
			CellChatBubble value = item2.Value;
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

	private void OnTableView_BubbleInfo(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellChatBubble cellChatBubble = m_tableBubble.Spawn(cell.gameObject, id);
		if (hasEmptyState && id >= m_bubbleLst.Count)
		{
			cellChatBubble.OnSetData(null, null, hasEmptyState);
			return;
		}
		cellChatBubble.OnSetData(m_bubbleLst.get_Item(id), OnBubbleClick);
		cellChatBubble.OnInitSelect(m_curSelectChatBubbleId);
	}

	private void OnBubbleClick(int id)
	{
		if (m_curSelectChatBubbleId == id)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellChatBubble> cell in m_tableBubble.GetCells())
		{
			CellChatBubble value = cell.Value;
			if (!value.HasEmptyState())
			{
				int byId = value.GetById();
				if (byId == id)
				{
					value.OnSetSelect(isShow: true);
					m_curSelectChatBubbleId = byId;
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
		m_chatBubble = TDBaseTable<TDChatBubbleTable, TDChatBubble, int>.GetData(m_curSelectChatBubbleId);
		if (!(m_chatBubble == null))
		{
			OnRefreshSelectStatus();
			OnSetBubbleQuality();
			OnAcquisitionMethod();
		}
	}

	private void OnRefreshSelectStatus()
	{
		if (m_curSelectChatBubbleId == -1)
		{
			return;
		}
		ChatBubbleBackgroundOptions chatBubbleBackgroundOptions = null;
		if (m_bubbleLst != null)
		{
			foreach (ChatBubbleBackgroundOptions item in m_bubbleLst)
			{
				if (item.m_id == m_curSelectChatBubbleId)
				{
					chatBubbleBackgroundOptions = item;
					break;
				}
			}
		}
		if (chatBubbleBackgroundOptions != null)
		{
			m_onChangeBubble?.Invoke((int)chatBubbleBackgroundOptions.m_status);
		}
	}

	private void OnSetBubbleQuality()
	{
		if (m_qualityColor.TryGetValue(m_chatBubble.rarity, out var value))
		{
			m_imgTitleBg.Value = value;
		}
		else
		{
			m_imgTitleBg.Value = Color.white;
		}
		m_txtTitle.Value = m_chatBubble.name.value;
		if (ColorUtility.TryParseHtmlString(m_chatBubble.textColor, out var color))
		{
			m_colorBubble.Value = color;
		}
		else
		{
			m_colorBubble.Value = m_bubbleTxtColor;
		}
		if (m_chatBubble != null)
		{
			m_imgBubbleBg.Value = m_chatBubble.res[0];
		}
	}

	private void OnAcquisitionMethod()
	{
		m_goLockLst.Value = false;
		m_goUnLock.Value = false;
		List<int> wayList = m_chatBubble.GetWayList();
		m_chatBubble.GetWayDescList();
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
		CellChatItemAccess cellChatItemAccess = m_tableBubble_UnLockCondition.Spawn(go, index);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		List<int> wayList = m_chatBubble.GetWayList();
		List<LangString> wayDescList = m_chatBubble.GetWayDescList();
		luaTable.Set("systemId", wayList.get_Item(index));
		luaTable.Set("txt_access", wayDescList.get_Item(index).value);
		cellChatItemAccess.scriptObject.DoAction("setDataContent", luaTable);
	}
}
