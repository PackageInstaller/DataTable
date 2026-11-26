using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleGameEvent_BondsMission : ModuleGameEvent_Base
{
	protected const string TEXT_DATE = "textDate";

	protected const string TEXT_TITLE = "textTitle";

	protected const string TEXT_DESC = "textDesc";

	protected const string BG_IMG = "bg_img";

	protected const string TITLE_IMG = "title_img";

	protected const string SHOW_VIEW = "showView";

	protected const string SHOW_COMPLETE = "showComplete";

	protected const string SHOW_LOCK = "showLock";

	protected const string MODULE_LOCK_CONDITION = "moduleLockCondition";

	protected const string LIST_REWARD = "listReward";

	protected const string ON_CLICK_GO = "OnClick_Go";

	protected const string ON_CLICK_HELP = "onClick_help";

	protected LTextMeshProUGUIBinderWrap<string> m_textDate;

	protected LTextMeshProUGUIBinderWrap<string> m_textTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_textDesc;

	protected LImageBinderWrap<string> m_bgImg;

	protected LImageBinderWrap<string> m_titleImg;

	protected GameObjectBinderWrapBool m_showView;

	protected GameObjectBinderWrapBool m_showComplete;

	protected GameObjectBinderWrapBool m_showLock;

	protected UIBindingBinderWrap<CellLockCondition> m_moduleLockCondition;

	protected LListBinderModuleWrap<CellIconBag> m_listReward;

	protected LButtonBinderWrap<UnityAction> m_onClickGo;

	protected LButtonBinderWrap<UnityAction> m_onClickHelp;

	protected const string REWARD_LIST = "rewardList";

	protected const string STATE_CTRL = "stateCtrl";

	protected ScrollRect m_rewardList;

	protected LUIStateController m_stateCtrl;

	private const string BONDSMISSION_TIMER = "BondsMission_Timer";

	private const string STATE_NORMAL = "normalScreen";

	private const string STATE_WIDE = "wideScreen";

	private const string STATE_ULTRA_WIDE = "ultraWideScreen";

	private int m_actId;

	private int m_helpGroupId;

	private int m_commonJump;

	private bool m_isUnlock;

	private TimerComponent m_timer;

	private ulong m_endTime;

	private List<RewardData> m_rewardDataList = new List<RewardData>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardList = bind.GetComponent<ScrollRect>("rewardList");
		m_stateCtrl = bind.GetComponent<LUIStateController>("stateCtrl");
		m_textDate = new LTextMeshProUGUIBinderWrap<string>("textDate", bind);
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("textTitle", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("textDesc", bind);
		m_bgImg = new LImageBinderWrap<string>("bg_img", bind);
		m_titleImg = new LImageBinderWrap<string>("title_img", bind);
		m_showView = new GameObjectBinderWrapBool("showView", bind);
		m_showComplete = new GameObjectBinderWrapBool("showComplete", bind);
		m_showLock = new GameObjectBinderWrapBool("showLock", bind);
		m_moduleLockCondition = new UIBindingBinderWrap<CellLockCondition>("moduleLockCondition", bind, this);
		m_listReward = new LListBinderModuleWrap<CellIconBag>("listReward", bind, this);
		m_onClickGo = new LButtonBinderWrap<UnityAction>("OnClick_Go", bind);
		m_onClickHelp = new LButtonBinderWrap<UnityAction>("onClick_help", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLockCondition.Dispose();
		m_listReward.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_timer = AddComponent<TimerComponent>();
		m_onClickGo.Add = OnClickGo;
		m_onClickHelp.Add = OnClickHelp;
		m_listReward.SetOnAddAction(OnRewardListAdd);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_helpGroupId = 1;
		m_isUnlock = false;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			int width = Screen.width;
			int height = Screen.height;
			string toUIState = "normalScreen";
			if (width * 9 > height * 21)
			{
				toUIState = "ultraWideScreen";
			}
			else if (width * 9 > height * 16)
			{
				toUIState = "wideScreen";
			}
			m_stateCtrl.SetToUIState(toUIState);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_actId != 0 && m_rewardList != null)
		{
			m_rewardList.horizontalNormalizedPosition = 0f;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		DisposeTimer();
		m_onClickGo.Remove = OnClickGo;
		m_onClickHelp.Remove = OnClickHelp;
		m_listReward.SetOnAddAction(null);
	}

	public override void SetActId(int actId, bool isRefresh)
	{
		m_actId = actId;
		RefreshView();
	}

	private void RefreshView()
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_actId);
		if (data == null)
		{
			return;
		}
		TDGameEventsCompanion data2 = TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetData(m_actId);
		int num = 0;
		if (data2 != null)
		{
			num = data2.task_id;
			m_bgImg.Value = GetFirstRes(data2.bg_img);
			m_titleImg.Value = GetFirstRes(data2.title_img);
		}
		else
		{
			m_bgImg.Value = "";
			m_titleImg.Value = "";
		}
		TDTask value = ((num != 0) ? TDBaseTable<TDTaskTable, TDTask, int>.GetData(num) : default(TDTask));
		if (value != null)
		{
			m_textTitle.Value = value.name.value;
			m_textDesc.Value = value.desc.value;
		}
		else
		{
			m_textTitle.Value = "";
			m_textDesc.Value = "";
		}
		m_helpGroupId = data.help;
		m_commonJump = data.commonJump;
		m_rewardDataList = DataUtil.ParseRewardConfig(data.rewardShow);
		m_listReward.Count = m_rewardDataList.Count;
		List<List<int>> list = AzurWorld.ConditionMgr.ParseConditionStrGroup(data.condition);
		m_isUnlock = list.Count > 0 && AzurWorld.ConditionMgr.CheckCond(list.get_Item(0));
		m_showLock.Value = !m_isUnlock;
		if (!m_isUnlock)
		{
			int lockJumpId = ((data.lockJump != null && data.lockJump.Count > 0) ? data.lockJump.get_Item(0) : 0);
			string lockDesc = ((data.lockText != null && data.lockText.Count > 0) ? data.lockText.get_Item(0).value : "");
			m_moduleLockCondition.Value.UpdateView(lockJumpId, lockDesc);
		}
		bool flag = AzurWorld.TaskMgr.IsFinishTask(num);
		m_showView.Value = m_isUnlock && !flag;
		m_showComplete.Value = flag;
		if (AzurWorld.CommonTimeManager.TryGetEndTime(data.timelimit, out var endTime))
		{
			m_endTime = endTime;
			m_textDate.Value = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			if ((double)m_endTime - TimeUtility.NowServer > 0.0)
			{
				StartTimer();
			}
			else
			{
				DisposeTimer();
			}
		}
	}

	private static string GetFirstRes(string[] resList)
	{
		if (resList == null || resList.Length == 0)
		{
			return "";
		}
		return resList[0];
	}

	private void StartTimer()
	{
		DisposeTimer();
		m_timer.AddTimer("BondsMission_Timer", OnTimerRefresh, 1f);
	}

	private void OnTimerRefresh(float deltaTime)
	{
		m_textDate.Value = TimeUtility.LeftCountdownShow(m_endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
	}

	private void DisposeTimer()
	{
		m_timer?.RemoveTimer("BondsMission_Timer");
	}

	private void OnClickGo()
	{
		if (m_isUnlock && m_commonJump != 0)
		{
			AzurWorld.JumpMgr.JumpToCs(m_commonJump);
		}
	}

	private void OnClickHelp()
	{
		if (m_helpGroupId != 0)
		{
			PageCommonIntroductionNewParams pageCommonIntroductionNewParams = ClassManager.Get<PageCommonIntroductionNewParams>();
			pageCommonIntroductionNewParams.groupId = m_helpGroupId;
			UIManager.Open<PageCommonIntroductionNew>(pageCommonIntroductionNewParams);
		}
	}

	private void OnRewardListAdd(GameObject go, int index, bool isAnim, CellIconBag cell)
	{
		if (index >= 0 && index < m_rewardDataList.Count)
		{
			RewardData rewardData = m_rewardDataList.get_Item(index);
			cell.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
		}
	}
}
