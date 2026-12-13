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
		m_mirrorPrefab.SetActiveSafely(_1: false);
	}

	public void InitLevelGroup(int _1)
	{
		string text;
		switch (_1)
		{
		case 4:
			text = "GroupBy4";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy4);
			break;
		case 3:
			text = "GroupBy3";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy3);
			break;
		case 2:
			text = "GroupBy2";
			m_subLevelGroupCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerRoundFightSubLevelGroupUIController>(m_groupBy2);
			break;
		default:
			Debug.LogError("JiuRuTowerRoundFightUIController.InitLevelGroup SubLevel Count Error");
			return;
		}
		m_groupStateCtrl.SetToUIStateExtra(text);
		m_moonRootCtrl.SetToUIStateExtra(_1.ToString(), true);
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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public UIProcess GetRewardShowUIPrecess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rewardPreviewButtonCtrl, "CanGet"));
	}

	public void UpdatePanel(int _1, List<int> _1, Dictionary<int, bool> _1, bool _1 = false, int _1 = 0, bool _1 = false)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		m_isClearLevel = !JiuRuTowerUtil.IsLevelClear(_1) | _1;
		m_subLevelGroupCtrl.UpdatePanel(_1, _1, _1, _1, m_isClearLevel);
		m_rewardPreviewButtonCtrl.SetToUIStateExtra(m_isClearLevel ? "Normal" : "Hide");
		m_layerText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LayerUnit), UIUtility.GetSingleChineseNumber(configDataJiuruTowerLevelInfo.Level));
	}

	public void PlayerMoonAni(int _1)
	{
		m_subLevelGroupCtrl.PlayUnlockAni(_1, m_isClearLevel);
	}

	public GameObject GetRewardPreviewPanelRoot()
	{
		return m_rewardPreviewPanel;
	}

	private void OnDescButtonClick(int _1)
	{
		if (EventOnDescButtonClick != null)
		{
			EventOnDescButtonClick(_1);
		}
	}
}
