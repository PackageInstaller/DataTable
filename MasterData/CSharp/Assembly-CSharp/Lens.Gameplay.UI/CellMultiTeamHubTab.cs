using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubTab : UIModule
{
	private const string TXT_SELECT_NAME = "txt_selectName";

	private const string TXT_UN_SELECT_NAME = "txt_unSelectName";

	private const string ACTIVE_LOCK = "active_lock";

	private const string TAB_ID = "tab_Id";

	private const string ON_CLICK_LOCK = "on_Click_Lock";

	private const string ACTIVE_LINE = "active_line";

	private const string ALPHA_TXT = "alpha_txt";

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnSelectName;

	private GameObjectBinderWrapBool m_activeLock;

	private LTabItemBinderWrapInt m_tabId;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private GameObjectBinderWrapBool m_activeLine;

	private CanvasGroupBinderWrapFloat m_alphaTxt;

	private const string REDDOT_NORMAL = "reddotNormal";

	private const string TAB_ITEM = "tabItem";

	private RectTransform m_reddotNormal;

	private LTabItem m_tabItem;

	public const int PreviewNextTabId = -1;

	public bool bIsLocked;

	private int m_systemUnlockId = -1;

	private int m_cacheTabId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_tabItem = bind.GetComponent<LTabItem>("tabItem");
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_selectName", bind);
		m_txtUnSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_unSelectName", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_tabId = new LTabItemBinderWrapInt("tab_Id", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_Click_Lock", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_alphaTxt = new CanvasGroupBinderWrapFloat("alpha_txt", bind);
	}

	public override void Created()
	{
		m_onClickLock.Add = OnClickLock;
	}

	public void InitData(int tabId)
	{
		m_cacheTabId = tabId;
		m_tabId.Value = tabId;
		bool flag = false;
		if (tabId == -1)
		{
			flag = false;
			string value = TDWordsTable.GetValue("multiteamhub_ui_lock_1");
			m_txtSelectName.Value = value;
			m_txtUnSelectName.Value = value;
		}
		else
		{
			TDMultiteamhubPage data = TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetData(tabId);
			m_txtSelectName.Value = data.name.value;
			m_txtUnSelectName.Value = data.name.value;
			TDMultiteamhubPage data2 = TDBaseTable<TDMultiteamhubPageTable, TDMultiteamhubPage, int>.GetData(tabId);
			if (data2 == null)
			{
				MJLog.LogError("multiteamhub_page中没有配置{0}", tabId);
				return;
			}
			m_systemUnlockId = data2.systemUnlockID;
			flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(m_systemUnlockId);
		}
		bIsLocked = !flag;
		m_activeLock.Value = !flag;
		m_alphaTxt.Value = (flag ? 1f : 0.5f);
	}

	public void OnClickLock()
	{
		if (m_cacheTabId == -1)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("multiteamhub_ui_lock_2"));
		}
		else if (m_systemUnlockId != -1)
		{
			TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(m_systemUnlockId);
			AzurWorld.FlymsgManager.ShowNormalMsg(data.lockTips.value);
		}
	}

	public bool IsLocked()
	{
		return bIsLocked;
	}

	public int GetCacheTabId()
	{
		return m_cacheTabId;
	}

	public void RefreshState()
	{
	}

	public void SetLineActive(bool isLast)
	{
		m_activeLine.Value = !isLast;
	}

	public override void OnClose()
	{
	}
}
