using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameBuildingUpgradeUIController : UIControllerBase
{
	public Action<int> EventOnUpgradeClick;

	private readonly GameObjectPool<SimulationGameBuildingUpgradeItemUIController> m_itemPool = new GameObjectPool<SimulationGameBuildingUpgradeItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Root/Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	[AutoBind("./Root/Detail/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./Root/Detail/MoneyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moneyText;

	public int CurUpgradeHallId { get; set; } = -1;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(SimulationGameInfo p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		m_itemPool.Deactive();
		foreach (KeyValuePair<int, SimulationGameHallTechInfo> hallTech in p1.HallTechs)
		{
			SimulationGameHallTechInfo value = hallTech.Value;
			int techId = value.TechId;
			int level = value.Level;
			ConfigDataSimulationGameHallTechInfo conf = value.Conf;
			ConfigDataSimulationGameHallTechInfo nextLevel = ConfigDataSimulationGameHallTechInfo.GetNextLevel(techId, level);
			bool p3 = GameStaticVar.gamePlayer._0024mfe(p2, techId, out var _);
			bool p5 = nextLevel != null && p1.CurInComes >= nextLevel.ConsumeInCome;
			SimulationGameBuildingUpgradeItemUIController simulationGameBuildingUpgradeItemUIController = m_itemPool.Allocate(out var _);
			if (simulationGameBuildingUpgradeItemUIController == null)
			{
				Debug.LogError("[SimulationGameBuildingUpgradeUIController] Allocate item failed");
				continue;
			}
			simulationGameBuildingUpgradeItemUIController.UpdateItem(conf, nextLevel, level, p5, p3, CurUpgradeHallId == techId);
			simulationGameBuildingUpgradeItemUIController.EventOnUpgradeClick = OnItemUpgradeClick;
		}
		if (m_moneyText != null)
		{
			m_moneyText.text = $"{p1.CurInComes}";
		}
		CurUpgradeHallId = -1;
	}

	private void OnItemUpgradeClick(int p1)
	{
		EventOnUpgradeClick?.Invoke(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_itemPrefab, m_itemGroup);
		m_itemPrefab.SetActive(value: false);
	}
}
