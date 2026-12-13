using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using GameProject.Script.Runtime.UI.Result;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultExpUIController : BattleResultProcessSequenceUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_continueBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_contentRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/TeamExpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerExpRoot;

	[AutoBind("./ResultPanel/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_actorSequenceRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/PrefectConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_condRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/MoZiDaoScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_moziScoreRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/YunNiScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_yunNiScoreRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/FuTuTaPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buddhaRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/OldAreaScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_oldRegionScoreRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/BossChallengePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossChallengeScoreRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/AbyssOfSoulPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_abyssChallengeResultRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/TotalScore", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_tianDiZhanJiScoreRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/ZhuZhenGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_friendPopularityRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/AddFriendsGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_friendInfoRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/WinRoundGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_tearlessActionCountRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/TirenessConsumeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_tearlessEnergyRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RewardItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rewardItemGroup;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RewardItemGroup/TreasureBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_treasureBtn;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RewardItemGroup/TreasureBtn/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_treasureValueText;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RewardItemGroup/AchieveBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_achieveBtn;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RewardItemGroup/AchieveBtn/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_achieveValueText;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/RoguelikePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_roguelikeRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/YIShiJiHuiAddFriendsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yIShiJiHuiAddFriendsGroup;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/YIShiJiHuiOldAreaScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yIShiJiHuiOldAreaScorePanel;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/LingQiGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_relicRoot;

	[AutoBind("./ResultPanel/BattleResultGroup/ScrollView/Viewport/List/SanGruoScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_sanGuoPanel;

	private bool m_canClick;

	private bool m_isPlaying;

	private bool m_isPlayShowAnimEnd;

	private BattleResultCloudGalleryRecActorUIController m_cloudGalleryRecActorUIController;

	private BattleResultCloudGalleryScoreUIController m_cloudGalleryScoreUIController;

	private BattleResultConditionUIController m_conditionCtrl;

	private BattleResultMoziRoadScoreUIController m_moziRoadScoreCtrl;

	private BattleResultYunNiScoreUIController m_yunNiScoreCtrl;

	private BattleResultBuddhaUIController m_buddhaCtrl;

	private BattleResultOldRegionScoreUIController m_oldRegionScoreCtrl;

	private BattleResultBossChallengeScoreUIController m_bossChallengeScoreCtrl;

	private BattleResultPlayerExpUIController m_playerExpCtrl;

	private BattleResultAbyssOfSoulUIController m_abyssOfSoulResultUICtrl;

	private BattleResultTianDiZhanJiScoreUIController m_tianDiZhanJiScoreCtrl;

	private BattleResultActorRewardSequenceUIController m_actorSequenceCtrl;

	private BattleResultFriendPopularityUIController m_friendPopularityCtrl;

	private BattleResultFriendInfoUIController m_friendInfoCtrl;

	private BattleResultTearlessActionCountUIController m_tearlessActionCountCtrl;

	private BattleResultTearlessEnergyUIController m_tearlessEnergyCtrl;

	private BattleResultSpineActorUIController m_spineCtrl;

	private IAchievementUIController m_achieveCtrl;

	private BattleResultRefinerBloodUIController m_refinerBloodCtrl;

	private BattleResultRelicUICtrl m_relicResultUICtrl;

	private BattleResultCtriditionStyleUICtrl m_ctriditionStyleResultUICtrl;

	private BattleResultBossChallengeChinaStyleUICtrl m_bossChallengeChinaStyleUICtrl;

	private ConfigDataBattleSceneInfo m_battleSceneConfig;

	private BattleResultDataCollection m_collection;

	private List<BattleResultProcessUIController> m_switchCtrlList = new List<BattleResultProcessUIController>();

	private int m_maxAchieveCount;

	public override bool canStart => true;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_conditionCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultConditionUIController>(m_condRoot);
		m_moziRoadScoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultMoziRoadScoreUIController>(m_moziScoreRoot);
		m_yunNiScoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultYunNiScoreUIController>(m_yunNiScoreRoot);
		m_buddhaCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultBuddhaUIController>(m_buddhaRoot);
		m_oldRegionScoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultOldRegionScoreUIController>(m_oldRegionScoreRoot);
		m_bossChallengeScoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultBossChallengeScoreUIController>(m_bossChallengeScoreRoot);
		m_playerExpCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultPlayerExpUIController>(m_playerExpRoot);
		m_actorSequenceCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultActorRewardSequenceUIController>(m_actorSequenceRoot);
		m_spineCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultSpineActorUIController>(m_spineRoot);
		m_abyssOfSoulResultUICtrl = GameObjectUtility.AddControllerToGameObject<BattleResultAbyssOfSoulUIController>(m_abyssChallengeResultRoot);
		m_tianDiZhanJiScoreCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultTianDiZhanJiScoreUIController>(m_tianDiZhanJiScoreRoot);
		m_friendPopularityCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultFriendPopularityUIController>(m_friendPopularityRoot);
		m_friendInfoCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultFriendInfoUIController>(m_friendInfoRoot);
		m_tearlessActionCountCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultTearlessActionCountUIController>(m_tearlessActionCountRoot);
		m_tearlessEnergyCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultTearlessEnergyUIController>(m_tearlessEnergyRoot);
		m_refinerBloodCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultRefinerBloodUIController>(m_roguelikeRoot);
		m_relicResultUICtrl = GameObjectUtility.AddControllerToGameObject<BattleResultRelicUICtrl>(m_relicRoot);
		m_cloudGalleryScoreUIController = GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryScoreUIController>(m_yIShiJiHuiOldAreaScorePanel);
		m_cloudGalleryRecActorUIController = GameObjectUtility.AddControllerToGameObject<BattleResultCloudGalleryRecActorUIController>(m_yIShiJiHuiAddFriendsGroup);
		m_bossChallengeChinaStyleUICtrl = m_sanGuoPanel.AddPrefabController<BattleResultBossChallengeChinaStyleUICtrl>();
		m_continueBtn.onClick.AddListener(OnContinueBtnClicked);
		m_achieveBtn.onClick.AddListener(OnAchieveBtnClicked);
		AddCtrl(m_conditionCtrl, true, true);
		AddCtrl(m_moziRoadScoreCtrl, true, true);
		AddCtrl(m_yunNiScoreCtrl, true, true);
		AddCtrl(m_oldRegionScoreCtrl, true, true);
		AddCtrl(m_bossChallengeScoreCtrl, true, true);
		AddCtrl(m_buddhaCtrl, true, true);
		AddCtrl(m_abyssOfSoulResultUICtrl, true, true);
		AddCtrl(m_tianDiZhanJiScoreCtrl, true, true);
		AddCtrl(m_tearlessActionCountCtrl, true, true);
		AddCtrl(m_tearlessEnergyCtrl, true, true);
		AddCtrl(m_playerExpCtrl, true, false);
		AddCtrl(m_actorSequenceCtrl, true, false);
		AddCtrl(m_refinerBloodCtrl, true, false);
		AddCtrl(m_cloudGalleryScoreUIController, true, true);
		AddCtrl(m_cloudGalleryRecActorUIController, true, true);
		AddCtrl(m_relicResultUICtrl, true, true);
		AddCtrl(m_bossChallengeChinaStyleUICtrl, true, true);
		gameObject.SetActive(value: false);
	}

	private void OnContinueBtnClicked()
	{
		if (Singleton<BattleManager>.Instance.IsActiveContinuousBattle || !m_canClick)
		{
			return;
		}
		m_canClick = false;
		if (!Singleton<BattleManager>.Instance.IsActiveContinuousBattle && m_isPlaying)
		{
			m_achieveCtrl.SkipPlay();
			m_mainStateCtrl.SetToUIStateExtra("Show", true);
			if (!m_isPlayShowAnimEnd)
			{
				m_spineCtrl.Play();
				StartSequence();
				m_isPlayShowAnimEnd = true;
			}
			SkipProcess();
			PlayClose();
		}
		else
		{
			PlayClose();
		}
	}

	private void OnAchieveBtnClicked()
	{
		if (!Singleton<BattleManager>.Instance.IsActiveContinuousBattle && m_canClick)
		{
			m_achieveCtrl.UpdateView(m_battleSceneConfig, null, _1: true, _1: false, m_collection.battleType, m_collection);
			((BattleResultProcessSequenceUIController)m_achieveCtrl).StartProcess();
		}
	}

	protected override void OnStartProcess()
	{
		gameObject.SetActive(value: true);
		m_isPlaying = true;
		m_mainStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_isPlayShowAnimEnd = true;
			m_spineCtrl.Play();
			StartSequence();
		});
	}

	protected override void OnSequenceEnd(IBattleResultProcess _1)
	{
		m_isPlaying = false;
		if (Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			PlayClose();
		}
		else
		{
			m_canClick = true;
		}
	}

	public void UpdateView(BattleResultDataCollection _1, int _1)
	{
		m_canClick = true;
		m_collection = _1;
		if (_1.battleType == BattleType.BattleType_CloudGallery)
		{
			m_cloudGalleryRecActorUIController.PlayShow();
			m_cloudGalleryRecActorUIController.UpdateView(m_collection);
			m_cloudGalleryScoreUIController.PlayShow();
			m_cloudGalleryScoreUIController.UpdateView(m_collection);
			SwitchCtrl(m_cloudGalleryRecActorUIController, m_cloudGalleryScoreUIController);
		}
		else if (_1.battleType == BattleType.BattleType_MoziBoss)
		{
			List<int> recommendHeroList = MoziRoadUtils.GetRecommendHeroList(ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1.moziBossInfoId).ContentId);
			if (recommendHeroList == null || recommendHeroList.Count == 0)
			{
				m_moziRoadScoreCtrl.PlayShow();
				m_moziRoadScoreCtrl.UpdateView(m_collection);
				SwitchCtrl(m_moziRoadScoreCtrl);
			}
			else
			{
				m_yunNiScoreCtrl.PlayShow();
				m_yunNiScoreCtrl.UpdateView(m_collection);
				SwitchCtrl(m_yunNiScoreCtrl);
			}
		}
		else if (_1.battleType == BattleType.BattleType_BuddhaChallenge || _1.battleType == BattleType.BattleType_BuddhaDaily)
		{
			m_buddhaCtrl.PlayShow();
			m_buddhaCtrl.UpdateView(m_collection);
			SwitchCtrl(m_buddhaCtrl);
		}
		else if (_1.battleType == BattleType.BattleType_BossChallengeEx || _1.battleType == BattleType.BattleType_CliqueChallengeChallenge)
		{
			m_bossChallengeScoreCtrl.PlayShow();
			m_bossChallengeScoreCtrl.UpdateView(m_collection);
			SwitchCtrl(m_bossChallengeScoreCtrl);
		}
		else if (_1.battleType == BattleType.BattleType_AbysslChallenge || (_1.battleType == BattleType.BattleType_AbysslChallengeNewHard && !BattleHelper._0024vUb(m_collection)) || (_1.battleType == BattleType.BattleType_SouShenBoss && m_collection.abyssLevelId > 0) || BattleStaticVar.battleType == BattleType.BattleType_XiyouBoss || BattleStaticVar.battleType == BattleType.BattleType_BotGame || BattleStaticVar.battleType == BattleType.BattleType_BotGameReward || BattleStaticVar.battleType == BattleType.BattleType_BotGameOldWorld || BattleStaticVar.battleType == BattleType.BattleType_BotGameRewardOldWorld || IsSixXuanXuChallengeResult(_1))
		{
			m_abyssOfSoulResultUICtrl.PlayShow();
			m_abyssOfSoulResultUICtrl.UpdateView(m_collection);
			SwitchCtrl(m_abyssOfSoulResultUICtrl);
		}
		else if (m_collection.battleType == BattleType.BattleType_TearlessGate)
		{
			m_tearlessActionCountCtrl.UpdateView(m_collection);
			m_tearlessEnergyCtrl.UpdateView(m_collection);
			m_tearlessActionCountCtrl.PlayShow();
			m_tearlessEnergyCtrl.PlayShow();
			SwitchCtrl(m_tearlessActionCountCtrl, m_tearlessEnergyCtrl);
		}
		else if (m_collection.battleType == BattleType.BattleType_RelicBattle)
		{
			m_relicResultUICtrl.SetActiveSafely(_1: true);
			m_relicResultUICtrl.UpdateView(m_collection);
			SwitchCtrl(m_relicResultUICtrl);
		}
		else if (m_collection.battleType == BattleType.BattleType_CTriditionalStyle)
		{
			m_ctriditionStyleResultUICtrl.UpdateView(_1);
			SwitchCtrl(m_ctriditionStyleResultUICtrl);
		}
		else if (m_collection.battleType == BattleType.BattleType_BossChallenge)
		{
			if (m_collection.GetIntParam("levelId", out var _))
			{
				m_bossChallengeChinaStyleUICtrl.PlayShow();
				m_bossChallengeChinaStyleUICtrl.UpdateView(m_collection);
				SwitchCtrl(m_bossChallengeChinaStyleUICtrl);
			}
			else
			{
				m_oldRegionScoreCtrl.PlayShow();
				m_oldRegionScoreCtrl.UpdateView(m_collection);
				SwitchCtrl(m_oldRegionScoreCtrl);
			}
		}
		else if (_1.needShowTianDiZhanJiResult)
		{
			m_tianDiZhanJiScoreCtrl.UpdateView(m_collection);
			SwitchCtrl(m_tianDiZhanJiScoreCtrl);
		}
		else if (m_collection.needShowOldRegionResult)
		{
			m_oldRegionScoreCtrl.PlayShow();
			m_oldRegionScoreCtrl.UpdateView(m_collection);
			SwitchCtrl(m_oldRegionScoreCtrl);
		}
		else if (_1.needAppraise)
		{
			m_conditionCtrl.UpdateView(_1);
			SwitchCtrl(m_conditionCtrl);
		}
		else
		{
			SwitchCtrl();
		}
		m_playerExpCtrl.UpdateView(_1);
		m_actorSequenceCtrl.UpdateView(_1);
		m_spineCtrl.UpdateView(_1, _1);
		m_battleSceneConfig = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.battleConfigId);
		m_achieveCtrl.UpdateView(m_battleSceneConfig, _1.achivementIdList, _1: true, _1: false, _1.battleType, _1);
		m_friendInfoCtrl.UpdateView(_1);
		m_friendInfoCtrl.SetActiveSafely(_1.friendAidRewardInfo != null);
		m_friendPopularityCtrl.UpdateView(_1);
		m_friendPopularityCtrl.SetActiveSafely(_1.friendAidRewardInfo != null);
		m_refinerBloodCtrl.UpdateView(_1);
		if (!UIUtility.CanShowAchievement(_1.battleType, _1: true) || Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			m_achieveCtrl.SkipPlay();
		}
		int num = 0;
		m_maxAchieveCount = 0;
		foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in m_battleSceneConfig.BattleAchievementInfos)
		{
			if (battleAchievementInfo.IsHide)
			{
				continue;
			}
			if (_1.battleType == BattleType.BattleType_AbysslChallengeNewHard)
			{
				AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
				if (abyssChallengeRoundInfo != null && abyssChallengeRoundInfo.FirstHalfAchievementIds.Contains(battleAchievementInfo.ID))
				{
					num++;
				}
			}
			else if (AchievementUtility.IsAchievementCompleted(battleAchievementInfo.ID))
			{
				num++;
			}
			m_maxAchieveCount++;
		}
		string format = "<color=#F39700FF>{0}</color>/{1}";
		bool flag = _1.maxTreasureCount > 0;
		bool flag2 = UIUtility.CanShowAchievement(_1.battleType, _1: true) && m_maxAchieveCount > 0;
		if (flag)
		{
			m_treasureValueText.text = string.Format(format, _1.showTreasureBoxCount, _1.maxTreasureCount);
		}
		m_treasureBtn.SetActiveSafely(flag);
		m_achieveValueText.text = string.Format(format, num, m_maxAchieveCount);
		m_achieveBtn.SetActiveSafely(flag2);
		m_rewardItemGroup.SetActiveSafely(flag | flag2);
	}

	public void InitSubUICtrl(IAchievementUIController _1)
	{
		m_achieveCtrl = _1;
		(m_achieveCtrl as UIControllerBase).SetActiveSafely(_1: false);
		AddProcess(m_achieveCtrl as BattleResultProcessSequenceUIController);
		if (BattleStaticVar.battleType == BattleType.BattleType_CTriditionalStyle)
		{
			GameObject gameObject = GameObjectUtility.CloneGameObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/CtriditionStyleResultPanel.prefab"), m_contentRoot);
			m_ctriditionStyleResultUICtrl = gameObject.AddPrefabController<BattleResultCtriditionStyleUICtrl>();
		}
	}

	private bool IsSixXuanXuChallengeResult(BattleResultDataCollection _1)
	{
		if (_1 == null || _1.battleType != BattleType.BattleType_SixXuanXu)
		{
			return false;
		}
		if (_1.GetIntParam("sixXuanXuIsChallengeLevel", out var _2))
		{
			return _2 > 0;
		}
		return false;
	}

	private void SwitchCtrl(params BattleResultProcessUIController[] _1)
	{
		foreach (BattleResultProcessUIController switchCtrl in m_switchCtrlList)
		{
			bool flag = false;
			if (_1 != null)
			{
				for (int i = 0; i < _1.Length; i++)
				{
					if (_1[i] == switchCtrl)
					{
						flag = true;
						break;
					}
				}
			}
			switchCtrl.SetActiveSafely(flag);
		}
	}

	private void PlayClose()
	{
		m_continueBtn.SetActiveSafely(_1: false);
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			End();
		});
	}

	private void AddCtrl(BattleResultProcessUIController _1, bool _1, bool _1)
	{
		if (_1)
		{
			AddProcess(_1);
		}
		if (_1)
		{
			m_switchCtrlList.Add(_1);
		}
	}
}
