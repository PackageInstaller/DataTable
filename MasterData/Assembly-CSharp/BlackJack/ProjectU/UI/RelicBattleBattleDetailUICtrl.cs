using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleBattleDetailUICtrl : UIControllerBase
{
	private GameObjectPool<RelicBattleBattleDetailHeroUICtrl> m_heroPool;

	private GameObjectPool<RelicBattleBattleDetailRewardUICtrl> m_rewardPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/BGImages/TitleImage1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/DifficultyGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_difficultyText;

	[AutoBind("./Detail/StageInfoGroup/TypeTag", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_typeTag;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/Group1", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_missionButton;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/Group1/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_achievementText;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/Group2/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relicHurtText;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/Group3/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_oneHurtText;

	[AutoBind("./Detail/StageInfoGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_resetButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton/EnergyImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_energyGo;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton/EnergyImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyTxt;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardGroup;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemGroup/Item", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./Detail/StageInfoGroup/HeroGroup/CharImage1", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_heroPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPool = new GameObjectPool<RelicBattleBattleDetailHeroUICtrl>();
		m_heroPool.Setup(m_heroPrefab, m_heroPrefab.transform.parent.gameObject);
		m_rewardPool = new GameObjectPool<RelicBattleBattleDetailRewardUICtrl>();
		m_rewardPool.Setup(m_itemPrefab, m_itemPrefab.transform.parent.gameObject);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(RelicBattleLevelInfo p1, ConfigDataRelicBattleLevelInfo p2)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2.BattleSceneId);
		m_titleText.SetTextSafely(configDataBattleSceneInfo.SceneName);
		m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelFormat);
		format = string.Format(format, p2.Difficulty);
		m_difficultyText.SetTextSafely(format);
		m_typeTag.SetToUIStateExtra((p2.LevelType == RelicBattleLevelType.RelicBattleLevelType_FreeBattle) ? "LuanDou" : "GongZhan", p2: true);
		m_resetButton.SetActiveSafely(p1.BattleRecordInfo != null);
		m_relicHurtText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p1._0024Qlb()));
		m_oneHurtText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p1._0024rlb()));
		int num = ((p1.BattleRecordInfo != null) ? p1.BattleRecordInfo.CompleteAchIds.Count : 0);
		int count = p2.BattleAchievement.Count;
		m_achievementText.SetTextSafely($"{num}/{count}");
		m_energyGo.SetActiveSafely(!p1.FirstPass);
		m_energyTxt.SetTextSafely(p2.FirstPassEnergy);
		RefreshHeroInfo(p1);
		RefreshRewardInfo(p1, p2);
	}

	private void RefreshHeroInfo(RelicBattleLevelInfo p1)
	{
		m_heroPool.Deactive();
		bool p2;
		if (p1.BattleRecordInfo == null || p1.BattleRecordInfo.CharInfos.IsNullOrEmpty())
		{
			m_heroPool.Allocate(out p2).UpdateView(null, 0);
			return;
		}
		foreach (CharSimpleInfo charInfo in p1.BattleRecordInfo.CharInfos)
		{
			m_heroPool.Allocate(out p2).UpdateView(charInfo, p1.BattleRecordInfo.RelicCharId);
		}
	}

	private void RefreshRewardInfo(RelicBattleLevelInfo p1, ConfigDataRelicBattleLevelInfo p2)
	{
		m_rewardPool.Deactive();
		if (p1.FirstPass)
		{
			m_rewardGroup.SetActiveSafely(p2: false);
			return;
		}
		m_rewardGroup.SetActiveSafely(p2: true);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p2.FirstPassDropId, list);
		foreach (ItemInfo item in list)
		{
			m_rewardPool.Allocate(out var _).UpdateView(item);
		}
	}
}
