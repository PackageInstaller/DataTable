using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerRoundFightUIController : UIControllerBase
{
	private JiuRuTowerRoundFightSubLevelGroupUIController m_subLevelGroupCtrl;

	private List<JiuRuTowerMoonUIController> m_moonList = new List<JiuRuTowerMoonUIController>();

	private bool m_isClearLevel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupStateCtrl;

	[AutoBind("./Detail/DummyGroup/GroupBy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupBy4;

	[AutoBind("./Detail/DummyGroup/GroupBy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupBy3;

	[AutoBind("./Detail/DummyGroup/GroupBy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupBy2;

	[AutoBind("./Detail/Prefabs", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mirrorPrefab;

	[AutoBind("./Detail/GetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardPreviewButton;

	[AutoBind("./Detail/GetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardPreviewButtonCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/RewardsDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardPreviewPanel;

	[AutoBind("./Detail/MoonRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_moonRoot;

	[AutoBind("./Detail/MoonRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moonRootCtrl;

	[AutoBind("./Detail/BG/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_layerText;

	public event Action<int> EventOnDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerSubLevelViewUIController>(m_mirrorPrefab);
		m_mirrorPrefab.SetActiveSafely(p2: false);
	}

	public void InitLevelGroup(int p1)
	{
		string p2;
		switch (p1)
		{
		case 4:
			p2 = "GroupBy4";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy4);
			break;
		case 3:
			p2 = "GroupBy3";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy3);
			break;
		case 2:
			p2 = "GroupBy2";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy2);
			break;
		default:
			Debug.LogError("JiuRuTowerRoundFightUIController.InitLevelGroup SubLevel Count Error");
			return;
		}
		m_groupStateCtrl.SetToUIStateExtra(p2);
		m_moonRootCtrl.SetToUIStateExtra(p1.ToString(), p2: true);
		m_moonList.Clear();
		foreach (GameObject child in m_moonRoot.GetChildren())
		{
			if (child.activeSelf)
			{
				m_moonList.Add(GameObjectUtility.AddControllerToGameObject<JiuRuTowerMoonUIController>(child));
			}
		}
		if (m_subLevelGroupCtrl != null)
		{
			m_subLevelGroupCtrl.Init(m_mirrorPrefab, m_moonList);
			m_subLevelGroupCtrl.EventOnDescButtonClick += OnDescButtonClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public UIProcess GetRewardShowUIPrecess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rewardPreviewButtonCtrl, "CanGet"));
	}

	public void UpdatePanel(int p1, List<int> p2, Dictionary<int, bool> p3, bool p4 = false, int p5 = 0, bool p6 = false)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		m_isClearLevel = !JiuRuTowerUtil.IsLevelClear(p1) | p6;
		m_subLevelGroupCtrl.UpdatePanel(p2, p3, p4, p5, m_isClearLevel);
		m_rewardPreviewButtonCtrl.SetToUIStateExtra(m_isClearLevel ? "Normal" : "Hide");
		m_layerText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LayerUnit), UIUtility.GetSingleChineseNumber(configDataJiuruTowerLevelInfo.Level));
	}

	public void PlayerMoonAni(int p1)
	{
		m_subLevelGroupCtrl.PlayUnlockAni(p1, m_isClearLevel);
	}

	public GameObject GetRewardPreviewPanelRoot()
	{
		return m_rewardPreviewPanel;
	}

	private void OnDescButtonClick(int p1)
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(p1);
		}
	}
}
