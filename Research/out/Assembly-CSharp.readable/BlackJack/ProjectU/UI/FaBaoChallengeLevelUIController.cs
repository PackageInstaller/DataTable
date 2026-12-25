using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeLevelUIController : UIControllerBase
{
	private int m_sceneId;

	private GameObjectPool<FaBaoChallengeLevelItemController> m_monsterPool = new GameObjectPool<FaBaoChallengeLevelItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton/EnergyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_energyTrans;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton/EnergyImage/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyTxt;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_passImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_perfectImage;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_monsterScroll;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemScrollView/ViewPort/Content/ItemButton", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_monsterItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_monsterPool.Setup(m_monsterItem, m_monsterScroll.content.gameObject);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((configDataFaBaoChallengeLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataFaBaoChallengeLevelInfo.BattleSceneId) : null);
		if (configDataBattleSceneInfo == null || gamePlayer == null)
		{
			return;
		}
		m_sceneId = configDataBattleSceneInfo.ID;
		m_nameText.text = UIUtility.GetComplexChineseNumber(configDataFaBaoChallengeLevelInfo.LevelNumber) + "·" + ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey);
		m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + configDataBattleSceneInfo.DefaultNpcLevel;
		int num = gamePlayer._0024vTD(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber ?? 0;
		bool flag = FaBaoChallengeUtil.IsPerfect(configDataFaBaoChallengeLevelInfo.BattleSceneId);
		int achieveNum = FaBaoChallengeUtil.GetAchieveNum(configDataFaBaoChallengeLevelInfo.BattleSceneId);
		int num2 = ((num >= configDataFaBaoChallengeLevelInfo.LevelNumber) ? configDataFaBaoChallengeLevelInfo.EnergySuccess : configDataFaBaoChallengeLevelInfo.FirstEnergySuccess);
		m_energyTrans.SetActiveSafely(num2 > 0);
		if (num2 > 0)
		{
			m_energyTxt.text = num2.ToString();
		}
		m_passImage.SetActiveSafely(num >= configDataFaBaoChallengeLevelInfo.LevelNumber && !flag);
		m_perfectImage.SetActiveSafely((num >= configDataFaBaoChallengeLevelInfo.LevelNumber) & flag);
		UIUtility.SetGameObjectChildrenActive(m_starGroup, configDataBattleSceneInfo.BattleAchievementIds.Count);
		for (int i = 0; i < m_starGroup.transform.childCount && i < configDataBattleSceneInfo.BattleAchievementIds.Count; i++)
		{
			Transform child = m_starGroup.transform.GetChild(i);
			if (i < achieveNum)
			{
				UIUtility.SetImageDefault(child.gameObject);
			}
			else
			{
				UIUtility.SetImageGray(child.gameObject);
			}
			Text component = child.transform.Find("TextGroup/Text").GetComponent<Text>();
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(configDataBattleSceneInfo.BattleAchievementIds.get_Item(i));
			component.text = ((configDataBattleAchievementInfo != null) ? ConfigDataUtils._0024Shb(configDataBattleAchievementInfo.DescStrKey) : string.Empty);
		}
		m_winConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		for (int j = 0; j < configDataFaBaoChallengeLevelInfo.Monsters.Count; j++)
		{
			m_monsterPool.Refresh(j, out var _).UpdateItem(configDataFaBaoChallengeLevelInfo.Monsters.get_Item(j), (configDataFaBaoChallengeLevelInfo.MonsterSkills.Count > j) ? configDataFaBaoChallengeLevelInfo.MonsterSkills.get_Item(j) : 0);
		}
		m_monsterPool.DeactiveFrom(configDataFaBaoChallengeLevelInfo.Monsters.Count);
	}

	private void AchBtnCb()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_sceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}
}
