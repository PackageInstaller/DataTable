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

public class JiuRuCompanionLevelDescUIController : UIControllerBase
{
	protected GameObjectPool<JiuRuTowerAffixTabUIController> m_affixTabPool = new GameObjectPool<JiuRuTowerAffixTabUIController>();

	protected JiuRuCompanionAffixInfoDescUIController m_affixInfoDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/KeyWordGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_keyWordRoot;

	[AutoBind("./Detail/KeyWordGroup/KeyWord", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_keyWordItemObj;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_npcLevelText;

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

	[AutoBind("./Detail/FetterGroup/FetterButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffStateCtrl;

	[AutoBind("./Detail/FetterGroup/DescScorllView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDescText;

	[AutoBind("./Detail/FetterGroup/FetterButton/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffLevelText;

	[AutoBind("./Detail/FetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffRoot;

	[AutoBind("./Detail/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepTipText;

	public event Action<int> EventOnAffixTabDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerAffixTabUIController>(m_keyWordItemObj);
		m_affixTabPool.Setup(m_keyWordItemObj, m_keyWordRoot);
		m_keyWordItemObj.SetActiveSafely(_1: false);
		m_affixInfoDescCtrl = GameObjectUtility.AddControllerToGameObject<JiuRuCompanionAffixInfoDescUIController>(m_affixDescPanelRoot);
		m_affixDescPanelRoot.SetActiveSafely(_1: false);
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1)
	{
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataJiuruCompanionLevelInfo.BattleSceneId);
		m_titleText.text = configDataJiuruCompanionLevelInfo.Name;
		m_victoryCondText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_miniMapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		m_npcLevelText.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
		List<int> visibleAffixIdList = JiuRuCompanionUtils.GetVisibleAffixIdList(configDataJiuruCompanionLevelInfo.AffixList);
		m_affixTabPool.Deactive();
		foreach (int item in visibleAffixIdList)
		{
			bool _2 = false;
			JiuRuTowerAffixTabUIController jiuRuTowerAffixTabUIController = m_affixTabPool.Allocate(out _2);
			if (_2)
			{
				jiuRuTowerAffixTabUIController.InitItem();
				jiuRuTowerAffixTabUIController.EventOnDescButtonClick += OnAffixTabDescButtonClick;
			}
			jiuRuTowerAffixTabUIController.UpdateCompanionItem(item);
		}
		int count = configDataJiuruCompanionLevelInfo.CondBufList.Count;
		if (count > 0)
		{
			m_buffRoot.SetActiveSafely(_1: true);
			m_buffStateCtrl.SetToUIStateExtra(count.ToString());
			ConfigDataCondBufInfo configDataCondBufInfo = ConfigDataLoader.Instance.GetConfigDataCondBufInfo(configDataJiuruCompanionLevelInfo.CondBufList.Last());
			m_buffDescText.SetTextSafely(configDataCondBufInfo.Desc);
			m_buffLevelText.SetTextSafely(count.ToString());
		}
		else
		{
			m_buffRoot.SetActiveSafely(_1: false);
		}
		m_energyRoot.SetActiveSafely(_1: false);
		int _3 = 0;
		bool flag = GameStaticVar.gamePlayer._0024BCe(_1, out _3);
		m_sweepButton.SetActiveSafely(flag);
		m_battleButton.SetActiveSafely(!flag);
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = GameStaticVar.gamePlayer._0024qXd((int)configDataJiuruCompanionLevelInfo.EnterType);
		m_sweepTipText.SetActiveSafely(jiuruCompanionEnterInfo != null);
		if (jiuruCompanionEnterInfo != null)
		{
			ConfigDataJiuruCompanionEnterInfo configDataJiuruCompanionEnterInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionEnterInfo(jiuruCompanionEnterInfo.EnterType);
			ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(jiuruCompanionEnterInfo.Grade);
			m_sweepTipText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_JiuRuCompanionSweepTip), configDataJiuruCompanionEnterInfo.Name, jiuruCompanionEnterInfo.DifficultyLevel, configDataJiuruCompanionGradeInfo.Name));
		}
	}

	public void UpdateAffixDescPanel(List<int> _1)
	{
		if (m_affixInfoDescCtrl != null)
		{
			m_affixInfoDescCtrl.UpdateCompanionPanel(JiuRuCompanionUtils.GetVisibleAffixIdList(_1));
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
}
