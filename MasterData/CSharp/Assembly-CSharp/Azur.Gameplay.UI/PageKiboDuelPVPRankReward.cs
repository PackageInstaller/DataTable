using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

[CSPage("pageKiboDuelPVPRankReward")]
public class PageKiboDuelPVPRankReward : Page
{
	protected const string LIST_RANK_REWARD = "list_rankReward";

	protected const string POS_CONTENT = "pos_Content";

	protected LListBinderModuleWrap<CellRankReward> m_listRankReward;

	protected RectTransformBinderWrapVector3 m_posContent;

	private int m_curRank;

	private Dictionary<int, bool> m_rewardGet;

	private bool[] m_rewardGetList;

	private KiboArenaRankInfo m_rankInfo;

	private TimerComponent m_TimerComponent;

	private const string DEFAULT_AREA = "defaultArea";

	private const string REWARD_AREA = "rewardArea";

	private const string DEFAULT_GROUP = "defaultGroup";

	private const string REWARD_GROUP = "rewardGroup";

	private const string REWARDSCROLL_GROUP = "rewardScrollGroup";

	private const string VIEWSCROLL_GROUP = "viewScrollGroup";

	private const string CURRENT_RANK_FOCUS_TIMER = "FocusCurrentRankReward";

	private readonly Dictionary<Transform, CellRankReward> m_cellByTransform = new Dictionary<Transform, CellRankReward>();

	private readonly List<LSelectable> m_rewardSelectables = new List<LSelectable>();

	private UnityAction m_onRewardFocused;

	private bool m_gamepadRegistered;

	private CellRankReward m_curRankRewardCell;

	private bool m_pendingCurrentRankFocus;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listRankReward = new LListBinderModuleWrap<CellRankReward>("list_rankReward", bind, this);
		m_posContent = new RectTransformBinderWrapVector3("pos_Content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRankReward.Dispose();
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_rankInfo = StoreManager.GetStore<KiboArenaStore>().GetRankInfo();
		if (m_rankInfo == null)
		{
			MJLog.LogError("奇波擂台排位赛 11862信息未同步", ELogModule.KiboArena);
		}
		m_rewardGet = new Dictionary<int, bool>();
		for (int i = 0; i < TDKiboDuelCompetitionRewardTable.GetCount(); i++)
		{
			int id = TDKiboDuelCompetitionRewardTable.GetId(i);
			m_rewardGet.TryAdd(id, m_rankInfo.rewarded_rank.Contains((uint)id));
		}
		m_cellByTransform.Clear();
		m_curRankRewardCell = null;
		StopCurrentRankFocus();
		m_listRankReward.SetOnAddAction(OnRefreshRankShowList);
		m_listRankReward.Count = TDKiboDuelCompetitionRewardTable.GetCount();
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= OnInputBindingInited;
			inputActionBinding.OnInitFinished += OnInputBindingInited;
		}
		RefreshEnterBottomCuts();
		RegisterGamepad();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			int rewardRank = TDKiboDuelCompetitionRankTable.GetRewardRank(m_rankInfo.rank);
			m_posContent.Value = ((rewardRank == 6) ? new Vector3(-220f, 654.5054f, 0f) : new Vector3(170f, 654.5054f, 0f));
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshEnterBottomCuts();
	}

	public override void OnClose()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= OnInputBindingInited;
		}
		UnregisterGamepad();
		m_TimerComponent.ClearTimer();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnRankActivityEnd);
		base.OnClose();
	}

	private void OnRefreshRankShowList(GameObject go, int index, bool isAnim, CellRankReward cell)
	{
		m_cellByTransform.set_Item(go.transform, cell);
		int id = TDKiboDuelCompetitionRewardTable.GetId(index);
		m_TimerComponent.AddTimerOnce($"CellRankReward{id}", (float t) =>
		{
			cell.Refresh(id, m_rankInfo.rank, m_rankInfo.history_max_rank, m_rewardGet.get_Item(id), OnGetAllRewards);
			int rewardRank = TDKiboDuelCompetitionRankTable.GetRewardRank(m_rankInfo.rank);
			if (id == rewardRank)
			{
				AddR3InputIcon(cell);
			}
			if (IsInRewardArea())
			{
				RefreshRewardAreaBottomCuts();
			}
		}, 0.033f * (float)id);
	}

	private void OnGetAllRewards()
	{
		List<RewardData> list = new List<RewardData>();
		for (int i = 0; i < TDKiboDuelCompetitionRewardTable.GetCount(); i++)
		{
			int id = TDKiboDuelCompetitionRewardTable.GetId(i);
			string[] array = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(id).condition.Split("|");
			List<int> list2 = new List<int>(array.Length);
			string[] array2 = array;
			foreach (string s in array2)
			{
				list2.Add(int.Parse(s));
			}
			if (m_rankInfo.history_max_rank >= list2.get_Item(1) && !m_rewardGet.get_Item(id))
			{
				List<RewardData> l = DataUtil.ParseRewardConfig(TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(id).reward);
				list = DataUtil.MergeRewardData(list, l);
				StoreManager.GetStore<KiboArenaStore>().ReqMatchRankGetReward(id);
				m_rewardGet.set_Item(id, true);
			}
		}
		m_cellByTransform.Clear();
		m_listRankReward.Count = TDKiboDuelCompetitionRewardTable.GetCount();
		RefreshEnterBottomCuts();
		if (list.Count > 0)
		{
			List<Protocal.Cs.CommonItem> list3 = new List<Protocal.Cs.CommonItem>(list.Count);
			for (int k = 0; k < list.Count; k++)
			{
				RewardData rewardData = list.get_Item(k);
				list3.Add(new Protocal.Cs.CommonItem
				{
					itemtype = (uint)rewardData.itemType,
					itemid = (uint)rewardData.itemId,
					itemnum = (uint)rewardData.itemNum
				});
			}
			RewardShowBundle bundle = RewardShowBundle.Create(list3, 0, forceShow: true, string.Empty, ignoreQueueCheck: true, DataConst.rewardShowType.full);
			AzurWorld.RewardManager.ShowReward(bundle, isOne: false, null);
		}
	}

	private void OnRankActivityEnd(EKiboArenaSystemEvent e, VarList v)
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_kiboDuel_74"));
		UIManager.BackToRoot();
	}

	private void OnInputBindingInited()
	{
		RefreshEnterBottomCuts();
	}

	private void RefreshEnterBottomCuts()
	{
		if (!(inputActionBinding == null))
		{
			string text = (HasClaimableReward() ? "rewardGroup" : "defaultGroup");
			inputActionBinding.m_BottomCutsGroupInitName = text;
			inputActionBinding.SetBottomCutsGroupInitName(text, "defaultArea", !IsInRewardArea());
		}
	}

	private bool HasClaimableReward()
	{
		if (m_rankInfo == null || m_rewardGet == null)
		{
			return false;
		}
		int count = TDKiboDuelCompetitionRewardTable.GetCount();
		for (int i = 0; i < count; i++)
		{
			int id = TDKiboDuelCompetitionRewardTable.GetId(i);
			if (m_rewardGet.TryGetValue(id, out var value) & value)
			{
				continue;
			}
			string condition = TDBaseTable<TDKiboDuelCompetitionRewardTable, TDKiboDuelCompetitionReward, int>.GetData(id).condition;
			if (!string.IsNullOrEmpty(condition))
			{
				string[] array = condition.Split('|');
				if (array.Length >= 2 && int.TryParse(array[1], out var result) && m_rankInfo.history_max_rank >= result)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RegisterGamepad()
	{
		if (m_gamepadRegistered)
		{
			return;
		}
		m_gamepadRegistered = true;
		m_onRewardFocused = OnRewardFocused;
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadR3);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "defaultArea", EInputKeyType.ESubmit, OnDefaultAreaSubmit);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "rewardArea", EInputKeyType.EBack, OnRewardAreaEsc);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "rewardArea", EInputKeyType.ECancel, OnRewardAreaEsc);
		if (navigationBinding == null)
		{
			return;
		}
		navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChanged;
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("rewardArea");
		if (navigationArea?.bindingConfigs == null)
		{
			return;
		}
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			navigationBindingConfig.OnSelectableInited += OnRewardSelectableInited;
			if (navigationBindingConfig.cachedSelectables != null)
			{
				for (int j = 0; j < navigationBindingConfig.cachedSelectables.Count; j++)
				{
					OnRewardSelectableInited(navigationBindingConfig.cachedSelectables.get_Item(j));
				}
			}
		}
	}

	private void UnregisterGamepad()
	{
		if (!m_gamepadRegistered)
		{
			return;
		}
		m_gamepadRegistered = false;
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadR3);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "defaultArea", EInputKeyType.ESubmit, OnDefaultAreaSubmit);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "rewardArea", EInputKeyType.EBack, OnRewardAreaEsc);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "rewardArea", EInputKeyType.ECancel, OnRewardAreaEsc);
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChanged;
			UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("rewardArea");
			if (navigationArea?.bindingConfigs != null)
			{
				UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
				for (int i = 0; i < bindingConfigs.Length; i++)
				{
					bindingConfigs[i].OnSelectableInited -= OnRewardSelectableInited;
				}
			}
		}
		for (int j = 0; j < m_rewardSelectables.Count; j++)
		{
			if (m_rewardSelectables.get_Item(j) != null)
			{
				m_rewardSelectables.get_Item(j).onSelected.RemoveListener(m_onRewardFocused);
			}
		}
		m_rewardSelectables.Clear();
		m_cellByTransform.Clear();
		m_curRankRewardCell = null;
		StopCurrentRankFocus();
		m_onRewardFocused = null;
	}

	private void OnGamepadR3(bool isPress)
	{
		if (!(inputActionBinding == null) && (isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.EGamepadUI_R3)) && UIManager.GetTopPage(EUIGroup.Stack) == this && !IsInRewardArea())
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "rewardArea");
			if (IsInRewardArea())
			{
				m_pendingCurrentRankFocus = true;
				m_TimerComponent.AddTimer("FocusCurrentRankReward", OnCurrentRankFocusTimer);
				OnCurrentRankFocusTimer(0f);
				RefreshRewardAreaBottomCuts();
				RefreshR3InputIconVisible();
			}
		}
	}

	private void OnCurrentRankFocusTimer(float deltaTime)
	{
		if (!m_pendingCurrentRankFocus || !InputManager.IsEnableGamePad || UIManager.GetTopPage(EUIGroup.Stack) != this || !IsInRewardArea())
		{
			StopCurrentRankFocus();
			return;
		}
		LList lList = m_listRankReward.bindData.obj as LList;
		if (lList == null || !lList.isLoaded || lList.IsFrameLoading() || m_curRankRewardCell == null)
		{
			return;
		}
		LButton firstRewardSelectable = m_curRankRewardCell.GetFirstRewardSelectable();
		if (firstRewardSelectable == null || !firstRewardSelectable.isActiveAndEnabled || !firstRewardSelectable.IsInteractable() || EventSystem.current == null || UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(firstRewardSelectable.transform))
		{
			return;
		}
		if (!navigationBinding.CheckSelectableIsManaged(firstRewardSelectable) || firstRewardSelectable.navigation.mode == Navigation.Mode.None)
		{
			navigationBinding.ResetCurrentArea(0, -1, ignoreRestore: true);
		}
		if (navigationBinding.CheckSelectableIsManaged(firstRewardSelectable) && firstRewardSelectable.navigation.mode != Navigation.Mode.None)
		{
			bool autoSubmitAfterNavigate = firstRewardSelectable.AutoSubmitAfterNavigate;
			firstRewardSelectable.SetAutoSubmitAfterNavigate(isEnabled: false);
			try
			{
				navigationBinding.TrySetCurrentSelectableObj(firstRewardSelectable.gameObject);
			}
			finally
			{
				firstRewardSelectable.SetAutoSubmitAfterNavigate(autoSubmitAfterNavigate);
			}
			if (EventSystem.current.currentSelectedGameObject == firstRewardSelectable.gameObject)
			{
				StopCurrentRankFocus();
			}
		}
	}

	private void StopCurrentRankFocus()
	{
		if (m_pendingCurrentRankFocus)
		{
			m_pendingCurrentRankFocus = false;
			m_TimerComponent.RemoveTimer("FocusCurrentRankReward");
		}
	}

	private void OnDefaultAreaSubmit(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == this && HasClaimableReward())
		{
			OnGetAllRewards();
		}
	}

	private void OnRewardAreaEsc(bool isPress)
	{
		if (isPress && IsInRewardArea())
		{
			StopCurrentRankFocus();
			UIPageAreaStateMachine.instance.PopArea(name, "rewardArea");
			RefreshLeaveRewardAreaBottomCuts();
			RefreshR3InputIconVisible();
		}
	}

	private void OnNavAreaChanged(string areaName)
	{
		if (string.Equals(areaName, "rewardArea", StringComparison.OrdinalIgnoreCase))
		{
			RefreshRewardAreaBottomCuts();
			RefreshR3InputIconVisible();
		}
		else
		{
			StopCurrentRankFocus();
			RefreshLeaveRewardAreaBottomCuts();
			RefreshR3InputIconVisible();
		}
	}

	private void AddR3InputIcon(CellRankReward cell)
	{
		m_curRankRewardCell = cell;
		RefreshR3InputIconVisible();
	}

	private void RefreshR3InputIconVisible()
	{
		if (IsInRewardArea())
		{
			ClearR3InputIcon();
		}
		else if (m_curRankRewardCell != null)
		{
			BindR3InputIcon(m_curRankRewardCell);
		}
	}

	private void BindR3InputIcon(CellRankReward cell)
	{
		GameObject rewardListObject = cell.GetRewardListObject();
		if (rewardListObject == null || inputActionBinding == null)
		{
			return;
		}
		UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionBinding.FindAreaByName("defaultArea");
		if (bindAreaConfig == null)
		{
			return;
		}
		ClearR3InputIcon();
		List<UIInputActionBinding.InputIconBindConfig> list = new List<UIInputActionBinding.InputIconBindConfig>();
		if (bindAreaConfig.inputIconBindConfigs != null)
		{
			for (int i = 0; i < bindAreaConfig.inputIconBindConfigs.Length; i++)
			{
				UIInputActionBinding.InputIconBindConfig inputIconBindConfig = bindAreaConfig.inputIconBindConfigs[i];
				if (inputIconBindConfig == null || !(inputIconBindConfig.inputKeyTypeName == "EGamepadUI_R3"))
				{
					list.Add(inputIconBindConfig);
				}
			}
		}
		list.Add(new UIInputActionBinding.InputIconBindConfig
		{
			iconInputType = EIconInputType.Key,
			inputKeyTypeName = "EGamepadUI_R3",
			anchorType = EAnchorType.Left,
			bindObject = rewardListObject,
			scale = 1f,
			offset = Vector3.zero
		});
		bindAreaConfig.inputIconBindConfigs = list.ToArray();
		bindAreaConfig.InitIconBindConfigs();
	}

	private void ClearR3InputIcon()
	{
		if (inputActionBinding == null)
		{
			return;
		}
		UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionBinding.FindAreaByName("defaultArea");
		if (bindAreaConfig?.inputIconBindConfigs == null)
		{
			return;
		}
		for (int i = 0; i < bindAreaConfig.inputIconBindConfigs.Length; i++)
		{
			UIInputActionBinding.InputIconBindConfig inputIconBindConfig = bindAreaConfig.inputIconBindConfigs[i];
			if (inputIconBindConfig != null && inputIconBindConfig.inputKeyTypeName == "EGamepadUI_R3")
			{
				LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)inputIconBindConfig, LuaCallMode.Self);
			}
		}
	}

	private void RefreshLeaveRewardAreaBottomCuts()
	{
		if (!(inputActionBinding == null) && !IsInRewardArea() && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && string.Equals(pageAreaState.pageName, name, StringComparison.OrdinalIgnoreCase))
		{
			string groupName = (HasClaimableReward() ? "rewardGroup" : "defaultGroup");
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "defaultArea", bDispatchEvent: true);
			if (!string.Equals(pageAreaState.areaName, "defaultArea", StringComparison.OrdinalIgnoreCase))
			{
				inputActionBinding.SetBottomCutsGroupInitName(groupName, pageAreaState.areaName, bDispatchEvent: true);
			}
		}
	}

	private void OnRewardSelectableInited(Selectable selectable)
	{
		if (selectable is LSelectable lSelectable && !m_rewardSelectables.Contains(lSelectable))
		{
			lSelectable.onSelected.AddListener(m_onRewardFocused);
			m_rewardSelectables.Add(lSelectable);
		}
	}

	private void OnRewardFocused()
	{
		if (IsInRewardArea())
		{
			RefreshRewardAreaBottomCuts();
		}
	}

	private void RefreshRewardAreaBottomCuts()
	{
		if (!(inputActionBinding == null) && IsInRewardArea())
		{
			CellRankReward cellRankReward = FindSelectedRankReward();
			string groupName = ((cellRankReward != null && cellRankReward.canClaim) ? "rewardScrollGroup" : "viewScrollGroup");
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "rewardArea", bDispatchEvent: true);
		}
	}

	private CellRankReward FindSelectedRankReward()
	{
		GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
		if (gameObject == null)
		{
			return null;
		}
		Transform transform = gameObject.transform;
		while (transform != null)
		{
			if (m_cellByTransform.TryGetValue(transform, out var value))
			{
				return value;
			}
			transform = transform.parent;
		}
		return null;
	}

	private bool IsInRewardArea()
	{
		return UIPageAreaStateMachine.instance.IsCurrentArea(name, "rewardArea");
	}
}
