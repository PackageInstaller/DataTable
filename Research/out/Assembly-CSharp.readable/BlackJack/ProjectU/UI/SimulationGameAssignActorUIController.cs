using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameAssignActorUIController : UIControllerBase
{
	public Action<SimulationGameTuneTitleInfo> EventOnTuneChanged;

	public Action<SimulationGameTuneTitleInfo, int> EventOnActorSlotClick;

	public Action<SimulationGameTuneTitleInfo> EventOnTuneClick;

	public Action<int> EventOnActorClickFromList;

	private List<SimulationGameTuneTitleInfo> m_tuneList = new List<SimulationGameTuneTitleInfo>();

	private List<int> m_recuritActors = new List<int>();

	private SimulationGamePerformanceTuneItemUIController m_tuneItemCtrl;

	private int m_currentTuneIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/Detail/Root/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_prevTuneButton;

	[AutoBind("./Root/Detail/Root/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextTuneButton;

	[AutoBind("./Root/Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_slotDescTxt;

	[AutoBind("./Root/Detail/Root/DescGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_introduceTxt;

	[AutoBind("./Root/Detail/Root/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_currentTuneItemRoot;

	[AutoBind("./Root/Detail/Root/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/Root/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/Detail/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_actorItemPrefab;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
	}

	public void UpdateTuneList(List<SimulationGameTuneTitleInfo> p1, SimulationGameTuneTitleInfo p2, List<int> p3, bool p4)
	{
		m_tuneList = p1;
		m_currentTuneIndex = FindTuneIndex(p2);
		m_recuritActors = p3;
		RefreshCurrentTuneDisplay(p4);
	}

	public void TryShowTuneMatchEfx()
	{
		m_tuneItemCtrl.TryShowTuneMatchEfx();
	}

	private void InitTuneNavigation()
	{
		if (m_prevTuneButton != null)
		{
			m_prevTuneButton.onClick.AddListener(OnPrevTuneClick);
		}
		if (m_nextTuneButton != null)
		{
			m_nextTuneButton.onClick.AddListener(OnNextTuneClick);
		}
	}

	private void OnPrevTuneClick()
	{
		if (m_tuneList != null && m_tuneList.Count != 0)
		{
			m_currentTuneIndex--;
			if (m_currentTuneIndex < 0)
			{
				m_currentTuneIndex = m_tuneList.Count - 1;
			}
			RefreshCurrentTuneDisplay();
			EventOnTuneChanged?.Invoke(GetCurrentTuneInfo());
		}
	}

	private void OnNextTuneClick()
	{
		if (m_tuneList != null && m_tuneList.Count != 0)
		{
			m_currentTuneIndex++;
			if (m_currentTuneIndex >= m_tuneList.Count)
			{
				m_currentTuneIndex = 0;
			}
			RefreshCurrentTuneDisplay();
			EventOnTuneChanged?.Invoke(GetCurrentTuneInfo());
		}
	}

	private void RefreshCurrentTuneDisplay(bool p1 = false)
	{
		if (!(m_tuneItemCtrl == null))
		{
			SimulationGameTuneTitleInfo currentTuneInfo = GetCurrentTuneInfo();
			if (currentTuneInfo != null)
			{
				m_tuneItemCtrl.UpdateItem(currentTuneInfo);
			}
			m_introduceTxt.SetTextSafely(currentTuneInfo.Conf.Introduction);
			m_slotDescTxt.SetActiveSafely(currentTuneInfo.Conf.SlotCount() > 0);
			RefreshScrollView(p1);
		}
	}

	private SimulationGameTuneTitleInfo GetCurrentTuneInfo()
	{
		if (m_tuneList == null || m_tuneList.Count == 0 || m_currentTuneIndex < 0 || m_currentTuneIndex >= m_tuneList.Count)
		{
			return null;
		}
		return m_tuneList.get_Item(m_currentTuneIndex);
	}

	private int FindTuneIndex(SimulationGameTuneTitleInfo p1)
	{
		if (p1 == null || m_tuneList == null)
		{
			return 0;
		}
		for (int i = 0; i < m_tuneList.Count; i++)
		{
			if (m_tuneList.get_Item(i).TuneTitleId == p1.TuneTitleId)
			{
				return i;
			}
		}
		return 0;
	}

	private void InitScrollRect()
	{
		if (!(m_scrollRect == null) && !(m_easyObjectPool == null))
		{
			m_actorItemPrefab.SetActiveSafely(p2: false);
			m_easyObjectPool.poolInfo[0].prefab = m_actorItemPrefab;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		SimulationGameActorListItemUIController simulationGameActorListItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGameActorListItemUIController>(p2);
		simulationGameActorListItemUIController.Init(simulationGameActorListItemUIController);
		simulationGameActorListItemUIController.RegisterItemNeedFillEvent(OnActorItemNeedFill);
		simulationGameActorListItemUIController.EventOnActorClick = (Action<int>)Delegate.Combine(simulationGameActorListItemUIController.EventOnActorClick, new Action<int>(OnActorClickFromList));
	}

	private void RefreshScrollView(bool p1 = false)
	{
		if (m_scrollRect == null)
		{
			return;
		}
		SimulationGameTuneTitleInfo currentTuneInfo = GetCurrentTuneInfo();
		int curTuneId = ((currentTuneInfo != null && currentTuneInfo.Conf != null) ? currentTuneInfo.Conf.ID : 0);
		m_recuritActors.Sort((int num, int num2) =>
		{
			SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = SimulationGameUtility.FindActorTune(num);
			SimulationGameTuneTitleInfo simulationGameTuneTitleInfo2 = SimulationGameUtility.FindActorTune(num2);
			bool flag = simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.Conf != null && simulationGameTuneTitleInfo.Conf.ID == curTuneId;
			bool flag2 = simulationGameTuneTitleInfo2 != null && simulationGameTuneTitleInfo2.Conf != null && simulationGameTuneTitleInfo2.Conf.ID == curTuneId;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int num3 = SimulationGameUtility.CalcActorMatchShowCondsCount(curTuneId, num);
			int num4 = SimulationGameUtility.CalcActorMatchShowCondsCount(curTuneId, num2);
			if (num3 != num4)
			{
				return num4 - num3;
			}
			bool flag3 = simulationGameTuneTitleInfo == null;
			bool flag4 = simulationGameTuneTitleInfo2 == null;
			return (flag3 != flag4) ? ((!flag3) ? 1 : (-1)) : (num - num2);
		});
		int totalCount = m_recuritActors?.Count ?? 0;
		m_scrollRect.totalCount = totalCount;
		int p2 = ((!p1) ? m_scrollRect.StartItemIndex : 0);
		m_scrollRect.RefillCells(p2, p1);
	}

	private void OnActorItemNeedFill(UIControllerBase p1)
	{
		SimulationGameActorListItemUIController simulationGameActorListItemUIController = p1 as SimulationGameActorListItemUIController;
		if (!(simulationGameActorListItemUIController == null))
		{
			int itemIndex = simulationGameActorListItemUIController.GetComponent<ScrollItemBaseUIController>().ItemIndex;
			if (m_recuritActors != null && itemIndex >= 0 && itemIndex < m_recuritActors.Count)
			{
				int p2 = m_recuritActors.get_Item(itemIndex);
				simulationGameActorListItemUIController.UpdateItem(p2);
			}
		}
	}

	private void OnActorClickFromList(int p1)
	{
		EventOnActorClickFromList?.Invoke(p1);
	}

	private void OnTuneItemClick(UIControllerBase p1)
	{
		SimulationGamePerformanceTuneItemUIController simulationGamePerformanceTuneItemUIController = p1 as SimulationGamePerformanceTuneItemUIController;
		EventOnTuneClick?.Invoke(simulationGamePerformanceTuneItemUIController.TuneInfo);
	}

	private void OnActorSlotClick(SimulationGameTuneTitleInfo p1, int p2)
	{
		EventOnActorSlotClick?.Invoke(p1, p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tuneItemCtrl = GameObjectUtility.AddControllerToGameObject<SimulationGamePerformanceTuneItemUIController>(m_currentTuneItemRoot.gameObject);
		m_tuneItemCtrl.Init(m_tuneItemCtrl);
		SimulationGamePerformanceTuneItemUIController tuneItemCtrl = m_tuneItemCtrl;
		tuneItemCtrl.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(tuneItemCtrl.EventOnUIItemClick, new Action<UIControllerBase>(OnTuneItemClick));
		SimulationGamePerformanceTuneItemUIController tuneItemCtrl2 = m_tuneItemCtrl;
		tuneItemCtrl2.EventOnActorSlotClick = (Action<SimulationGameTuneTitleInfo, int>)Delegate.Combine(tuneItemCtrl2.EventOnActorSlotClick, new Action<SimulationGameTuneTitleInfo, int>(OnActorSlotClick));
		InitTuneNavigation();
		InitScrollRect();
	}
}
