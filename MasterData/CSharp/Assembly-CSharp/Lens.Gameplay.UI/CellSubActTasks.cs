using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSubActTasks : UIModule
{
	private const string TXT_ORDER_SELECT = "txt_orderSelect";

	private const string TXT_ORDER_UN_SELECT = "txt_orderUnSelect";

	private const string GO_COMPLETE_SEL = "go_CompleteSel";

	private const string GO_SELECT = "go_select";

	private const string GO_NO_SELECT = "go_noSelect";

	private const string TAB_ID = "tab_Id";

	private const string GO_LOCKSELECT = "GO_LOCKSELECT";

	private const string GO_LOCKNOSELECT = "GO_LOCKNOSELECT";

	private const string GO_COMPLETE_NORMAL = "go_CompleteNormal";

	private LTextMeshProUGUIBinderWrap<string> m_txtOrderSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtOrderUnSelect;

	private GameObjectBinderWrapBool m_goCompleteSel;

	private GameObjectBinderWrapBool m_goSelect;

	private GameObjectBinderWrapBool m_goNoSelect;

	private LTabItemBinderWrapInt m_tabId;

	private GameObjectBinderWrapBool m_goLockselect;

	private GameObjectBinderWrapBool m_goLocknoselect;

	private GameObjectBinderWrapBool m_goCompleteNormal;

	private const string REDDOT_NORMAL_SELECT = "reddotNormalSelect";

	private const string REDDOT_NEW = "reddotNew";

	private const string REDDOT_NORMAL = "reddotNormal";

	private const string REDDOT_NEW_SELECT = "reddotNewSelect";

	private RectTransform m_reddotNormalSelect;

	private RectTransform m_reddotNew;

	private RectTransform m_reddotNormal;

	private RectTransform m_reddotNewSelect;

	private SubmitActState _state;

	private string cacheNormalRedDotStr;

	private string cacheNewRedDotStr;

	private string cacheNormalSelectRedDotStr;

	private string cacheNewSelectRedDotStr;

	public int TabId => m_tabId.Value;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormalSelect = bind.GetComponent<RectTransform>("reddotNormalSelect");
		m_reddotNew = bind.GetComponent<RectTransform>("reddotNew");
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_reddotNewSelect = bind.GetComponent<RectTransform>("reddotNewSelect");
		m_txtOrderSelect = new LTextMeshProUGUIBinderWrap<string>("txt_orderSelect", bind);
		m_txtOrderUnSelect = new LTextMeshProUGUIBinderWrap<string>("txt_orderUnSelect", bind);
		m_goCompleteSel = new GameObjectBinderWrapBool("go_CompleteSel", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goNoSelect = new GameObjectBinderWrapBool("go_noSelect", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_Id", bind);
		m_goLockselect = new GameObjectBinderWrapBool("GO_LOCKSELECT", bind);
		m_goLocknoselect = new GameObjectBinderWrapBool("GO_LOCKNOSELECT", bind);
		m_goCompleteNormal = new GameObjectBinderWrapBool("go_CompleteNormal", bind);
	}

	public override void Created()
	{
	}

	public void RefreshData(int id, SubmitActState state, int index)
	{
		m_tabId.Value = id;
		m_goCompleteNormal.Value = state == SubmitActState.Finished;
		m_goCompleteSel.Value = state == SubmitActState.Finished;
		m_goLocknoselect.Value = state == SubmitActState.None;
		m_goLockselect.Value = state == SubmitActState.None;
		_state = state;
		m_txtOrderSelect.Value = GetNumString(index);
		m_txtOrderUnSelect.Value = GetNumString(index);
		UpdateRedDots();
	}

	public override void OnClose()
	{
		base.OnClose();
		RemoveRedDots();
	}

	public void RefreshSelect(bool select)
	{
		m_goNoSelect.Value = !select;
		m_goSelect.Value = select;
		if (select)
		{
			ClearRedNew();
			LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_Events_Submit", t2: true);
		}
	}

	private string GetNumString(int num)
	{
		return num switch
		{
			0 => "Ⅰ", 
			1 => "Ⅱ", 
			2 => "Ⅲ", 
			3 => "Ⅳ", 
			4 => "Ⅴ", 
			5 => "Ⅵ", 
			6 => "Ⅶ", 
			7 => "Ⅷ", 
			8 => "Ⅸ", 
			9 => "Ⅹ", 
			10 => "Ⅺ", 
			11 => "Ⅻ", 
			_ => "Ⅰ", 
		};
	}

	private void UpdateRedDots()
	{
		cacheNormalRedDotStr = GameEventData_Commit.GetSubmitItemRedDotKey(TabId, isNew: false, isSelect: false);
		cacheNewRedDotStr = GameEventData_Commit.GetSubmitItemRedDotKey(TabId, isNew: true, isSelect: false);
		cacheNormalSelectRedDotStr = GameEventData_Commit.GetSubmitItemRedDotKey(TabId, isNew: false, isSelect: true);
		cacheNewSelectRedDotStr = GameEventData_Commit.GetSubmitItemRedDotKey(TabId, isNew: true, isSelect: true);
		AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNormalRedDotStr, new RedDotRenderConfig(m_reddotNormal.gameObject));
		AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNormalSelectRedDotStr, new RedDotRenderConfig(m_reddotNormalSelect.gameObject));
		AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNewRedDotStr, new RedDotRenderConfig(m_reddotNew.gameObject));
		AzurWorld.RedDotMgr.BindRedDotRenderer(cacheNewSelectRedDotStr, new RedDotRenderConfig(m_reddotNewSelect.gameObject));
	}

	private void RemoveRedDots()
	{
		if (cacheNormalRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNormalRedDotStr);
		}
		if (cacheNewRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNewRedDotStr);
		}
		if (cacheNormalSelectRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNormalSelectRedDotStr);
		}
		if (cacheNewSelectRedDotStr != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(cacheNewSelectRedDotStr);
		}
		cacheNormalRedDotStr = null;
		cacheNewRedDotStr = null;
		cacheNewSelectRedDotStr = null;
		cacheNormalSelectRedDotStr = null;
	}

	private void ClearRedNew()
	{
		if (_state != SubmitActState.Active || cacheNewRedDotStr == null)
		{
			return;
		}
		PlayerPrefsUtility.SetString(cacheNewRedDotStr, "1");
		PlayerPrefsUtility.SetString(cacheNewSelectRedDotStr, "1");
		foreach (GameEventData value in StoreManager.GetStore<GameEventStore>().GameEventDataDic.Values)
		{
			if (value is GameEventData_Commit gameEventData_Commit)
			{
				gameEventData_Commit.SetSubmitItemRedDotViewed(TabId);
			}
		}
		AzurWorld.RedDotMgr.RefreshRedDot(cacheNewRedDotStr);
		AzurWorld.RedDotMgr.RefreshRedDot(cacheNormalRedDotStr);
		AzurWorld.RedDotMgr.RefreshRedDot(cacheNewSelectRedDotStr);
		AzurWorld.RedDotMgr.RefreshRedDot(cacheNormalSelectRedDotStr);
	}

	private void clearRedNormal()
	{
	}
}
