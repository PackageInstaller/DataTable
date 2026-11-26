using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleActivityCrossIndustry : ModuleGameEvent_Base
{
	protected const string BTN_HELP = "btn_help";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_SHARETIP = "txt_sharetip";

	protected const string BTN_GO_CLICK = "btn_go_click";

	protected const string GO_GOTOTXT = "go_gototxt";

	protected const string GO_GET_REWARDTXT = "go_getRewardtxt";

	protected const string GO_HAS_GOT = "go_hasGot";

	protected const string GO_BTN_GO = "go_btnGo";

	protected const string GO_PROCESS_INFO = "go_processInfo";

	protected const string ONCLICK_SHARE = "onclick_share";

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSharetip;

	protected LButtonBinderWrap<UnityAction> m_btnGoClick;

	protected GameObjectBinderWrapBool m_goGototxt;

	protected GameObjectBinderWrapBool m_goGetRewardtxt;

	protected GameObjectBinderWrapBool m_goHasGot;

	protected GameObjectBinderWrapBool m_goBtnGo;

	protected GameObjectBinderWrapBool m_goProcessInfo;

	protected LButtonBinderWrap<UnityAction> m_onclickShare;

	protected const string REWARD_LIST = "rewardList";

	protected new const string IMG_KV_BG = "img_kv_bg";

	protected new const string IMG_TITLE = "img_title";

	protected const string RECT_BOARD = "rect_board";

	protected LTableView m_rewardList;

	protected new LImage m_imgKvBg;

	protected new LImage m_imgTitle;

	protected RectTransform m_rectBoard;

	private int m_actId;

	private TDGameEvents m_eventCfg;

	private int shareRewardId;

	private List<RewardData> m_rewardData = new List<RewardData>();

	private TableComponent<CellBasicItem> m_cellBasicItems;

	private bool m_hasGotReward;

	private string wordKey_shareTip = "act_share_rewardTip";

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardList = bind.GetComponent<LTableView>("rewardList");
		m_imgKvBg = bind.GetComponent<LImage>("img_kv_bg");
		m_imgTitle = bind.GetComponent<LImage>("img_title");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtSharetip = new LTextMeshProUGUIBinderWrap<string>("txt_sharetip", bind);
		m_btnGoClick = new LButtonBinderWrap<UnityAction>("btn_go_click", bind);
		m_goGototxt = new GameObjectBinderWrapBool("go_gototxt", bind);
		m_goGetRewardtxt = new GameObjectBinderWrapBool("go_getRewardtxt", bind);
		m_goHasGot = new GameObjectBinderWrapBool("go_hasGot", bind);
		m_goBtnGo = new GameObjectBinderWrapBool("go_btnGo", bind);
		m_goProcessInfo = new GameObjectBinderWrapBool("go_processInfo", bind);
		m_onclickShare = new LButtonBinderWrap<UnityAction>("onclick_share", bind);
	}

	public override void Created()
	{
		RegistEvent();
		InitNeedHideGroupsOnShare();
	}

	public override void OnClose()
	{
		UnregistEvent();
		base.OnClose();
	}

	private void RegistEvent()
	{
		m_cellBasicItems = AddComponent<TableComponent<CellBasicItem>>();
		m_btnHelp.Add = _OnClickHelp;
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
		m_btnGoClick.Add = _OnClickBtnGo;
		m_onclickShare.Add = OnClickShare;
	}

	private void UnregistEvent()
	{
		m_btnHelp.Remove = _OnClickHelp;
		LTableView rewardList = m_rewardList;
		rewardList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardList.cellOnUseDelegate, new CellOnUseDelegate(_OnRewardListAdd));
		m_btnGoClick.Remove = _OnClickBtnGo;
		m_onclickShare.Remove = OnClickShare;
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		_InitModule();
	}

	private void _InitModule()
	{
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (!(m_eventCfg == null))
		{
			shareRewardId = m_eventCfg.eventShareDrop;
			m_hasGotReward = false;
			InitRewardInfo();
			m_txtDesc.Value = m_eventCfg.desc.value;
			m_txtSharetip.Value = TDWordsTable.GetValue(wordKey_shareTip);
		}
	}

	private void _OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_eventCfg.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void _OnClickUnlockGoto()
	{
	}

	private void InitRewardInfo()
	{
		m_rewardData = DataUtil.ParseDropRewardConfig(shareRewardId, applyMaxItemNum: true);
		m_rewardList.totalCount = m_rewardData.Count;
		m_rewardList.ReloadData();
	}

	private void _OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellBasicItem cellBasicItem = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			ActivityRewardState gameEventRewardState = StoreManager.GetStore<GameEventStore>().GetGameEventRewardState(m_actId, shareRewardId);
			cellBasicItem.SetDataContent(new CellBasicItemParams
			{
				index = id,
				itemType = m_rewardData.get_Item(id).itemType,
				itemId = m_rewardData.get_Item(id).itemId,
				itemNum = m_rewardData.get_Item(id).itemNum,
				noReddot = true,
				qualityLineActive = true,
				hasGet = (gameEventRewardState == ActivityRewardState.ArsRewarded)
			}, id);
		}
	}

	private void _OnClickBtnGo()
	{
		UIUtil.JumpToWebViewWithJumpKey(m_eventCfg.commonJump);
	}

	public override void InitNeedHideGroupsOnShare()
	{
		mNeedHideGroupsOnShare.Clear();
		mNeedHideGroupsOnShare.Add(m_rectBoard.gameObject);
	}

	private void OnClickShare()
	{
		if (mShareFunc != null)
		{
			mShareFunc();
		}
	}
}
