using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

[CSPage("pageGachaInfo")]
public class PageGachaInfo : Page
{
	protected const string GO_DETAIL = "go_detail";

	protected const string GO_HISTORY = "go_history";

	protected const string MODULE_GACHA_INFO_ROLE = "module_gachaInfoRole";

	protected const string MODULE_GACHA_INFO_DETAIL = "module_gachaInfoDetail";

	protected const string MODULE_GACHA_INFO_TABLE = "module_gachaInfoTable";

	protected const string GO_EMPTY = "go_empty";

	protected const string MODULE_GACHA_INFO_HISTORY = "module_gachaInfoHistory";

	protected const string MODULE_COMMON_PAGE_SWITCH_BRACK = "module_commonPageSwitchBrack";

	protected const string BTN_CLOSE = "btn_close";

	protected const string TXT_POOL_NAME = "txt_poolName";

	protected const string LIST_HISTORY_TYPE = "list_historyType";

	protected const string TAB_HISTORY = "tab_history";

	protected const string TAB_HISTORY_SELECT = "tab_historySelect";

	protected const string GO_PAGE = "go_page";

	protected const string BTN_CLOSE_BG = "btn_closeBg";

	protected GameObjectBinderWrapBool m_goDetail;

	protected GameObjectBinderWrapBool m_goHistory;

	protected UIBindingBinderWrap<ModuleGachaInfoRole> m_moduleGachaInfoRole;

	protected UIBindingBinderWrap<ModuleGachaInfoDetail> m_moduleGachaInfoDetail;

	protected UIBindingBinderWrap<ModuleGachaInfoTable> m_moduleGachaInfoTable;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected UIBindingBinderWrap<ModuleGachaInfoHistory> m_moduleGachaInfoHistory;

	protected UIBindingBinderWrap<ModuleCommonPageSwitchBrack> m_moduleCommonPageSwitchBrack;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoolName;

	protected LListBinderModuleWrap<CellCommonTab> m_listHistoryType;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabHistory;

	protected LTabGroupBinderWrapInt m_tabHistorySelect;

	protected GameObjectBinderWrapBool m_goPage;

	protected LButtonBinderWrap<UnityAction> m_btnCloseBg;

	protected const string RECT_TOGGLE = "rect_toggle";

	protected const string RECT_TOG_HISTORY = "rect_togHistory";

	protected const string ANIM_HISTORY = "anim_history";

	protected const string ANIM_GACHA_INFO_HISTORY = "anim_gachaInfoHistory";

	protected RectTransform m_rectToggle;

	protected RectTransform m_rectTogHistory;

	protected Animation m_animHistory;

	protected Animation m_animGachaInfoHistory;

	private TDGacha tDGacha;

	private bool hasDetailData;

	private LToggleGroup togGroupFrame;

	private LTabGroup tabgroupHistory;

	private List<TDGachaType> listHistoryTypeData = new List<TDGachaType>();

	private TDGachaType curTdGachaTypeHistory;

	private const int MAX_ONE_PAGE_HISTORY = 5;

	private int previousPage;

	private const string BOTTOM_GROUP_DETAIL = "Detail";

	private const string BOTTOM_GROUP_HISTORY = "History";

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectToggle = bind.GetComponent<RectTransform>("rect_toggle");
		m_rectTogHistory = bind.GetComponent<RectTransform>("rect_togHistory");
		m_animHistory = bind.GetComponent<Animation>("anim_history");
		m_animGachaInfoHistory = bind.GetComponent<Animation>("anim_gachaInfoHistory");
		m_goDetail = new GameObjectBinderWrapBool("go_detail", bind);
		m_goHistory = new GameObjectBinderWrapBool("go_history", bind);
		m_moduleGachaInfoRole = new UIBindingBinderWrap<ModuleGachaInfoRole>("module_gachaInfoRole", bind, this);
		m_moduleGachaInfoDetail = new UIBindingBinderWrap<ModuleGachaInfoDetail>("module_gachaInfoDetail", bind, this);
		m_moduleGachaInfoTable = new UIBindingBinderWrap<ModuleGachaInfoTable>("module_gachaInfoTable", bind, this);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_moduleGachaInfoHistory = new UIBindingBinderWrap<ModuleGachaInfoHistory>("module_gachaInfoHistory", bind, this);
		m_moduleCommonPageSwitchBrack = new UIBindingBinderWrap<ModuleCommonPageSwitchBrack>("module_commonPageSwitchBrack", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtPoolName = new LTextMeshProUGUIBinderWrap<string>("txt_poolName", bind);
		m_listHistoryType = new LListBinderModuleWrap<CellCommonTab>("list_historyType", bind, this);
		m_tabHistory = new LTabGroupBinderWrap<UnityAction<int>>("tab_history", bind);
		m_tabHistorySelect = new LTabGroupBinderWrapInt("tab_historySelect", bind);
		m_goPage = new GameObjectBinderWrapBool("go_page", bind);
		m_btnCloseBg = new LButtonBinderWrap<UnityAction>("btn_closeBg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleGachaInfoRole.Dispose();
		m_moduleGachaInfoDetail.Dispose();
		m_moduleGachaInfoTable.Dispose();
		m_moduleGachaInfoHistory.Dispose();
		m_moduleCommonPageSwitchBrack.Dispose();
		m_listHistoryType.Dispose();
	}

	public override void Created()
	{
		togGroupFrame = m_rectToggle.GetComponent<LToggleGroup>();
		tabgroupHistory = m_rectTogHistory.GetComponent<LTabGroup>();
		togGroupFrame.onValueChanged.AddListener(OnToggleChanged);
		m_btnCloseBg.Add = OnClickClose;
		m_btnClose.Add = OnClickClose;
		m_listHistoryType.SetOnAddAction(OnAddHistoryType);
		m_tabHistory.Add = OnTabHistory;
		EventAdapter<EGachaEvent>.instance.RegisterEvent(EGachaEvent.GachaHistory, OnGachaHistory);
	}

	public override void Destroy()
	{
		base.Destroy();
		togGroupFrame.onValueChanged.RemoveAllListeners();
		m_btnCloseBg.Remove = OnClickClose;
		m_btnClose.Remove = OnClickClose;
		m_tabHistory.Remove = OnTabHistory;
		EventAdapter<EGachaEvent>.instance.UnregisterEvent(EGachaEvent.GachaHistory, OnGachaHistory);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PageGachaInfoOptions pageGachaInfoOptions = options as PageGachaInfoOptions;
		tDGacha = TDBaseTable<TDGachaTable, TDGacha, int>.GetData(pageGachaInfoOptions.poolId);
		m_txtPoolName.Value = tDGacha.gachaName.value;
		hasDetailData = false;
		m_goDetail.Value = false;
		AzurWorld.GachaMgr.ReqHttpGachaPoolDetail(pageGachaInfoOptions.poolId, OnGachaPoolDetail);
		listHistoryTypeData.Clear();
		foreach (KeyValuePair<int, TDGachaType> item in TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance())
		{
			listHistoryTypeData.Add(item.Value);
		}
		m_listHistoryType.Count = listHistoryTypeData.Count;
		int num = 0;
		for (int i = 0; i < listHistoryTypeData.Count; i++)
		{
			if (listHistoryTypeData.get_Item(i).id == tDGacha.gachaType)
			{
				num = i;
				break;
			}
		}
		m_tabHistorySelect.Value = num;
		OnTabHistory(num);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.GachaMgr.ClearGachaHistory();
	}

	private void OnGachaPoolDetail(CardPoolDetail detail)
	{
		if (detail != null)
		{
			if (!detail.probability_up_target.hidden)
			{
				m_moduleGachaInfoRole.Value.gameObject.SetActive(value: true);
				m_moduleGachaInfoRole.Value.SetData(detail.probability_up_target, tDGacha, GetChooseUpSelectedId());
			}
			else
			{
				m_moduleGachaInfoRole.Value.gameObject.SetActive(value: false);
			}
			if (!detail.detail_description.hidden)
			{
				m_moduleGachaInfoDetail.Value.gameObject.SetActive(value: true);
				m_moduleGachaInfoDetail.Value.SetData(detail.detail_description);
			}
			else
			{
				m_moduleGachaInfoDetail.Value.gameObject.SetActive(value: false);
			}
			if (!detail.probability_detail.hidden)
			{
				m_moduleGachaInfoTable.Value.gameObject.SetActive(value: true);
				m_moduleGachaInfoTable.Value.SetData(detail.probability_detail);
			}
			else
			{
				m_moduleGachaInfoTable.Value.gameObject.SetActive(value: false);
			}
			hasDetailData = true;
			m_goDetail.Value = togGroupFrame.selected == 0;
		}
	}

	private int GetChooseUpSelectedId()
	{
		if (tDGacha.gachaType == 10)
		{
			SCGetGachaInfo gachaInfo = AzurWorld.GachaMgr.GetGachaInfo();
			if (gachaInfo != null && gachaInfo.gachaPools != null)
			{
				for (int i = 0; i < gachaInfo.gachaPools.Count; i++)
				{
					if (gachaInfo.gachaPools.get_Item(i).gachaPool.poolId == tDGacha.gachaId)
					{
						uint[] aimedItemIds = gachaInfo.gachaPools.get_Item(i).gachaPool.aimedItemIds;
						if (aimedItemIds == null || aimedItemIds.Length == 0)
						{
							return 0;
						}
						return (int)aimedItemIds[0];
					}
				}
			}
		}
		return 0;
	}

	private void OnToggleChanged(int index)
	{
		switch (index)
		{
		case 0:
			m_goDetail.Value = hasDetailData;
			m_goHistory.Value = false;
			break;
		case 1:
			m_goDetail.Value = false;
			m_goHistory.Value = true;
			break;
		}
		BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
		{
			moduleOrPageName = "pageGachaInfo",
			changeGroupName = ((index == 0) ? "Detail" : "History")
		};
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
	}

	private void OnClickClose()
	{
		UIManager.Close("pageGachaInfo");
	}

	private void PlayForce(Animation animation, string clipName)
	{
		animation.Stop(clipName);
		animation.get_Item(clipName).time = 0f;
		animation.Play(clipName);
	}

	private void OnTabHistory(int id)
	{
		AzurWorld.GachaMgr.ClearGachaHistory();
		curTdGachaTypeHistory = listHistoryTypeData.get_Item(id);
		previousPage = 0;
		m_moduleCommonPageSwitchBrack.Value.ResetPage();
		SCGachaHistoryNtf gachaHistory = AzurWorld.GachaMgr.GetGachaHistory();
		AzurWorld.GachaMgr.ReqGachaHistory(curTdGachaTypeHistory.id, (long)(gachaHistory?.nextCursor ?? 0), 5);
		PlayForce(m_animHistory, "anim_gacha_info_history_change");
		m_goPage.Value = false;
		m_goEmpty.Value = false;
	}

	private void OnHistoryPageChange(int page)
	{
		SCGachaHistoryNtf gachaHistory = AzurWorld.GachaMgr.GetGachaHistory();
		List<GachaManager.GachaHistory> gachaHistoryList = AzurWorld.GachaMgr.GetGachaHistoryList();
		if (page > previousPage && page * 5 >= gachaHistoryList.Count)
		{
			AzurWorld.GachaMgr.ReqGachaHistory(curTdGachaTypeHistory.id, (long)(gachaHistory?.nextCursor ?? 0), 5);
		}
		else
		{
			OnGachaHistory(EGachaEvent.GachaHistory, null);
		}
		string clipName = ((page > previousPage) ? "anim_gacha_info_switch_next" : "anim_gacha_info_switch_prev");
		PlayForce(m_animGachaInfoHistory, clipName);
		previousPage = page;
	}

	private void OnGachaHistory(EGachaEvent id, VarList args)
	{
		int curPageNum = m_moduleCommonPageSwitchBrack.Value.GetCurPageNum();
		SCGachaHistoryNtf gachaHistory = AzurWorld.GachaMgr.GetGachaHistory();
		if (curPageNum == 0 || curPageNum == 1)
		{
			int totalPage = (int)Mathf.Ceil((float)gachaHistory.totalCount / 5f);
			m_moduleCommonPageSwitchBrack.Value.SetData(totalPage, OnHistoryPageChange);
			curPageNum = m_moduleCommonPageSwitchBrack.Value.GetCurPageNum();
		}
		bool flag = gachaHistory.totalCount == 0;
		m_goPage.Value = !flag;
		m_goEmpty.Value = flag;
		int num = (curPageNum - 1) * 5;
		int endIndex = num + 5 - 1;
		m_moduleGachaInfoHistory.Value.SetData(num, endIndex);
	}

	private void OnAddHistoryType(GameObject go, int index, bool isNew, CellCommonTab cell)
	{
		cell.SetContent(listHistoryTypeData.get_Item(index).name.value, "UPDATE UPDATE", index, tabgroupHistory);
	}
}
