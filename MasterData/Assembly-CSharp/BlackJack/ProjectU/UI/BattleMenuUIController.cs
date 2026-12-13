using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleMenuUIController : UIControllerBase
{
	private PrefectConditionUIController m_prefectConditionUIController;

	private ConditionUIController m_winConditionUIController;

	private ConditionUIController m_loseConditionUIController;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_quitButton;

	[AutoBind("./Margin/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/AchButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_achieveButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/AchButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_achievementText;

	[AutoBind("./Margin/Detail/UnderButtonGroup/SecretButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_secretButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/SettingButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_settingButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/RetreatButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_retreatButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/StrategyButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_strategyButton;

	[AutoBind("./Margin/Detail/UnderButtonGroup/EntrustButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_entrustButton;

	[AutoBind("./Margin/Detail/PrefectConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_prefectConditionGroup;

	[AutoBind("./Margin/Detail/WinConditionGroup/ConditionListGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_winConditionGroup;

	[AutoBind("./Margin/Detail/WinConditionGroup/DebugText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winConditionDebugText;

	[AutoBind("./Margin/Detail/LoseConditionGroup/ConditionListGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_loseConditionGroup;

	[AutoBind("./Margin/Detail/LoseConditionGroup/DebugText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_loseConditionDebugText;

	[AutoBind("./Margin/Detail/TopGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_prefectConditionUIController = GameObjectUtility.AddControllerToGameObject<PrefectConditionUIController>(m_prefectConditionGroup);
		m_winConditionUIController = GameObjectUtility.AddControllerToGameObject<ConditionUIController>(m_winConditionGroup);
		m_loseConditionUIController = GameObjectUtility.AddControllerToGameObject<ConditionUIController>(m_loseConditionGroup);
	}

	public void UpdateView(ConfigDataBattleSceneInfo _1)
	{
		m_mainUIState.SetToUIStateExtra("Show");
		UpdateAchievement();
		UpdateSecretButtonState();
		UpdateTitle(_1);
		m_prefectConditionUIController.UpdateView(_1);
		m_entrustButton.SetActiveSafely(UnchartedUIUtility.NeedShowEntrustBtn());
		m_strategyButton.SetActiveSafely(BattleHelper._0024jUb());
		IBattleCompReferee battleCompReferee = Singleton<BattleManager>.Instance.mainBattle._0024UCd();
		if (battleCompReferee != null)
		{
			string text = battleCompReferee._0024Pad();
			string text2 = battleCompReferee._0024Qad();
			if (!BattleHelper._0024MUb())
			{
				text = (TeamUtility.IsFriendTeamType(BattleTeamType.TeamA) ? battleCompReferee._0024Pad() : battleCompReferee._0024Qad());
				text2 = (TeamUtility.IsFriendTeamType(BattleTeamType.TeamA) ? battleCompReferee._0024Qad() : battleCompReferee._0024Pad());
			}
			m_winConditionUIController.UpdateView(text);
			m_loseConditionUIController.UpdateView(text2);
			m_winConditionDebugText.SetActiveSafely(_1: false);
			m_loseConditionDebugText.SetActiveSafely(_1: false);
		}
	}

	private void UpdateTitle(ConfigDataBattleSceneInfo _1)
	{
		string text = ConfigDataUtils._0024MGb(_1.SceneNameStrKey);
		m_titleText.text = text;
	}

	private void UpdateAchievement()
	{
		int num = 0;
		int num2 = 0;
		if (BattleStaticVar.isInMainBattleState || BattleStaticVar.isInPrepareState)
		{
			List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024avb(BattleStaticVar.mainBattle._0024gdd(), BattleStaticVar.battleType);
			if (list != null)
			{
				foreach (ConfigDataBattleAchievementInfo item in list)
				{
					if (!item.IsHide)
					{
						num++;
						if (AchievementUtility.IsAchievementCompleted(item.ID))
						{
							num2++;
						}
					}
				}
			}
		}
		m_achieveButton.SetActiveSafely(UIUtility.CanShowAchievement(BattleStaticVar.battleType, _1: false) && num > 0);
		m_achievementText.text = ((num > 0) ? $"{num2}/{num}" : string.Empty);
	}

	private void UpdateSecretButtonState()
	{
		m_secretButton.SetActiveSafely(BattleStaticVar.battleType == BattleType.BattleType_TearlessGate);
	}
}
