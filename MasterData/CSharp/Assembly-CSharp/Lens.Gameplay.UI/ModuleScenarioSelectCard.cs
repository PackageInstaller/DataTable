using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSelectCard : UIModule
{
	protected const string IMG_HEAD = "img_head";

	protected const string TXT_TITLE = "txt_title";

	protected const string GO_LOCK = "go_lock";

	protected const string TXT_LOCK = "txt_lock";

	protected const string GO_PASS = "go_pass";

	protected const string BTN_HEAD = "btn_head";

	protected const string IMG_BIG_HEAD = "img_big_head";

	protected const string TXT_BIG_TITLE = "txt_big_title";

	protected const string GO_BIG_PASS = "go_big_pass";

	protected const string BTN_BIG_UNFOLD = "btn_big_unfold";

	protected const string FOLD = "fold";

	protected const string UNFOLD = "unfold";

	protected LImageBinderWrap<string> m_imgHead;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_goLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected GameObjectBinderWrapBool m_goPass;

	protected LButtonBinderWrap<UnityAction> m_btnHead;

	protected LImageBinderWrap<string> m_imgBigHead;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBigTitle;

	protected GameObjectBinderWrapBool m_goBigPass;

	protected LButtonBinderWrap<UnityAction> m_btnBigUnfold;

	protected GameObjectBinderWrapBool m_fold;

	protected GameObjectBinderWrapBool m_unfold;

	protected const string IMG_BG = "ImgBg";

	protected const string IMG_CHA = "img_Cha";

	protected const string IMG_CHA_LOCK = "img_ChaLock";

	protected const string FOLD_BUTTON = "fold_Button";

	protected const string REDDOT_ROOT = "reddotRoot";

	protected RectTransform m_imgBg;

	protected RectTransform m_imgCha;

	protected RectTransform m_imgChaLock;

	protected LButton m_foldBtn;

	protected RectTransform m_reddotRoot;

	private Action m_action;

	private int m_startingId;

	private int m_dataId;

	private string m_trueEndingReddotKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_foldBtn = bind.GetComponent<LButton>("fold_Button");
		m_reddotRoot = bind.GetComponent<RectTransform>("reddotRoot");
		m_imgBg = bind.GetComponent<RectTransform>("ImgBg");
		m_imgCha = bind.GetComponent<RectTransform>("img_Cha");
		m_imgChaLock = bind.GetComponent<RectTransform>("img_ChaLock");
		m_imgHead = new LImageBinderWrap<string>("img_head", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txt_lock", bind);
		m_goPass = new GameObjectBinderWrapBool("go_pass", bind);
		m_btnHead = new LButtonBinderWrap<UnityAction>("btn_head", bind);
		m_imgBigHead = new LImageBinderWrap<string>("img_big_head", bind);
		m_txtBigTitle = new LTextMeshProUGUIBinderWrap<string>("txt_big_title", bind);
		m_goBigPass = new GameObjectBinderWrapBool("go_big_pass", bind);
		m_btnBigUnfold = new LButtonBinderWrap<UnityAction>("btn_big_unfold", bind);
		m_fold = new GameObjectBinderWrapBool("fold", bind);
		m_unfold = new GameObjectBinderWrapBool("unfold", bind);
	}

	public override void Created()
	{
		m_btnHead.Add = OnFoldClick;
		m_btnBigUnfold.Add = OnUnfoldClick;
	}

	public override void OnClose()
	{
		UnbindTrueEndingReddot();
		base.OnClose();
	}

	public override void Destroy()
	{
		UnbindTrueEndingReddot();
		base.Destroy();
		m_btnHead.Remove = OnFoldClick;
		m_btnBigUnfold.Remove = OnUnfoldClick;
	}

	public void InitDate(int dataId, int startingId)
	{
		m_dataId = dataId;
		m_startingId = startingId;
		string headImg = GetHeadImg(dataId);
		RefreshHeadIcon(headImg);
		string title = GetTitle(dataId);
		RefreshTitle(title);
		EModuleScenarioStoryUnLockType unLockType = GetUnLockType(dataId);
		RefreshState(unLockType);
		string unlock = GetUnlock(dataId, unLockType);
		SetLockText(unlock);
		SetPassState(AzurWorld.scenarioManager.GlobalData.IsStartingEnd(AzurWorld.scenarioManager.GlobalData.CurSelectionID, startingId));
		if (unLockType == EModuleScenarioStoryUnLockType.Condition || unLockType == EModuleScenarioStoryUnLockType.TimeCD)
		{
			m_imgChaLock.gameObject.SetActive(value: true);
			m_imgCha.gameObject.SetActive(value: false);
		}
		else
		{
			m_imgChaLock.gameObject.SetActive(value: false);
			m_imgCha.gameObject.SetActive(value: true);
		}
		m_foldBtn.SetShouldBeManaged(unLockType == EModuleScenarioStoryUnLockType.Opened);
		BindTrueEndingReddot();
	}

	public void SetAction(Action action)
	{
		m_action = action;
	}

	public void RemoveAction()
	{
		m_action = null;
	}

	public void SwitchFold(bool isFold)
	{
		m_fold.Value = isFold;
		m_unfold.Value = !isFold;
	}

	private void OnFoldClick()
	{
		if (GetUnLockType(m_dataId) == EModuleScenarioStoryUnLockType.Opened)
		{
			m_action?.Invoke();
		}
	}

	private void OnUnfoldClick()
	{
		if (GetUnLockType(m_dataId) == EModuleScenarioStoryUnLockType.Opened)
		{
			m_action?.Invoke();
		}
	}

	private void BindTrueEndingReddot()
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(m_dataId);
		ScenarioDataHelper dataHelper = AzurWorld.scenarioManager.DataHelper;
		if (m_reddotRoot == null || data == null || !dataHelper.IsStartingTrueEnding(data.systemId, m_startingId))
		{
			UnbindTrueEndingReddot();
			return;
		}
		string text = $"ScenarioTrueEndingStarting_{data.systemId}";
		if (m_trueEndingReddotKey != text)
		{
			UnbindTrueEndingReddot();
			m_trueEndingReddotKey = text;
			AzurWorld.RedDotMgr.BindRedDotRenderer(text, new RedDotRenderConfig(m_reddotRoot, default, ERedDotRenderType.Normal, ERedDotPosition.Center));
		}
		AzurWorld.RedDotMgr.MarkDirty(text);
	}

	private void UnbindTrueEndingReddot()
	{
		if (!string.IsNullOrEmpty(m_trueEndingReddotKey))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_trueEndingReddotKey);
			m_trueEndingReddotKey = null;
		}
	}

	private string GetHeadImg(int dataId)
	{
		_ = string.Empty;
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		int num = 0;
		if (data != null && data.initialCharacter != null && data.initialCharacter.Count > 0)
		{
			num = data.initialCharacter.get_Item(0);
		}
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(num, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data2 = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(num, level);
		if (data2 != null)
		{
			_ = data2.assistoriginid;
		}
		return string.Empty;
	}

	private string GetTitle(int dataId)
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.startingName.value;
	}

	private string GetUnlock(int dataId, EModuleScenarioStoryUnLockType state)
	{
		string result = string.Empty;
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		if (data == null)
		{
			return string.Empty;
		}
		switch (state)
		{
		case EModuleScenarioStoryUnLockType.TimeCD:
		{
			string arg = TimeUtility.LeftCountdownShow(TimeUtility.DateTimeToTimestamp(TimeUtility.TimestampToDateTime(AzurWorld.scenarioManager.RuntimeData.TimeInfo.startTime).Date.AddDays(data.unlockTime).AddHours(4.0)));
			result = TDWordsTable.Get("ui_event_unlock_tips_time", arg);
			break;
		}
		case EModuleScenarioStoryUnLockType.Condition:
			result = data.unlockDesc.value;
			break;
		}
		return result;
	}

	private void RefreshState(EModuleScenarioStoryUnLockType state)
	{
		switch (state)
		{
		case EModuleScenarioStoryUnLockType.Opened:
			SetLockState(isLocked: false);
			SetLockAlpha(1f);
			break;
		case EModuleScenarioStoryUnLockType.End:
			SetLockState(isLocked: false);
			SetLockAlpha(1f);
			break;
		case EModuleScenarioStoryUnLockType.TimeCD:
			SetLockState(isLocked: true);
			SetLockAlpha(0.75f);
			break;
		case EModuleScenarioStoryUnLockType.Condition:
			SetLockState(isLocked: true);
			SetLockAlpha(0.75f);
			break;
		}
	}

	private EModuleScenarioStoryUnLockType GetUnLockType(int dataId)
	{
		TDGameEventsCulStarting data = TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetData(dataId);
		if (data == null)
		{
			return EModuleScenarioStoryUnLockType.Opened;
		}
		List<int> conditions = GetConditions(data);
		int unlockTime = data.unlockTime;
		return GetUnLockType(conditions, unlockTime);
	}

	private static List<int> GetConditions(TDGameEventsCulStarting config)
	{
		List<int> resultList = new List<int>();
		config.condition.ToListInt(ref resultList);
		return resultList;
	}

	private EModuleScenarioStoryUnLockType GetUnLockType(List<int> conditions, int unlockTimeOffset)
	{
		ActivityConf timeInfo = AzurWorld.scenarioManager.RuntimeData.TimeInfo;
		if (timeInfo == null)
		{
			return EModuleScenarioStoryUnLockType.Opened;
		}
		bool flag = conditions.Count == 0 || AzurWorld.ConditionMgr.CheckCond(conditions);
		double num = TimeUtility.DateTimeToTimestamp(TimeUtility.TimestampToDateTime(timeInfo.startTime).Date.AddDays(unlockTimeOffset).AddHours(4.0));
		if ((double)timeInfo.endTime > TimeUtility.NowServer)
		{
			if (num <= TimeUtility.NowServer)
			{
				if (!flag)
				{
					return EModuleScenarioStoryUnLockType.Condition;
				}
				return EModuleScenarioStoryUnLockType.Opened;
			}
			if (!flag)
			{
				return EModuleScenarioStoryUnLockType.Condition;
			}
			return EModuleScenarioStoryUnLockType.TimeCD;
		}
		return EModuleScenarioStoryUnLockType.End;
	}

	private void RefreshTitle(string title)
	{
		if (!string.IsNullOrEmpty(title))
		{
			m_txtTitle.Value = title;
			m_txtBigTitle.Value = title;
		}
	}

	private void RefreshHeadIcon(string headIcon)
	{
		if (!string.IsNullOrEmpty(headIcon))
		{
			m_imgHead.Value = headIcon;
			m_imgBigHead.Value = headIcon;
		}
	}

	private void SetLockState(bool isLocked)
	{
		m_goLock.Value = isLocked;
	}

	private void SetPassState(bool isPassed)
	{
		m_goPass.Value = isPassed;
		m_goBigPass.Value = isPassed;
	}

	private void SetLockText(string text)
	{
		m_txtLock.Value = text;
	}

	private void SetLockAlpha(float alpha)
	{
		if (m_imgBg != null && m_imgBg.GetComponent<CanvasGroup>() != null)
		{
			m_imgBg.GetComponent<CanvasGroup>().alpha = alpha;
		}
	}
}
