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

public class JiuRuTowerLevelDescBaseUIController : UIControllerBase
{
	protected List<JiuRuTowerAffixTabUIController> m_affixTabList = new List<JiuRuTowerAffixTabUIController>();

	protected JiuRuTowerAffixInfoDescUIController m_affixInfoDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/KeyWordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_keyWordRoot;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/ConditionGroup/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_victoryCondText;

	[AutoBind("./Detail/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_miniMapImage;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/EnergyCostGroup/CostValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyCost;

	[AutoBind("./Detail/EnergyCostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./Detail/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Detail/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixDescPanelRoot;

	[AutoBind("./Detail/TitleGroup/YindaoBuffImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_weakenButton;

	public event Action<int> EventOnAffixTabDescButtonClick;

	public event Action<GameObject> EventOnWeakenButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_affixTabList.Clear();
		foreach (GameObject child in m_keyWordRoot.GetChildren())
		{
			JiuRuTowerAffixTabUIController jiuRuTowerAffixTabUIController = GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixTabUIController>(child);
			jiuRuTowerAffixTabUIController.EventOnDescButtonClick += OnAffixTabDescButtonClick;
			m_affixTabList.Add(jiuRuTowerAffixTabUIController);
		}
		m_affixInfoDescCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixInfoDescUIController>(m_affixDescPanelRoot);
		m_affixDescPanelRoot.SetActiveSafely(_1: false);
		SetButtonClickListener("m_weakenButton", OnWeakenButtonClick);
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, string _1, int _1, JiuruTowerType _1, List<int> _1, int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		m_titleText.text = ConfigDataUtils._0024MGb(_1);
		m_victoryCondText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_miniMapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		for (int i = 0; i < m_affixTabList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_affixTabList.get_Item(i).gameObject.SetActiveSafely(_1: true);
				m_affixTabList.get_Item(i).UpdateItem(_1.get_Item(i), _1);
			}
			else
			{
				m_affixTabList.get_Item(i).gameObject.SetActiveSafely(_1: false);
			}
		}
		m_energyCost.text = _1.ToString();
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		m_weakenButton.SetActiveSafely(configDataJiuruTowerLevelInfo.IsShowWeakenBuff);
		m_energyRoot.SetActiveSafely(!JiuRuTowerUtil.IsLevelClear(_1));
	}

	public void UpdateAffixDescPanel(List<int> _1, JiuruTowerType _1)
	{
		if (m_affixInfoDescCtrl != null)
		{
			m_affixInfoDescCtrl.UpdatePanel(JiuRuTowerUtil.GetVisibleAffixIdList(_1), _1);
		}
	}

	public void ShowOrCloseAffixDescPanel(bool _1)
	{
		if (m_affixInfoDescCtrl != null)
		{
			m_affixInfoDescCtrl.ShowOrClosePanel(_1);
		}
	}

	private void OnAffixTabDescButtonClick(int _1)
	{
		if (EventOnAffixTabDescButtonClick != null)
		{
			EventOnAffixTabDescButtonClick(_1);
		}
	}

	private void OnWeakenButtonClick(UIControllerBase _1)
	{
		if (EventOnWeakenButtonClick != null)
		{
			EventOnWeakenButtonClick(m_weakenButton.gameObject);
		}
	}
}
