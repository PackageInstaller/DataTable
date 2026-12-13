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

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(RelicBattleLevelInfo _1, ConfigDataRelicBattleLevelInfo _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		m_titleText.SetTextSafely(configDataBattleSceneInfo.SceneName);
		m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelFormat);
		format = string.Format(format, _1.Difficulty);
		m_difficultyText.SetTextSafely(format);
		m_typeTag.SetToUIStateExtra((_1.LevelType == RelicBattleLevelType.RelicBattleLevelType_FreeBattle) ? "LuanDou" : "GongZhan", true);
		m_resetButton.SetActiveSafely(_1.BattleRecordInfo != null);
		m_relicHurtText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1._0024hKb()));
		m_oneHurtText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1._0024HKb()));
		int num = ((_1.BattleRecordInfo != null) ? _1.BattleRecordInfo.CompleteAchIds.Count : 0);
		int count = _1.BattleAchievement.Count;
		m_achievementText.SetTextSafely($"{num}/{count}");
		m_energyGo.SetActiveSafely(!_1.FirstPass);
		m_energyTxt.SetTextSafely(_1.FirstPassEnergy);
		RefreshHeroInfo(_1);
		RefreshRewardInfo(_1, _1);
	}

	private void RefreshHeroInfo(RelicBattleLevelInfo _1)
	{
		m_heroPool.Deactive();
		bool _2;
		if (_1.BattleRecordInfo == null || _1.BattleRecordInfo.CharInfos.IsNullOrEmpty())
		{
			m_heroPool.Allocate(out _2).UpdateView(null, 0);
			return;
		}
		foreach (CharSimpleInfo charInfo in _1.BattleRecordInfo.CharInfos)
		{
			m_heroPool.Allocate(out _2).UpdateView(charInfo, _1.BattleRecordInfo.RelicCharId);
		}
	}

	private void RefreshRewardInfo(RelicBattleLevelInfo _1, ConfigDataRelicBattleLevelInfo _1)
	{
		m_rewardPool.Deactive();
		if (_1.FirstPass)
		{
			m_rewardGroup.SetActiveSafely(_1: false);
			return;
		}
		m_rewardGroup.SetActiveSafely(_1: true);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(_1.FirstPassDropId, list);
		foreach (ItemInfo item in list)
		{
			m_rewardPool.Allocate(out var _).UpdateView(item);
		}
	}
}
