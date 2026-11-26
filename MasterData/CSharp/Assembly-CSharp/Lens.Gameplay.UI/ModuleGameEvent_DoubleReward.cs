using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_DoubleReward : ModuleGameEvent_Base
{
	protected const string TXT_REMAIN_TIME = "txtRemainTime";

	protected const string TXT_DESCRIPTION = "txtDescription";

	protected const string B_LOCK_STATE = "bLockState";

	protected const string B_UNLOCK_STATE = "bUnlockState";

	protected const string B_SHOW_BTN_REDDOT = "bShowBtnReddot";

	protected const string BG_POS = "bgPos";

	protected const string MODULE_DOUBLE_REWARD_TIP_ITEM = "moduleDoubleRewardTipItem";

	protected const string LIST_MODULE_LOCK = "listModuleLock";

	protected const string ON_BTN_CLICK = "onBtnClick";

	protected const string ON_HELP_CLICK = "onHelpClick";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDescription;

	protected GameObjectBinderWrapBool m_bLockState;

	protected GameObjectBinderWrapBool m_bUnlockState;

	protected GameObjectBinderWrapBool m_bShowBtnReddot;

	protected RectTransformBinderWrapVector2 m_bgPos;

	protected UIBindingBinderWrap<ModuleDoubleRewardTipItem> m_moduleDoubleRewardTipItem;

	protected LListBinderModuleWrap<CellLockCondition> m_listModuleLock;

	protected LButtonBinderWrap<UnityAction> m_onBtnClick;

	protected LButtonBinderWrap<UnityAction> m_onHelpClick;

	protected new const string IMG_KV_BG = "img_kv_bg";

	protected new const string IMG_TITLE = "img_title";

	protected new const string RECT_TITLE_HIDE = "rect_title_hide";

	protected new LImage m_imgKvBg;

	protected new LImage m_imgTitle;

	protected new RectTransform m_rectTitleHide;

	private int m_actId;

	private TDGameEvents m_eventCfg;

	private GameEventData m_gameEventData;

	private ulong mEndTime;

	private TimerComponent m_timer;

	private string TimerTag = "RepeatTimer";

	private List<List<int>> mLockCdtCfgList = new List<List<int>>();

	private List<List<int>> mShowCdtList = new List<List<int>>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgKvBg = bind.GetComponent<LImage>("img_kv_bg");
		m_imgTitle = bind.GetComponent<LImage>("img_title");
		m_rectTitleHide = bind.GetComponent<RectTransform>("rect_title_hide");
		m_txtRemainTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainTime", bind);
		m_txtDescription = new LTextMeshProUGUIBinderWrap<string>("txtDescription", bind);
		m_bLockState = new GameObjectBinderWrapBool("bLockState", bind);
		m_bUnlockState = new GameObjectBinderWrapBool("bUnlockState", bind);
		m_bShowBtnReddot = new GameObjectBinderWrapBool("bShowBtnReddot", bind);
		m_bgPos = new RectTransformBinderWrapVector2("bgPos", bind);
		m_moduleDoubleRewardTipItem = new UIBindingBinderWrap<ModuleDoubleRewardTipItem>("moduleDoubleRewardTipItem", bind, this);
		m_listModuleLock = new LListBinderModuleWrap<CellLockCondition>("listModuleLock", bind, this);
		m_onBtnClick = new LButtonBinderWrap<UnityAction>("onBtnClick", bind);
		m_onHelpClick = new LButtonBinderWrap<UnityAction>("onHelpClick", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleDoubleRewardTipItem.Dispose();
		m_listModuleLock.Dispose();
	}

	public override void Created()
	{
		base.Created();
		InitComponents();
		RegistEvent();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ScreenFitter();
	}

	public override void OnClose()
	{
		UnregistEvent();
		m_timer.RemoveTimer(TimerTag);
		base.OnClose();
	}

	private void InitComponents()
	{
		m_onHelpClick.Add = OnClickHelp;
		m_onBtnClick.Add = OnClickGoto;
		m_timer = AddComponent<TimerComponent>();
		m_listModuleLock.SetOnAddAction(OnList_AddCondition);
	}

	private void RegistEvent()
	{
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventSync, InitPageByEvent);
	}

	private void UnregistEvent()
	{
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventSync, InitPageByEvent);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		m_eventCfg = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		StoreManager.GetStore<GameEventStore>().TryGetGameEventData(m_actId, out m_gameEventData);
		if (m_gameEventData != null)
		{
			mLockCdtCfgList = AzurWorld.ConditionMgr.ParseConditionStrGroup(m_eventCfg.condition);
			InitPage();
		}
	}

	private void InitPageByEvent(EGameEventEvent id, VarList args)
	{
		InitPage();
	}

	private void InitPage()
	{
		m_txtDescription.Value = m_eventCfg.desc.value;
		_ = m_eventCfg.endShowType;
		AzurWorld.CommonTimeManager.TryGetStartTime(m_eventCfg.timelimit, out var _);
		AzurWorld.CommonTimeManager.TryGetEndTime(m_eventCfg.timelimit, out var endTime);
		_ = 1;
		mEndTime = endTime;
		m_txtRemainTime.Value = TimeUtility.LeftCountdownShow(mEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_timer.RemoveTimer(TimerTag);
		m_timer.AddTimer(TimerTag, RefreshTimerCB, 1f);
		mShowCdtList.Clear();
		for (int i = 0; i < mLockCdtCfgList.Count; i++)
		{
			List<int> list = mLockCdtCfgList.get_Item(i);
			if (!AzurWorld.ConditionMgr.CheckCond(list))
			{
				mShowCdtList.Add(list);
			}
		}
		m_listModuleLock.Count = mShowCdtList.Count;
		bool flag = false;
		if (mShowCdtList.Count > 0)
		{
			flag = true;
		}
		m_bLockState.Value = flag;
		m_bUnlockState.Value = !flag;
		if (!flag)
		{
			GameEventStore store = StoreManager.GetStore<GameEventStore>();
			string key = $"GameAct_EventsInCenter_{m_actId}";
			bool value = store.HaveDailyReddot(key);
			m_bShowBtnReddot.Value = value;
		}
		m_moduleDoubleRewardTipItem.Value.InitPage();
	}

	private void RefreshTimerCB(float deltaTime)
	{
		string value = TimeUtility.LeftCountdownShow(mEndTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		m_txtRemainTime.Value = value;
	}

	private void OnList_AddCondition(GameObject go, int index, bool isAnim, CellLockCondition cell)
	{
		if (index >= mShowCdtList.Count)
		{
			return;
		}
		mShowCdtList.get_Item(index);
		if (m_eventCfg.lockJump.Count > index)
		{
			int lockJumpId = m_eventCfg.lockJump.get_Item(index);
			string lockDesc = "";
			if (m_eventCfg.lockText.Count > index)
			{
				lockDesc = m_eventCfg.lockText.get_Item(index).value;
			}
			cell.UpdateView(lockJumpId, lockDesc);
		}
	}

	private void OnClickHelp()
	{
		PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
		pageCommonIntroductionNewParams.groupId = m_eventCfg.help;
		UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
	}

	private void OnClickGoto()
	{
		m_bShowBtnReddot.Value = false;
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		string key = $"GameAct_EventsInCenter_{m_actId}";
		store.HaveDailyReddot(key);
		int commonJump = m_eventCfg.commonJump;
		AzurWorld.JumpMgr.JumpToCs(commonJump);
	}

	private void ScreenFitter()
	{
		if (ResolutionUtility.CheckSuperWidthScreen())
		{
			m_bgPos.Value = new Vector2(0f, -225f);
		}
	}
}
