using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneUIController : UIControllerBase
{
	public Action<SimulationGameTuneTitleInfo> EventOnTuneClick;

	private List<SimulationGameTuneTitleInfo> m_tuneList = new List<SimulationGameTuneTitleInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/Detail/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_income;

	[AutoBind("./Root/Detail/ScrollVewList", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/ScrollVewList", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/Detail/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_tuneItemPrefab;

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateTuneList(List<SimulationGameTuneTitleInfo> _1, bool _1)
	{
		m_tuneList = _1;
		SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
		int num = GameStaticVar.gamePlayer._0024Jee(simulationGameInfo, out var _);
		m_income.SetTextSafely(string.Format(StringTableId.StringTableId_SimulationGamePerDay.GetString(), "+" + num));
		RefreshScrollView(_1);
	}

	private int FindFirstIncompleteTuneIndex()
	{
		if (m_tuneList == null)
		{
			return 0;
		}
		for (int i = 0; i < m_tuneList.Count; i++)
		{
			SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = m_tuneList.get_Item(i);
			if (simulationGameTuneTitleInfo != null && simulationGameTuneTitleInfo.Conf != null)
			{
				int num = simulationGameTuneTitleInfo.Conf.SlotCount();
				if ((simulationGameTuneTitleInfo.JoinActorIds?.Count ?? 0) < num)
				{
					return i;
				}
			}
		}
		return 0;
	}

	private void InitScrollRect()
	{
		if (!(m_scrollRect == null) && !(m_easyObjectPool == null))
		{
			m_tuneItemPrefab.SetActiveSafely(_1: false);
			m_easyObjectPool.poolInfo[0].prefab = m_tuneItemPrefab;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		SimulationGamePerformanceTuneItemUIController simulationGamePerformanceTuneItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGamePerformanceTuneItemUIController>(_1);
		simulationGamePerformanceTuneItemUIController.Init(simulationGamePerformanceTuneItemUIController);
		simulationGamePerformanceTuneItemUIController.RegisterItemNeedFillEvent(OnTuneItemNeedFill);
		simulationGamePerformanceTuneItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(simulationGamePerformanceTuneItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnTuneItemClick));
		simulationGamePerformanceTuneItemUIController.EventOnActorSlotClick = (Action<SimulationGameTuneTitleInfo, int>)Delegate.Combine(simulationGamePerformanceTuneItemUIController.EventOnActorSlotClick, new Action<SimulationGameTuneTitleInfo, int>(OnActorSlotClick));
	}

	private void OnTuneItemNeedFill(UIControllerBase _1)
	{
		SimulationGamePerformanceTuneItemUIController simulationGamePerformanceTuneItemUIController = _1 as SimulationGamePerformanceTuneItemUIController;
		if (simulationGamePerformanceTuneItemUIController == null)
		{
			return;
		}
		int itemIndex = simulationGamePerformanceTuneItemUIController.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		if (itemIndex >= 0 && itemIndex < m_tuneList.Count)
		{
			SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = m_tuneList.get_Item(itemIndex);
			if (simulationGameTuneTitleInfo != null)
			{
				simulationGamePerformanceTuneItemUIController.UpdateItem(simulationGameTuneTitleInfo);
			}
		}
	}

	private void OnTuneItemClick(UIControllerBase _1)
	{
		SimulationGamePerformanceTuneItemUIController simulationGamePerformanceTuneItemUIController = _1 as SimulationGamePerformanceTuneItemUIController;
		EventOnTuneClick?.Invoke(simulationGamePerformanceTuneItemUIController.TuneInfo);
	}

	private void OnActorSlotClick(SimulationGameTuneTitleInfo _1, int _1)
	{
		EventOnTuneClick?.Invoke(_1);
	}

	private void RefreshScrollView(bool _1 = false)
	{
		if (!(m_scrollRect == null))
		{
			int num = (_1 ? FindFirstIncompleteTuneIndex() : 0);
			int num2 = (_1 ? num : m_scrollRect.StartItemIndex);
			m_scrollRect.totalCount = m_tuneList.Count;
			m_scrollRect.RefillCells(num2, _1);
			if (_1)
			{
				m_scrollRect.FillScrollImmediately();
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitScrollRect();
	}
}
