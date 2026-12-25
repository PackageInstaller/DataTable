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

public class RiftReviewEnterLevelUIController : UIControllerBase
{
	public Action<ConfigDataRiftReviewSectionInfo> EventOnAttack;

	public Action EventOnClsoe;

	public ConfigDataRiftReviewSectionInfo m_confSection;

	public ConfigDataRiftReviewLevelInfo m_confLvConf;

	private RiftChapterDifficult m_difficult;

	private List<CommonItemIconUIController> m_itemLst = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/DaliyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_daliyValueText;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/StageLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stageLevelText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_boxValueText;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_boxGroup;

	[AutoBind("./Detail/StageInfoGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achGroup;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achValueTxt;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achBtn;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achBgBtn;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/StageInfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_passImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_perfectImage;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataRiftReviewSectionInfo p1, RiftChapterDifficult p2)
	{
		m_confSection = p1;
		m_difficult = p2;
		m_confLvConf = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(m_confSection.RiftLevelId);
		m_panelState.SetToUIStateExtra("Show");
		UpdateInfo();
		ShowDropItems();
		RiftReviewUtils.RecordAllLevelId();
	}

	private void UpdateInfo()
	{
		bool flag = GameStaticVar.gamePlayer._0024qde(m_confSection.ID);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_confLvConf.BattleSceneId);
		if (!string.IsNullOrEmpty(configDataBattleSceneInfo.MinMap))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		}
		string text = ConfigDataUtils._0024Shb(m_confSection.DescStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_descText.text = text;
		m_nameText.text = ConfigDataUtils._0024Shb(m_confSection.NameStrKey);
		m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + RiftReviewUtils.GetDifficultConf(m_difficult).RecommendLevel;
		m_stageLevelText.SetActiveSafely(p2: false);
		m_passImage.SetActiveSafely(p2: false);
		m_perfectImage.SetActiveSafely(p2: false);
		m_passImage.SetActiveSafely(flag);
		m_winConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_boxValueText.text = RiftUtils.GetCompleteBattleShowBoxNum(configDataBattleSceneInfo.BattleTreasureBoxIds) + "/" + configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
		int completeBattleShowAchNum = RiftUtils.GetCompleteBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
		int battleShowAchNum = RiftUtils.GetBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
		m_achValueTxt.text = completeBattleShowAchNum + "/" + battleShowAchNum;
		m_achGroup.SetActiveSafely(battleShowAchNum > 0);
		m_boxGroup.SetActiveSafely(configDataBattleSceneInfo.BattleTreasureBoxIds.Count > 0);
		m_energyValueText.text = (flag ? m_confLvConf.EnergySuccess.ToString() : m_confLvConf.FirstEnergySuccess.ToString());
	}

	private void ShowDropItems()
	{
		int p = m_confLvConf.FirstRewardDropId;
		if (GameStaticVar.gamePlayer._0024qde(m_confSection.ID))
		{
			p = 0;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p, out var p2);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemLst.get_Item(i);
			if (i < p2.Count)
			{
				BagItem bagItem = p2.get_Item(i);
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgButton.onClick.AddListener(OnCloseCb);
		m_attackButton.onClick.AddListener(OnAttackCb);
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			m_itemLst.Add(component);
		}
		m_achGroup.onClick.AddListener(AchBtnCb);
	}

	private void OnCloseCb()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
			if (EventOnClsoe != null)
			{
				EventOnClsoe();
			}
		});
	}

	private void OnAttackCb()
	{
		if (EventOnAttack != null)
		{
			EventOnAttack(m_confSection);
		}
	}

	private void AchBtnCb()
	{
		int battleSceneId = m_confLvConf.BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo, p2: true, BattleType.BattleType_RiftReview);
		}
	}
}
