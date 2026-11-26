using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Scenario;

[CSPage("pageScenarioTravel")]
public class PageScenarioTravel : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleScenarioEvent, int>, IModuleEventSystem<EModuleScenarioEvent>
{
	protected const string ON_CLICK_COMPLETE = "onClickComplete";

	protected const string VERTICAL_POSITION = "verticalPosition";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string MODULE_RAISING_ACTOR_INFO = "moduleRaisingActorInfo";

	protected const string IMG_RESULT = "img_result";

	protected const string TXT_RESULT = "txt_result";

	protected const string MODULE_PANEL = "module_panel";

	protected const string MODULE_TOPINFO = "module_topinfo";

	protected const string ON_CLICK_SKILLTREE = "onClick_skilltree";

	protected const string GO_SKILL_TREE = "go_skillTree";

	protected const string GO_COMPLETE = "go_complete";

	protected const string GO_TOP_INFO = "go_topInfo";

	protected const string TOGGLE_ATTRIBUTE_PANEL = "toggle_attribute_panel";

	protected const string ON_ATTRIBUTE_PANEL_CHANGED = "on_attribute_panel_changed";

	protected LButtonBinderWrap<UnityAction> m_onClickComplete;

	protected LScrollViewBinderWrapFloat m_verticalPosition;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LImageBinderWrap<string> m_imgResult;

	protected LTextMeshProUGUIBinderWrap<string> m_txtResult;

	protected UIBindingBinderWrap<ModuleTravelPanel> m_modulePanel;

	protected UIBindingBinderWrap<CellTravelTopinfo> m_moduleTopinfo;

	protected LButtonBinderWrap<UnityAction> m_onClickSkilltree;

	protected GameObjectBinderWrapBool m_goSkillTree;

	protected GameObjectBinderWrapBool m_goComplete;

	protected GameObjectBinderWrapBool m_goTopInfo;

	protected LToggleBinderWrapBool m_toggleAttributePanel;

	protected LToggleBinderWrap<UnityAction<bool>> m_onAttributePanelChanged;

	protected const string ANCHORS = "anchors";

	protected const string CELL_EVENT = "cell_event";

	protected const string PARENT_EVENT = "parent_event";

	protected const string RECT_ATTRIBUTE = "rect_moduleActorAttributes";

	protected RectTransform m_anchors;

	protected RectTransform m_cellEvent;

	protected RectTransform m_parentEvent;

	protected RectTransform m_rectAttributes;

	private const float FIRST_EVENT_REFRESH_DELAY = 0.5f;

	private const float EVENT_SHOW_INTERVAL = 0.033f;

	private RectTransform rectAnchors;

	private bool isFirstEventRefreshPending;

	private readonly Dictionary<int, int> eventShowTimerIDs = new Dictionary<int, int>();

	private readonly Dictionary<int, int> eventRemoveTimerIDs = new Dictionary<int, int>();

	private TimerComponent timer;

	private TableComponent<CellTravelEvent> eventChildren;

	protected ModuleTravelAttribute m_attributes;

	private const string PAGE_SCENARIOTRAVEL = "pageScenarioTravel";

	private const string NAV_AREA_ROLL = "roll";

	private const string NAV_AREA_PANEL = "panel";

	public override void BindComponent()
	{
		base.BindComponent();
		m_anchors = bind.GetComponent<RectTransform>("anchors");
		m_cellEvent = bind.GetComponent<RectTransform>("cell_event");
		m_parentEvent = bind.GetComponent<RectTransform>("parent_event");
		m_rectAttributes = bind.GetComponent<RectTransform>("rect_moduleActorAttributes");
		m_onClickComplete = new LButtonBinderWrap<UnityAction>("onClickComplete", bind);
		m_verticalPosition = new LScrollViewBinderWrapFloat("verticalPosition", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_imgResult = new LImageBinderWrap<string>("img_result", bind);
		m_txtResult = new LTextMeshProUGUIBinderWrap<string>("txt_result", bind);
		m_modulePanel = new UIBindingBinderWrap<ModuleTravelPanel>("module_panel", bind, this);
		m_moduleTopinfo = new UIBindingBinderWrap<CellTravelTopinfo>("module_topinfo", bind, this);
		m_onClickSkilltree = new LButtonBinderWrap<UnityAction>("onClick_skilltree", bind);
		m_goSkillTree = new GameObjectBinderWrapBool("go_skillTree", bind);
		m_goComplete = new GameObjectBinderWrapBool("go_complete", bind);
		m_goTopInfo = new GameObjectBinderWrapBool("go_topInfo", bind);
		m_toggleAttributePanel = new LToggleBinderWrapBool("toggle_attribute_panel", bind);
		m_onAttributePanelChanged = new LToggleBinderWrap<UnityAction<bool>>("on_attribute_panel_changed", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePanel.Dispose();
		m_moduleTopinfo.Dispose();
	}

	protected virtual void AddAttributesModule()
	{
		m_attributes = AddModule<ModuleTravelAttribute, GameObject>(this, m_rectAttributes.gameObject);
	}

	protected virtual void RemoveAttributesModule()
	{
		RemoveModule<ModuleTravelAttribute>();
	}

	public override void Created()
	{
		timer = AddComponent<TimerComponent>();
		eventChildren = AddComponent<TableComponent<CellTravelEvent>>();
		AddAttributesModule();
	}

	public override void Destroy()
	{
		RemoveAttributesModule();
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.OnTravelEventOverClick, OnTravelEventOverClick);
		AzurWorld.scenarioManager.RegisterEvent(EScenarioEvent.CVTravelResumeRefresh, OnTravelEventResumeRefresh);
		rectAnchors = bind.GetComponent<RectTransform>("anchors");
		m_onClickSkilltree.Add = OnClickSkillTree;
		m_onClickComplete.Add = OnEsc;
		m_onClickBg.Add = OnClickBg;
		m_onAttributePanelChanged.Add = OnAttributePanelChanged;
		m_cellEvent.gameObject.SetActive(value: false);
		isFirstEventRefreshPending = true;
		timer.AddTimerOnce((float _) =>
		{
			isFirstEventRefreshPending = false;
			OnDataChange(EScenarioEvent.VCTrainReadyPreChoose, null);
			ShowEventPanel(visible: false);
		}, 0.5f);
		m_moduleTopinfo.Value.Refresh();
		ShowEventPanel(visible: false);
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Open");
		if (name == "pageScenarioTravel")
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "roll", isReplace: true);
		}
	}

	public override void OnClose()
	{
		eventShowTimerIDs.Clear();
		eventRemoveTimerIDs.Clear();
		List<GameObject> list = AzurCollectionPool<List<GameObject>, GameObject>.Get();
		try
		{
			list.AddRange(eventChildren.GetCells().Keys);
			eventChildren.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).SetActive(value: false);
				Object.Destroy(list.get_Item(i));
			}
		}
		finally
		{
			AzurCollectionPool<List<GameObject>, GameObject>.Release(list);
		}
		base.OnClose();
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVDataChange, OnDataChange);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.OnTravelEventOverClick, OnTravelEventOverClick);
		AzurWorld.scenarioManager.UnregisterEvent(EScenarioEvent.CVTravelResumeRefresh, OnTravelEventResumeRefresh);
		AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateRaisingMainTrain);
	}

	private void OnClickBg()
	{
		if (m_modulePanel.Value.IsEntrance)
		{
			ShowEventPanel(visible: false);
			m_modulePanel.Value.OnBackClick();
		}
	}

	protected virtual void OnClickSkillTree()
	{
		UIManager.Open<PageScenarioSkillTree>();
	}

	protected virtual void OnShowEvent(int id)
	{
	}

	private void OnDataChange(EScenarioEvent id, VarList args)
	{
		m_moduleTopinfo.Value.Refresh();
		if (isFirstEventRefreshPending)
		{
			return;
		}
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		List<int> list2 = AzurCollectionPool<List<int>, int>.Get();
		try
		{
			int num = ((runtimeData.LastEventID != 0) ? 1 : runtimeData.eventList.Count);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				int eventID = (int)((runtimeData.LastEventID != 0) ? runtimeData.LastEventID : runtimeData.eventList.get_Item(i).eventId);
				int duration = (int)((runtimeData.LastEventID != 0) ? 100 : runtimeData.eventList.get_Item(i).duration);
				list.Add(eventID);
				bool flag = false;
				if (eventRemoveTimerIDs.TryGetValue(eventID, out var value))
				{
					timer.RemoveTimer(value);
					eventRemoveTimerIDs.Remove(eventID);
					flag = true;
				}
				if (!eventChildren.TryGetCell(eventID, out var cell))
				{
					GameObject gameObject = Object.Instantiate(m_cellEvent.gameObject, m_parentEvent, worldPositionStays: false);
					gameObject.name = $"{m_cellEvent.gameObject.name}_{eventID}";
					gameObject.SetActive(value: true);
					cell = eventChildren.Spawn(gameObject, eventID);
					flag = true;
				}
				cell.SetEvent(eventID, duration);
				cell.SetSelection(eventID == m_modulePanel.Value.CurEventID);
				TDGameEventsCulEvent data = TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetData(eventID);
				if (data != null && rectAnchors.childCount > 0)
				{
					int index = data.postype % rectAnchors.childCount;
					(cell.gameObject.transform as RectTransform).anchoredPosition = (rectAnchors.GetChild(index).transform as RectTransform).anchoredPosition;
				}
				if (!flag)
				{
					continue;
				}
				if (eventShowTimerIDs.TryGetValue(eventID, out var value2))
				{
					timer.RemoveTimer(value2);
					eventShowTimerIDs.Remove(eventID);
				}
				float num3 = (float)num2++ * 0.033f;
				if (num3 <= 0f)
				{
					cell.gameObject.SetActive(value: true);
					cell.PlayShowAnim();
					continue;
				}
				cell.gameObject.SetActive(value: false);
				int showTimerID = 0;
				showTimerID = timer.AddTimerOnce((float _) =>
				{
					if (eventShowTimerIDs.TryGetValue(eventID, out var value4) && value4 == showTimerID)
					{
						eventShowTimerIDs.Remove(eventID);
						if (eventChildren.TryGetCell(eventID, out var cell3))
						{
							cell3.gameObject.SetActive(value: true);
							cell3.PlayShowAnim();
						}
					}
				}, num3);
				eventShowTimerIDs.set_Item(eventID, showTimerID);
			}
			foreach (CellTravelEvent value5 in eventChildren.GetCells().Values)
			{
				if (!list.Contains(value5.CurEventID) && !eventRemoveTimerIDs.ContainsKey(value5.CurEventID))
				{
					list2.Add(value5.CurEventID);
				}
			}
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				int eventID2 = list2.get_Item(num4);
				if (!eventChildren.TryGetCell(eventID2, out var cell2))
				{
					continue;
				}
				if (eventShowTimerIDs.TryGetValue(eventID2, out var value3))
				{
					timer.RemoveTimer(value3);
					eventShowTimerIDs.Remove(eventID2);
					RemoveEventCell(eventID2, cell2);
					continue;
				}
				bool wasSelected = IsEventCellSelected(cell2.gameObject);
				float num5 = cell2.PlayHideAnim();
				RestoreMapFocusAfterEventDisabled(wasSelected);
				if (num5 <= 0f)
				{
					RemoveEventCell(eventID2, cell2);
					continue;
				}
				int timerID = 0;
				timerID = timer.AddTimerOnce((float _) =>
				{
					if (eventRemoveTimerIDs.TryGetValue(eventID2, out var value4) && value4 == timerID)
					{
						eventRemoveTimerIDs.Remove(eventID2);
						if (eventChildren.TryGetCell(eventID2, out var cell3))
						{
							RemoveEventCell(eventID2, cell3);
						}
					}
				}, num5);
				eventRemoveTimerIDs.set_Item(eventID2, timerID);
			}
		}
		finally
		{
			AzurCollectionPool<List<int>, int>.Release(list);
			AzurCollectionPool<List<int>, int>.Release(list2);
		}
		if (navigationBinding != null)
		{
			if (name == "pageScenarioTravel" && m_modulePanel.Value.CurEventID == 0)
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "roll", isReplace: true);
			}
			navigationBinding.ResetCurrentArea();
		}
	}

	private void OnTravelEventOverClick(EScenarioEvent id, VarList args)
	{
		int num = args.GetInt(0);
		foreach (CellTravelEvent value in eventChildren.GetCells().Values)
		{
			if (value.CurEventID == num)
			{
				bool wasSelected = IsEventCellSelected(value.gameObject);
				value.ClearEvent();
				RestoreMapFocusAfterEventDisabled(wasSelected);
			}
		}
	}

	private bool IsEventCellSelected(GameObject cellObject)
	{
		GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
		if (gameObject != null)
		{
			return gameObject.transform.IsChildOf(cellObject.transform);
		}
		return false;
	}

	private void RemoveEventCell(int eventID, CellTravelEvent cell)
	{
		GameObject gameObject = cell.gameObject;
		bool wasSelected = IsEventCellSelected(gameObject);
		cell.ClearEvent();
		eventChildren.Despawn(eventID);
		gameObject.SetActive(value: false);
		Object.Destroy(gameObject);
		RestoreMapFocusAfterEventDisabled(wasSelected);
	}

	private void RestoreMapFocusAfterEventDisabled(bool wasSelected)
	{
		if (!wasSelected || !InputManager.IsEnableGamePad || EventSystem.current == null || navigationBinding == null || !navigationBinding.IsInitialized || !navigationBinding.navigationEnabled || m_modulePanel.Value.CurEventID != 0)
		{
			return;
		}
		string text = ((name == "pageScenarioTravel") ? "roll" : "Default");
		if (!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != text || navigationBinding.currentAreaName != text)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject != null && currentSelectedGameObject.activeInHierarchy && currentSelectedGameObject.TryGetComponent<Selectable>(out var component) && component.isActiveAndEnabled && component.IsInteractable() && component.navigation.mode != Navigation.Mode.None)
		{
			return;
		}
		if (EventSystem.current.alreadySelecting)
		{
			timer.AddTimerOnce((float _) =>
			{
				RestoreMapFocusAfterEventDisabled(wasSelected: true);
			}, 0f);
		}
		else
		{
			navigationBinding.ResetCurrentArea(-1);
		}
	}

	private void OnTravelEventResumeRefresh(EScenarioEvent id, VarList args)
	{
		m_modulePanel.Value?.ResetPanel();
		ShowEventPanel(visible: false);
		OnDataChange(EScenarioEvent.VCTrainReadyPreChoose, null);
		m_moduleTopinfo.Value.Refresh();
	}

	private void OnAttributePanelChanged(bool isOn)
	{
		if (isOn)
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Adventure_Open");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_Cul_101010_Journey_Adventure_Close");
		}
	}

	private void ShowEventPanel(bool visible)
	{
		m_goComplete.Value = !visible;
		m_goTopInfo.Value = !visible;
		foreach (CellTravelEvent value in eventChildren.GetCells().Values)
		{
			value.SetSelection(visible && value.CurEventID == m_modulePanel.Value.CurEventID);
		}
	}

	public void OnEsc()
	{
		if (m_modulePanel.Value.CurEventID > 0)
		{
			return;
		}
		if (AzurWorld.scenarioManager.RuntimeData.TravalCount > 0)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_cul_events_tips");
			pageCommonTipParams.confirmCallback = () =>
			{
				if (name == "PageScenarioTravel_Qiandai")
				{
					UIPageAreaStateMachine.instance.PopAllPageAreas("PageScenarioTravel_Qiandai");
				}
				AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEnd);
				AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateRaisingMainTrain);
			};
			pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
			pageCommonTipParams.showNoMoreKey = "Scenario.TravelExit";
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			AzurWorld.scenarioManager.DispatchEvent(EScenarioEvent.VCTravelEnd);
			AzurWorld.scenarioManager.StateMachine.ChangeState(EStateType.StateRaisingMainTrain);
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleScenarioEvent eve, int args)
	{
		if (eve == EModuleScenarioEvent.OnTravelEventSelectClick)
		{
			m_modulePanel.Value.SetEvent(args);
			ShowEventPanel(visible: true);
			OnShowEvent(m_modulePanel.Value.CurEventID);
			if (name == "pageScenarioTravel" && !InputManager.IsEnableGamePad)
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "panel", isReplace: true);
			}
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleScenarioEvent eve, BaseModuleEventArgs args = null)
	{
		switch (eve)
		{
		case EModuleScenarioEvent.OnTravelEventEnterClick:
			m_toggleAttributePanel.Value = true;
			break;
		case EModuleScenarioEvent.OnTravelEventLeavelClick:
			ShowEventPanel(visible: false);
			m_toggleAttributePanel.Value = false;
			if (name == "pageScenarioTravel")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "roll", isReplace: true);
			}
			break;
		case EModuleScenarioEvent.OnTravelEventOptionsListRefreshed:
			OnTravelEventOptionsListRefreshed();
			break;
		case EModuleScenarioEvent.OnTravelEventSelectClick:
		case EModuleScenarioEvent.OnTravelEventOptionSelection:
			break;
		}
	}

	protected virtual void OnTravelEventOptionsListRefreshed()
	{
	}
}
