using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioTips")]
public class PageScenarioTips : Page
{
	private enum ETipDisplayPolicy
	{
		ShowTop,
		ShowMainByCount,
		HideKeepQueue
	}

	protected const string PANEL_TOP = "panelTop";

	protected const string PANEL_BIG = "panelBig";

	protected const string PANEL_MID = "panelMid";

	protected const string CELL_TIP_TEXT = "cellTipText";

	protected const string CELL_TIP_NAME_DESC = "cellTipNameDesc";

	protected const string CELL_TIP_HEROBOND = "cellTipHerobond";

	protected RectTransform m_panelTop;

	protected RectTransform m_panelBig;

	protected RectTransform m_panelMid;

	protected RectTransform m_cellTipText;

	protected RectTransform m_cellTipNameDesc;

	protected RectTransform m_cellTipHerobond;

	private RectTransform rectScrollView;

	private ScrollRect scrollRect;

	private GameObject goTipText;

	private GameObject goTipNameDesc;

	private GameObject goTipHerobond;

	private ListComponent<CellTipText> childrenTipText;

	private ListComponent<CellTipHeroBond> childrenTipHeroBond;

	private ListComponent<CellTipKiboUp> childrenTipKiboUp;

	private TimerComponent timerCom;

	private readonly Queue<(EScenarioEvent type, int id, int extra)> tipQueue = new Queue<(EScenarioEvent, int, int)>();

	private readonly Dictionary<object, Tweener> cellHeightTweens = new Dictionary<object, Tweener>();

	private bool isQueuePaused = true;

	private bool isTipEntering;

	private bool isNextPlayScheduled;

	private (EScenarioEvent type, int id, int extra) currentTip;

	private object currentCell;

	private bool isMainPanelChoiceLocked;

	private int lockedMainPanelPoint;

	private int curPanelPoint;

	private bool hasLastTipState;

	private EStateType lastTipState;

	private bool hasLastTipShowState;

	private bool lastTipShowState;

	private const string TIP_QUEUE_TIMER = "pageScenarioTips_tipQueueTimer";

	private const bool SLIDE_ONLY_WHEN_OVERFLOW = false;

	private const int PANEL_POINT_BIG = 0;

	private const int PANEL_POINT_TOP = 1;

	private const int PANEL_POINT_MID = 2;

	public static float TIP_QUEUE_INTERVAL = 0.2f;

	public static float TIP_BATCH_COLLECT_DELAY = 0.2f;

	public static float TIP_TWEEN_DELAY = 0f;

	public static float time = 2f;

	public static int TIP_MID_MAX_COUNT = 4;

	private const int TEST_RANDOM_COUNT_MIN = 3;

	private const int TEST_RANDOM_COUNT_MAX = 5;

	private const int TEST_SKILL_ID_MIN = 101;

	private const int TEST_SKILL_ID_MAX = 106;

	private const int TEST_ASSIST_ID_MIN = 100;

	private const int TEST_ASSIST_ID_MAX = 118;

	private const int TEST_STATUS_ID_MIN = 10001;

	private const int TEST_STATUS_ID_MAX = 10060;

	private const int TEST_TRAIN_ID_MIN = 1;

	private const int TEST_TRAIN_ID_MAX = 20;

	private const int TEST_TRAIN_ASSETID_MIN = 136;

	private const int TEST_TRAIN_ASSETID_MAX = 137;

	private const int TEST_ASSIST_IDPET_MIN = 65;

	private const int TEST_ASSIST_IDPET_MAX = 135;

	public bool HasWaitingTipCached { get; private set; }

	protected virtual bool Enable
	{
		get
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage is PageRaisingScenarioMain || topPage is PageScenarioTravel)
			{
				return true;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_panelTop = bind.GetComponent<RectTransform>("panelTop");
		m_panelBig = bind.GetComponent<RectTransform>("panelBig");
		m_panelMid = bind.GetComponent<RectTransform>("panelMid");
		m_cellTipText = bind.GetComponent<RectTransform>("cellTipText");
		m_cellTipNameDesc = bind.GetComponent<RectTransform>("cellTipNameDesc");
		m_cellTipHerobond = bind.GetComponent<RectTransform>("cellTipHerobond");
	}

	public override void Created()
	{
		goTipText = bind.GetComponent<RectTransform>("cellTipText").gameObject;
		goTipNameDesc = bind.GetComponent<RectTransform>("cellTipNameDesc").gameObject;
		goTipHerobond = bind.GetComponent<RectTransform>("cellTipHerobond").gameObject;
		childrenTipText = AddComponent<ListComponent<CellTipText>>();
		childrenTipHeroBond = AddComponent<ListComponent<CellTipHeroBond>>();
		childrenTipKiboUp = AddComponent<ListComponent<CellTipKiboUp>>();
		timerCom = AddComponent<TimerComponent>();
		InitTemplateCell(goTipText);
		InitTemplateCell(goTipNameDesc);
		InitTemplateCell(goTipHerobond);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterScenarioEvents();
		SyncTipStateWithCurrentState();
		UIManager.RegisterEvent(EUIStatus.Opened, _OnOpenPage);
		UIManager.RegisterEvent(EUIStatus.Closed, _OnOpenPage);
	}

	private void _OnOpenPage(EUIStatus eType, VarList args)
	{
		string text = args.GetString(0);
		if (text != null && text == "pageTipBubbleNew" && eType == EUIStatus.Opened)
		{
			return;
		}
		if (Enable)
		{
			if (isQueuePaused)
			{
				ResumeTipQueue();
			}
		}
		else
		{
			PauseTipQueue();
		}
	}

	public override void OnClose()
	{
		UnregisterScenarioEvents();
		StopNextTipTimer();
		timerCom.RemoveTimer("pageScenarioTips_tipQueueTimer");
		KillAllHeightTweens();
		tipQueue.Clear();
		DropCurrentEnteringTip();
		ClearShownTips();
		ResetMainPanelChoiceLock();
		SetTipPanelsVisible(visible: false);
		RefreshWaitingTipState();
		UIManager.UnregisterEvent(EUIStatus.Opened, _OnOpenPage);
		UIManager.UnregisterEvent(EUIStatus.Closed, _OnOpenPage);
		base.OnClose();
	}

	private void RegisterScenarioEvents()
	{
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataTrainLvUp, OnTrainLvUp);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataHeroBondUp, OnHeroBondUp);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataPetUpgrade, OnKiboUpgrade);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataNewStatus, OnNewStatus);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataNewSkill, OnNewSkill);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataNewAssist, OnNewAssist);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataHeroBondTrain, OnHeroBondTrain);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void UnregisterScenarioEvents()
	{
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataTrainLvUp, OnTrainLvUp);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataHeroBondUp, OnHeroBondUp);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataPetUpgrade, OnKiboUpgrade);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataNewStatus, OnNewStatus);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataNewSkill, OnNewSkill);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataNewAssist, OnNewAssist);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataHeroBondTrain, OnHeroBondTrain);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVStateChanged, OnStateChanged);
	}

	private void OnStateChanged(EScenarioEvent id, VarList args)
	{
		SyncTipStateWithCurrentState(clearOnFirstSync: true);
	}

	private void OnTrainLvUp(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataTrainLvUp, args.GetInt(0), args.GetInt(1));
	}

	private void OnNewStatus(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataNewStatus, args.GetInt(0));
	}

	private void OnNewAssist(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataNewAssist, args.GetInt(0));
	}

	private void OnNewSkill(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataNewSkill, args.GetInt(0));
	}

	private void OnHeroBondTrain(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataHeroBondTrain, args.GetInt(0));
	}

	private void OnHeroBondUp(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataHeroBondUp, args.GetInt(0));
	}

	private void OnKiboUpgrade(EScenarioEvent id, VarList args)
	{
		EnqueueTip(EScenarioEvent.CVDataPetUpgrade, args.GetInt(0));
	}

	private ETipDisplayPolicy GetCurrentTipDisplayPolicy()
	{
		switch (AzurWorld.scenarioManager.StateMachine.curStateType)
		{
		case EStateType.StateTrainReady:
		case EStateType.StateTraining:
		case EStateType.StateRaisingMainTrain:
		case EStateType.StateRaisingMainTrial:
			return ETipDisplayPolicy.ShowMainByCount;
		case EStateType.StateTravelReady:
			return ETipDisplayPolicy.ShowTop;
		default:
			return ETipDisplayPolicy.HideKeepQueue;
		}
	}

	private bool IsShowPolicy(ETipDisplayPolicy policy)
	{
		if (policy != ETipDisplayPolicy.ShowTop)
		{
			return policy == ETipDisplayPolicy.ShowMainByCount;
		}
		return true;
	}

	private int GetPanelPointByPolicy(ETipDisplayPolicy policy)
	{
		return policy switch
		{
			ETipDisplayPolicy.ShowTop => 1, 
			ETipDisplayPolicy.ShowMainByCount => lockedMainPanelPoint, 
			_ => curPanelPoint, 
		};
	}

	private bool ShouldClearTipsOnEnterState(EStateType state)
	{
		if (state == EStateType.StateTrainReady)
		{
			return true;
		}
		return false;
	}

	private void SyncTipStateWithCurrentState(bool clearOnFirstSync = false)
	{
		EStateType curStateType = AzurWorld.scenarioManager.StateMachine.curStateType;
		bool flag = !hasLastTipState;
		if (flag || lastTipState != curStateType)
		{
			hasLastTipState = true;
			lastTipState = curStateType;
			if ((!flag | clearOnFirstSync) && ShouldClearTipsOnEnterState(curStateType))
			{
				ClearTipsForEnterState();
			}
			ApplyCurrentTipDisplayPolicy();
		}
	}

	private void ApplyCurrentTipDisplayPolicy()
	{
		ETipDisplayPolicy currentTipDisplayPolicy = GetCurrentTipDisplayPolicy();
		if (IsShowPolicy(currentTipDisplayPolicy))
		{
			if (isMainPanelChoiceLocked)
			{
				SwitchTipPanel(GetPanelPointByPolicy(currentTipDisplayPolicy));
				SetTipPanelsVisible(visible: true);
			}
			isQueuePaused = false;
			TryStartTipQueue();
		}
		else
		{
			PauseTipQueue();
		}
	}

	private void EnsureMainPanelChoiceLocked()
	{
		if (!isMainPanelChoiceLocked)
		{
			isMainPanelChoiceLocked = true;
			int count = tipQueue.Count;
			lockedMainPanelPoint = ((count <= TIP_MID_MAX_COUNT) ? 2 : 0);
		}
	}

	private void ResetMainPanelChoiceLock()
	{
		isMainPanelChoiceLocked = false;
		lockedMainPanelPoint = 0;
	}

	private void TryReleaseMainPanelChoiceLockIfIdle()
	{
		if (isMainPanelChoiceLocked && tipQueue.Count <= 0 && !isTipEntering && GetShownTipCellCount() <= 0)
		{
			ResetMainPanelChoiceLock();
		}
	}

	private void SetTipPanelsVisible(bool visible)
	{
		if (m_panelBig != null)
		{
			m_panelBig.gameObject.SetActive(visible && curPanelPoint == 0);
		}
		if (m_panelTop != null)
		{
			m_panelTop.gameObject.SetActive(visible && curPanelPoint == 1);
		}
		if (m_panelMid != null)
		{
			m_panelMid.gameObject.SetActive(visible && curPanelPoint == 2);
		}
	}

	private void SwitchTipPanel(int panelPoint)
	{
		if (curPanelPoint != panelPoint)
		{
			RequeueCurrentEnteringTip();
			ClearShownTips();
			curPanelPoint = panelPoint;
			RefreshWaitingTipState();
		}
	}

	private RectTransform GetPanelContent()
	{
		return curPanelPoint switch
		{
			1 => m_panelTop, 
			2 => m_panelMid, 
			_ => m_panelBig, 
		};
	}

	private void EnqueueTip(EScenarioEvent type, int id, int extra = 0)
	{
		SyncTipStateWithCurrentState();
		tipQueue.Enqueue((type, id, extra));
		RefreshWaitingTipState();
		ETipDisplayPolicy currentTipDisplayPolicy = GetCurrentTipDisplayPolicy();
		if (!IsShowPolicy(currentTipDisplayPolicy))
		{
			PauseTipQueue();
			return;
		}
		if (isMainPanelChoiceLocked)
		{
			SwitchTipPanel(GetPanelPointByPolicy(currentTipDisplayPolicy));
			SetTipPanelsVisible(visible: true);
		}
		isQueuePaused = false;
		TryStartTipQueue();
	}

	private void TryStartTipQueue()
	{
		if (!isQueuePaused && !isTipEntering && !isNextPlayScheduled && tipQueue.Count > 0)
		{
			float delay = (isMainPanelChoiceLocked ? 0f : TIP_BATCH_COLLECT_DELAY);
			ScheduleNextTip(delay);
		}
	}

	private void PlayNextTip()
	{
		StopNextTipTimer();
		if (isQueuePaused)
		{
			return;
		}
		ETipDisplayPolicy currentTipDisplayPolicy = GetCurrentTipDisplayPolicy();
		if (!IsShowPolicy(currentTipDisplayPolicy))
		{
			PauseTipQueue();
			return;
		}
		if (tipQueue.Count <= 0)
		{
			RefreshWaitingTipState();
			TryReleaseMainPanelChoiceLockIfIdle();
			return;
		}
		EnsureMainPanelChoiceLocked();
		SwitchTipPanel(GetPanelPointByPolicy(currentTipDisplayPolicy));
		SetTipPanelsVisible(visible: true);
		currentTip = tipQueue.Dequeue();
		currentCell = null;
		isTipEntering = true;
		RefreshWaitingTipState();
		if (!HandleTip(currentTip.type, currentTip.id, currentTip.extra))
		{
			FinishCurrentTip(0f);
		}
	}

	private void ScheduleNextTip(float delay)
	{
		StopNextTipTimer();
		if (delay <= 0f)
		{
			PlayNextTip();
			return;
		}
		isNextPlayScheduled = true;
		timerCom.AddTimer("pageScenarioTips_tipQueueTimer", OnNextTipTimer, delay);
	}

	private void OnNextTipTimer(float deltaTime)
	{
		StopNextTipTimer();
		PlayNextTip();
	}

	private void StopNextTipTimer()
	{
		if (isNextPlayScheduled)
		{
			timerCom.RemoveTimer("pageScenarioTips_tipQueueTimer");
			isNextPlayScheduled = false;
		}
	}

	public void PauseTipQueue()
	{
		StopNextTipTimer();
		isQueuePaused = true;
		RequeueCurrentEnteringTip();
		ClearShownTips();
		ResetMainPanelChoiceLock();
		SetTipPanelsVisible(visible: false);
		RefreshWaitingTipState();
	}

	public void ResumeTipQueue()
	{
		SyncTipStateWithCurrentState();
		ETipDisplayPolicy currentTipDisplayPolicy = GetCurrentTipDisplayPolicy();
		if (!IsShowPolicy(currentTipDisplayPolicy))
		{
			PauseTipQueue();
			return;
		}
		SwitchTipPanel(GetPanelPointByPolicy(currentTipDisplayPolicy));
		SetTipPanelsVisible(visible: true);
		isQueuePaused = false;
		TryStartTipQueue();
	}

	public void ClearPendingTipQueue()
	{
		ClearTipQueueAndHide();
	}

	private void ClearTipQueueAndHide()
	{
		StopNextTipTimer();
		tipQueue.Clear();
		DropCurrentEnteringTip();
		ClearShownTips();
		ResetMainPanelChoiceLock();
		isQueuePaused = true;
		SetTipPanelsVisible(visible: false);
		RefreshWaitingTipState();
	}

	private void ClearTipsForEnterState()
	{
		StopNextTipTimer();
		tipQueue.Clear();
		DropCurrentEnteringTip();
		ClearShownTips();
		ResetMainPanelChoiceLock();
		RefreshWaitingTipState();
	}

	private void PushTipToFront((EScenarioEvent type, int id, int extra) tip)
	{
		(EScenarioEvent, int, int)[] array = tipQueue.ToArray();
		tipQueue.Clear();
		tipQueue.Enqueue(tip);
		for (int i = 0; i < array.Length; i++)
		{
			tipQueue.Enqueue(array[i]);
		}
	}

	private void RequeueCurrentEnteringTip()
	{
		if (isTipEntering)
		{
			PushTipToFront(currentTip);
			isTipEntering = false;
			currentCell = null;
		}
	}

	private void DropCurrentEnteringTip()
	{
		if (isTipEntering)
		{
			isTipEntering = false;
			currentCell = null;
		}
	}

	protected void CancelEnteringIfCell(object cell)
	{
		if (isTipEntering && currentCell != null && currentCell == cell)
		{
			FinishCurrentTip(TIP_QUEUE_INTERVAL);
		}
	}

	private void FinishCurrentTip(float nextDelay)
	{
		if (!isTipEntering)
		{
			return;
		}
		isTipEntering = false;
		currentCell = null;
		RefreshWaitingTipState();
		if (isQueuePaused)
		{
			return;
		}
		if (tipQueue.Count <= 0)
		{
			TryReleaseMainPanelChoiceLockIfIdle();
			return;
		}
		ETipDisplayPolicy currentTipDisplayPolicy = GetCurrentTipDisplayPolicy();
		if (!IsShowPolicy(currentTipDisplayPolicy))
		{
			PauseTipQueue();
		}
		else
		{
			ScheduleNextTip(nextDelay);
		}
	}

	private void RefreshWaitingTipState()
	{
		bool flag = (HasWaitingTipCached = tipQueue.Count > 0 || isTipEntering || GetShownTipCellCount() > 0);
		AzurWorld.scenarioManager.DataHelper.TipShow = flag;
		if (!hasLastTipShowState || lastTipShowState != flag)
		{
			hasLastTipShowState = true;
			lastTipShowState = flag;
			AzurWorld.scenarioManager.Dispatch(flag ? EScenarioEvent.VCLeftTipShow : EScenarioEvent.VCLeftTipEnd);
		}
	}

	protected virtual int GetShownTipCellCount()
	{
		int num = 0;
		if (childrenTipText != null)
		{
			num += childrenTipText.Count;
		}
		if (childrenTipHeroBond != null)
		{
			num += childrenTipHeroBond.Count;
		}
		if (childrenTipKiboUp != null)
		{
			num += childrenTipKiboUp.Count;
		}
		return num;
	}

	private bool HandleTip(EScenarioEvent type, int id, int extra = 0)
	{
		return type switch
		{
			EScenarioEvent.CVDataTrainLvUp => ShowTrainLvUp(id, extra), 
			EScenarioEvent.CVDataNewStatus => ShowNewStatus(id), 
			EScenarioEvent.CVDataNewAssist => ShowNewAssist(id), 
			EScenarioEvent.CVDataNewSkill => ShowNewSkill(id), 
			EScenarioEvent.CVDataHeroBondTrain => ShowHeroBondTrain(id), 
			EScenarioEvent.CVDataHeroBondUp => ShowHeroBondUp(id), 
			EScenarioEvent.CVDataPetUpgrade => ShowKiboUpgrade(id), 
			_ => false, 
		};
	}

	protected virtual bool ShowTrainLvUp(int trainOptionID, int beforeLv = 0)
	{
		AzurWorld.scenarioManager.RuntimeData.trainOptionLV.TryGetValue(trainOptionID, out var value);
		TDGameEventsCulTrain value2 = TDBaseTable<TDGameEventsCulTrainTable, TDGameEventsCulTrain, int>.GetInstance().GetConfig(AzurWorld.scenarioManager.RuntimeData.ActivityID, trainOptionID, value);
		if (value2 == null)
		{
			return false;
		}
		GameObject gameObject = NewChildObject(goTipText);
		CellTipText cellTipText = childrenTipText.Spawn(gameObject);
		cellTipText.SetData(isTalent: false, (value2.icon.Length > 1) ? value2.icon[1] : string.Empty, value2.name.value);
		cellTipText.onCloseCallback = RemoveChildTipText;
		cellTipText.time = time;
		return OnCellCreated(cellTipText, gameObject);
	}

	private bool ShowNewStatus(int statusID)
	{
		TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(statusID);
		if (data == null)
		{
			return false;
		}
		GameObject gameObject = NewChildObject(goTipText);
		CellTipText cellTipText = childrenTipText.Spawn(gameObject);
		cellTipText.SetData(isTalent: true, string.Empty, data.statusName.value);
		cellTipText.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipText, gameObject);
	}

	private bool ShowNewAssist(int assistID)
	{
		GameObject gameObject = NewChildObject(goTipHerobond);
		CellTipHeroBond cellTipHeroBond = childrenTipHeroBond.Spawn(gameObject);
		cellTipHeroBond.NewAssist(assistID);
		cellTipHeroBond.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipHeroBond, gameObject);
	}

	private bool ShowNewSkill(int skillID)
	{
		GameObject gameObject = NewChildObject(goTipNameDesc);
		CellTipKiboUp cellTipKiboUp = childrenTipKiboUp.Spawn(gameObject);
		cellTipKiboUp.SetSkillID(skillID);
		cellTipKiboUp.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipKiboUp, gameObject);
	}

	private bool ShowHeroBondTrain(int assistID)
	{
		GameObject gameObject = NewChildObject(goTipHerobond);
		CellTipHeroBond cellTipHeroBond = childrenTipHeroBond.Spawn(gameObject);
		cellTipHeroBond.AssistBondTrain(assistID);
		cellTipHeroBond.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipHeroBond, gameObject);
	}

	private bool ShowHeroBondUp(int assistID)
	{
		GameObject gameObject = NewChildObject(goTipHerobond);
		CellTipHeroBond cellTipHeroBond = childrenTipHeroBond.Spawn(gameObject);
		cellTipHeroBond.AssistLevelup(assistID);
		cellTipHeroBond.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipHeroBond, gameObject);
	}

	private bool ShowKiboUpgrade(int assistID)
	{
		GameObject gameObject = NewChildObject(goTipNameDesc);
		CellTipKiboUp cellTipKiboUp = childrenTipKiboUp.Spawn(gameObject);
		cellTipKiboUp.SetAssistID(assistID);
		cellTipKiboUp.onCloseCallback = RemoveChildTipText;
		return OnCellCreated(cellTipKiboUp, gameObject);
	}

	protected void InitTemplateCell(GameObject template)
	{
		if (template == null)
		{
			return;
		}
		template.SetActive(value: false);
		if (GetPanelContent() != null && template.transform.parent == GetPanelContent())
		{
			LayoutElement layoutElement = template.GetComponent<LayoutElement>();
			if (layoutElement == null)
			{
				layoutElement = template.AddComponent<LayoutElement>();
			}
			layoutElement.ignoreLayout = true;
		}
	}

	protected GameObject NewChildObject(GameObject template)
	{
		GameObject gameObject = Object.Instantiate(template);
		gameObject.transform.SetParent(GetPanelContent(), worldPositionStays: false);
		gameObject.transform.SetAsLastSibling();
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetPanelContent());
		ResetCloneLayoutState(gameObject);
		gameObject.SetActive(value: true);
		return gameObject;
	}

	private void ResetCloneLayoutState(GameObject newGo)
	{
		if (!(newGo == null))
		{
			LayoutElement component = newGo.GetComponent<LayoutElement>();
			if (component != null)
			{
				component.ignoreLayout = false;
			}
			RectTransform rectTransform = newGo.transform as RectTransform;
			if (rectTransform != null)
			{
				rectTransform.localScale = Vector3.one;
			}
		}
	}

	protected bool OnCellCreated(object cell, GameObject newGo)
	{
		if (cell == null || newGo == null)
		{
			return false;
		}
		if (isTipEntering)
		{
			currentCell = cell;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetPanelContent());
		if (!PlayCellHeightRefresh(cell, newGo))
		{
			FinishCurrentTip(TIP_QUEUE_INTERVAL);
		}
		return true;
	}

	private bool PlayCellHeightRefresh(object cell, GameObject newGo)
	{
		LayoutElement layoutElement = EnsureLayoutElement(newGo);
		float targetHeight = CalculatePreferredHeight(newGo);
		if (targetHeight <= 0f)
		{
			return false;
		}
		layoutElement.preferredHeight = targetHeight;
		if (1 == 0)
		{
			return false;
		}
		layoutElement.preferredHeight = 0f;
		KillCellHeightTween(cell);
		float cellEnterTweenDuration = GetCellEnterTweenDuration(cell);
		if (cellEnterTweenDuration <= 0f)
		{
			return false;
		}
		Tweener value = DOVirtual.Float(0f, targetHeight, cellEnterTweenDuration, (float preferredHeight) =>
		{
			if (!(layoutElement == null))
			{
				layoutElement.preferredHeight = preferredHeight;
			}
		}).SetDelay(TIP_TWEEN_DELAY).SetEase(Ease.OutQuart)
			.OnComplete(() =>
			{
				if (layoutElement != null)
				{
					layoutElement.preferredHeight = targetHeight;
				}
				cellHeightTweens.Remove(cell);
				if (currentCell == cell)
				{
					FinishCurrentTip(TIP_QUEUE_INTERVAL);
				}
			});
		cellHeightTweens.set_Item(cell, value);
		return true;
	}

	private float GetCellEnterTweenDuration(object cell)
	{
		if (cell is CellTipText)
		{
			return 0.3f;
		}
		if (cell is CellTipHeroBond)
		{
			return 0.4f;
		}
		if (cell is CellTipKiboUp)
		{
			return 0.45f;
		}
		return 0.4f;
	}

	private LayoutElement EnsureLayoutElement(GameObject go)
	{
		LayoutElement layoutElement = go.GetComponent<LayoutElement>();
		if (layoutElement == null)
		{
			layoutElement = go.AddComponent<LayoutElement>();
		}
		return layoutElement;
	}

	private float CalculatePreferredHeight(GameObject go)
	{
		if (go == null)
		{
			return 0f;
		}
		RectTransform rectTransform = go.transform as RectTransform;
		if (rectTransform == null)
		{
			return 0f;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		float preferredHeight = LayoutUtility.GetPreferredHeight(rectTransform);
		if (preferredHeight > 0f)
		{
			return preferredHeight;
		}
		LayoutElement component = go.GetComponent<LayoutElement>();
		if (component != null && component.preferredHeight > 0f)
		{
			return component.preferredHeight;
		}
		if (rectTransform.rect.height > 0f)
		{
			return rectTransform.rect.height;
		}
		return 0f;
	}

	private bool IsContentOverflow()
	{
		RectTransform panelContent = GetPanelContent();
		if (panelContent == null)
		{
			return false;
		}
		float viewportHeight = GetViewportHeight();
		if (viewportHeight <= 0f)
		{
			return false;
		}
		return LayoutUtility.GetPreferredHeight(panelContent) > viewportHeight + 0.01f;
	}

	private float GetViewportHeight()
	{
		if (scrollRect != null && scrollRect.viewport != null)
		{
			return scrollRect.viewport.rect.height;
		}
		if (rectScrollView != null)
		{
			return rectScrollView.rect.height;
		}
		RectTransform panelContent = GetPanelContent();
		if (panelContent != null && panelContent.parent is RectTransform { rect: var rect })
		{
			return rect.height;
		}
		return 0f;
	}

	private void ResetContentPosition()
	{
	}

	protected virtual void ClearShownTips()
	{
		KillAllHeightTweens();
		if (childrenTipText != null)
		{
			for (int num = childrenTipText.Count - 1; num >= 0; num--)
			{
				CellTipText cellAt = childrenTipText.GetCellAt(num);
				if (cellAt != null)
				{
					cellAt.onCloseCallback = null;
				}
				childrenTipText.Despawn(num);
			}
		}
		if (childrenTipHeroBond != null)
		{
			for (int num2 = childrenTipHeroBond.Count - 1; num2 >= 0; num2--)
			{
				CellTipHeroBond cellAt2 = childrenTipHeroBond.GetCellAt(num2);
				if (cellAt2 != null)
				{
					cellAt2.onCloseCallback = null;
				}
				childrenTipHeroBond.Despawn(num2);
			}
		}
		if (childrenTipKiboUp != null)
		{
			for (int num3 = childrenTipKiboUp.Count - 1; num3 >= 0; num3--)
			{
				CellTipKiboUp cellAt3 = childrenTipKiboUp.GetCellAt(num3);
				if (cellAt3 != null)
				{
					cellAt3.onCloseCallback = null;
				}
				childrenTipKiboUp.Despawn(num3);
			}
		}
		ResetContentPosition();
	}

	private void RemoveChildTipText(CellTipText cell)
	{
		for (int i = 0; i < childrenTipText.Count; i++)
		{
			if (childrenTipText.GetCellAt(i) == cell)
			{
				CancelEnteringIfCell(cell);
				KillCellHeightTween(cell);
				childrenTipText.Despawn(i);
				OnChildRemoved();
				break;
			}
		}
	}

	private void RemoveChildTipText(CellTipHeroBond cell)
	{
		for (int i = 0; i < childrenTipHeroBond.Count; i++)
		{
			if (childrenTipHeroBond.GetCellAt(i) == cell)
			{
				CancelEnteringIfCell(cell);
				KillCellHeightTween(cell);
				childrenTipHeroBond.Despawn(i);
				OnChildRemoved();
				break;
			}
		}
	}

	private void RemoveChildTipText(CellTipKiboUp cell)
	{
		for (int i = 0; i < childrenTipKiboUp.Count; i++)
		{
			if (childrenTipKiboUp.GetCellAt(i) == cell)
			{
				CancelEnteringIfCell(cell);
				KillCellHeightTween(cell);
				childrenTipKiboUp.Despawn(i);
				OnChildRemoved();
				break;
			}
		}
	}

	protected void OnChildRemoved()
	{
		if (GetShownTipCellCount() == 0)
		{
			KillAllHeightTweens();
			ResetContentPosition();
		}
		RefreshWaitingTipState();
		TryReleaseMainPanelChoiceLockIfIdle();
	}

	protected void KillCellHeightTween(object cell)
	{
		if (cell != null && cellHeightTweens.TryGetValue(cell, out var value))
		{
			if (value != null && value.IsActive())
			{
				value.Kill();
			}
			cellHeightTweens.Remove(cell);
		}
	}

	private void KillAllHeightTweens()
	{
		if (cellHeightTweens.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<object, Tweener> cellHeightTween in cellHeightTweens)
		{
			Tweener value = cellHeightTween.Value;
			if (value != null && value.IsActive())
			{
				value.Kill();
			}
		}
		cellHeightTweens.Clear();
	}

	public void TestEnqueueRandomTips()
	{
		int num = Random.Range(3, 6);
		EScenarioEvent[] array = new EScenarioEvent[4]
		{
			EScenarioEvent.CVDataTrainLvUp,
			EScenarioEvent.CVDataNewStatus,
			EScenarioEvent.CVDataNewSkill,
			EScenarioEvent.CVDataHeroBondTrain
		};
		for (int i = 0; i < num; i++)
		{
			EScenarioEvent type = array[Random.Range(0, array.Length)];
			int randomTestID = GetRandomTestID(type);
			EnqueueTip(type, randomTestID);
		}
	}

	public void TestEnqueueRandomTipsByType(EScenarioEvent type, int count = 5)
	{
		count = Mathf.Clamp(count, 1, 20);
		for (int i = 0; i < count; i++)
		{
			int randomTestID = GetRandomTestID(type);
			EnqueueTip(type, randomTestID);
		}
	}

	public void TestPauseTipQueue()
	{
		PauseTipQueue();
	}

	public void TestResumeTipQueue()
	{
		ResumeTipQueue();
	}

	private int GetRandomTestID(EScenarioEvent type)
	{
		switch (type)
		{
		case EScenarioEvent.CVDataNewSkill:
			return Random.Range(101, 107);
		case EScenarioEvent.CVDataNewAssist:
			return Random.Range(100, 119);
		case EScenarioEvent.CVDataHeroBondUp:
		case EScenarioEvent.CVDataHeroBondTrain:
			return Random.Range(136, 138);
		case EScenarioEvent.CVDataPetUpgrade:
			return Random.Range(65, 136);
		case EScenarioEvent.CVDataNewStatus:
			return Random.Range(10001, 10061);
		case EScenarioEvent.CVDataTrainLvUp:
			return Random.Range(1, 21);
		default:
			return 0;
		}
	}
}
