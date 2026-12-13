using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneItemUIController : ScrollItemBaseUIController
{
	public Action<SimulationGameTuneTitleInfo, int> EventOnActorSlotClick;

	private List<SimulationGamePerformanceTuneActorItemUIController> m_actorCtrlList = new List<SimulationGamePerformanceTuneActorItemUIController>();

	private List<SimulationGamePerformanceTuneConditionItemUIController> m_conditionList = new List<SimulationGamePerformanceTuneConditionItemUIController>();

	[AutoBind("./ItemName", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tuneQuality;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bgImage;

	[AutoBind("./ItemName/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tuneNameText;

	[AutoBind("./ItemName/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_tuneIcon;

	[AutoBind("./ConditionGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_conditionRoot;

	[AutoBind("./ArtistGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_actorStateCtrl;

	[AutoBind("./ArtistGroup/Heads", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_actorIconRoot;

	[AutoBind("./ResaultGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_performanceState;

	[AutoBind("./ResaultGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_incomeTxt;

	[AutoBind("./ResaultGroup/Add", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_incomeAdd;

	[AutoBind("./ResaultGroup/Fx", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_fxStateCtrl;

	public SimulationGameTuneTitleInfo TuneInfo { get; private set; }

	public void UpdateItem(SimulationGameTuneTitleInfo _1)
	{
		TuneInfo = _1;
		if (_1 != null && _1.Conf != null)
		{
			if (m_tuneIcon != null && !string.IsNullOrEmpty(_1.Conf.Icon))
			{
				m_tuneIcon.sprite = AssetUtility.GetSprite(_1.Conf.Icon);
			}
			if (m_tuneNameText != null)
			{
				m_tuneNameText.text = _1.Conf.Name;
			}
			SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
			ConfigDataSimulationGameFameInfo curFrameInfo = SimulationGameUtility.GetCurFrameInfo();
			int num = GameStaticVar.gamePlayer._0024jee(_1, simulationGameInfo, curFrameInfo);
			m_incomeTxt.SetTextSafely(string.Format(StringTableId.StringTableId_SimulationGamePerDay.GetString(), "+" + num));
			m_incomeAdd.SetActive(num > _1.Conf.FamePointsBase);
			bool flag = GameStaticVar.gamePlayer._0024iee(_1, simulationGameInfo);
			m_performanceState.SetToUIStateExtra(flag ? "Normal" : "Gray");
			m_bgImage.SetActiveSafely(ItemIndex % 2 != 0);
			UpdateActorIcons(_1.JoinActorIds);
			UpdateConditionItems();
		}
	}

	public void TryShowTuneMatchEfx()
	{
		SimulationGameInfo simulationGameInfo = SimulationGameUtility.GetSimulationGameInfo();
		if (simulationGameInfo != null && TuneInfo != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024iee(TuneInfo, simulationGameInfo);
			if ((null != m_fxStateCtrl) & flag)
			{
				m_fxStateCtrl.SetToUIStateExtra("Show");
			}
		}
	}

	private void UpdateActorIcons(HashSet<int> _1)
	{
		for (int i = 0; i < m_actorCtrlList.Count; i++)
		{
			int num = ((_1 != null && i < _1.Count) ? _1.ElementAt(i) : 0);
			SimulationGamePerformanceTuneActorItemUIController simulationGamePerformanceTuneActorItemUIController = m_actorCtrlList.get_Item(i);
			simulationGamePerformanceTuneActorItemUIController.UpdateItem(TuneInfo, num);
			simulationGamePerformanceTuneActorItemUIController.SetSlotIndex(i);
		}
	}

	private void UpdateConditionItems()
	{
		m_actorStateCtrl.SetToUIStateExtra((TuneInfo.Conf.SlotCount() > 0) ? "Normal" : "Empty");
		for (int i = 0; i < m_conditionList.Count; i++)
		{
			SGShowCond sGShowCond = ((TuneInfo.Conf.ShowConds.Count > i) ? TuneInfo.Conf.ShowConds.get_Item(i) : null);
			m_conditionList.get_Item(i).UpdateItem(TuneInfo, sGShowCond);
		}
	}

	private void OnActorSlotClick(SimulationGameTuneTitleInfo _1, int _1)
	{
		EventOnActorSlotClick?.Invoke(_1, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_actorCtrlList.Clear();
		for (int i = 0; i < m_actorIconRoot.transform.childCount; i++)
		{
			SimulationGamePerformanceTuneActorItemUIController simulationGamePerformanceTuneActorItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGamePerformanceTuneActorItemUIController>(m_actorIconRoot.transform.GetChild(i).gameObject);
			simulationGamePerformanceTuneActorItemUIController.EventOnActorSlotClick = (Action<SimulationGameTuneTitleInfo, int>)Delegate.Combine(simulationGamePerformanceTuneActorItemUIController.EventOnActorSlotClick, new Action<SimulationGameTuneTitleInfo, int>(OnActorSlotClick));
			m_actorCtrlList.Add(simulationGamePerformanceTuneActorItemUIController);
		}
		m_conditionList.Clear();
		for (int j = 0; j < m_conditionRoot.transform.childCount; j++)
		{
			SimulationGamePerformanceTuneConditionItemUIController item = GameObjectUtility.AddControllerToGameObject<SimulationGamePerformanceTuneConditionItemUIController>(m_conditionRoot.transform.GetChild(j).gameObject);
			m_conditionList.Add(item);
		}
	}
}
