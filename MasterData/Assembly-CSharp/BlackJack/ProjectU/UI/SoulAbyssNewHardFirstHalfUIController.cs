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

public class SoulAbyssNewHardFirstHalfUIController : UIControllerBase
{
	private GameObjectPoolIns m_firstPassRewardPool = new GameObjectPoolIns();

	private GameObjectPool<SoulAbyssNewHardLastHalfHeroItemUIController> m_firstPassFormationPool = new GameObjectPool<SoulAbyssNewHardLastHalfHeroItemUIController>();

	private GameObjectPool<SoulAbyssNewHardFirstHalfAchievementItemUIController> m_achievementItemPool = new GameObjectPool<SoulAbyssNewHardFirstHalfAchievementItemUIController>();

	private GameObjectPool<SoulAbyssNewHardFirstHalfRandomEffectItemUIController> m_buffEffectSignPool = new GameObjectPool<SoulAbyssNewHardFirstHalfRandomEffectItemUIController>();

	[AutoBind("./Root/DaysLeftPanel/FirstHalfActivateBuffGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffDescText;

	[AutoBind("./Root/DaysLeftPanel/FirstHalfActivateBuffGroup/JobGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffSignRoot;

	[AutoBind("./Root/DaysLeftPanel/FirstHalfActivateBuffGroup/JobGroup/Electricty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffSignObj;

	[AutoBind("./Root/FirstHalfLineUpPannel/RewardScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_firstPassRewardRoot;

	[AutoBind("./Root/FirstHalfLineUpPannel/RewardScrollView/Viewport/Content/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_firstPassRewardItemObj;

	[AutoBind("./Root/ActivateBuff/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementRoot;

	[AutoBind("./Root/ActivateBuff/ScrollView/Viewport/Content/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementItemObj;

	[AutoBind("./Root/FirstHalfLineUpPannel/IconScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passFormationRoot;

	[AutoBind("./Root/FirstHalfLineUpPannel/IconScrollView/Viewport/Content/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passFormationItemObj;

	[AutoBind("./Root/FirstHalfLineUpPannel/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonPanelStateCtrl;

	[AutoBind("./Root/FirstHalfLineUpPannel/Detail/CompletedTitle/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_formationDescButton;

	public event Action<int, GameObject> EventOnBuffItemClick;

	public event Action EventOnFormationDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardFirstHalfRandomEffectItemUIController>(m_buffSignObj.gameObject);
		m_buffEffectSignPool.Setup(m_buffSignObj, m_buffSignRoot);
		m_buffSignObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardLastHalfHeroItemUIController>(m_passFormationItemObj);
		m_firstPassFormationPool.Setup(m_passFormationItemObj, m_passFormationRoot);
		m_passFormationItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(m_firstPassRewardItemObj.transform.GetChild(0).gameObject);
		m_firstPassRewardPool.Setup(m_firstPassRewardItemObj, m_firstPassRewardRoot);
		m_firstPassRewardItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardFirstHalfAchievementItemUIController>(m_achievementItemObj);
		m_achievementItemPool.Setup(m_achievementItemObj, m_achievementRoot);
		m_achievementItemObj.SetActiveSafely(p2: false);
		SetButtonClickListener("m_formationDescButton", OnFormationDescButtonClick);
	}

	public void UpdatePanel(AbyssChallengeRoundInfo p1)
	{
		RefreshAchievementsList(p1);
		RefreshBuffInfo(p1);
		if (!p1.FirstHalfPass)
		{
			RefreshFirstPassReward(p1);
		}
		else
		{
			RefreshPassFormation(p1);
		}
	}

	private void RefreshAchievementsList(AbyssChallengeRoundInfo p1)
	{
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(p1.FirstBattlePoolId);
		m_achievementItemPool.Deactive();
		for (int i = 0; i < configDataAbysslChallengeBattlePoolInfo.BattleAchIds.Count; i++)
		{
			bool p2 = false;
			SoulAbyssNewHardFirstHalfAchievementItemUIController soulAbyssNewHardFirstHalfAchievementItemUIController = m_achievementItemPool.Allocate(out p2);
			if (p2)
			{
				soulAbyssNewHardFirstHalfAchievementItemUIController.Init(OnBuffItemClick);
			}
			soulAbyssNewHardFirstHalfAchievementItemUIController.UpdateItem(p1, configDataAbysslChallengeBattlePoolInfo.BattleAchIds.get_Item(i), configDataAbysslChallengeBattlePoolInfo.NewHardAchIds.get_Item(i));
		}
	}

	private void RefreshFirstPassReward(AbyssChallengeRoundInfo p1)
	{
		m_buttonPanelStateCtrl.SetToUIStateExtra("FirstPass");
		m_firstPassRewardPool.Deactive();
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p1._0024geb().FirstHalfPassDropId, list);
		foreach (ItemInfo item in list)
		{
			bool p2 = false;
			CommonItemIconUIController componentInChildren = m_firstPassRewardPool.Allocate(out p2).GetComponentInChildren<CommonItemIconUIController>();
			if (p2)
			{
				componentInChildren.RegisterDefaultItemClick();
			}
			componentInChildren.SetItemInfo(item);
		}
	}

	private void RefreshPassFormation(AbyssChallengeRoundInfo p1)
	{
		m_buttonPanelStateCtrl.SetToUIStateExtra("Completed");
		m_firstPassFormationPool.Deactive();
		foreach (CharSimpleInfo firstHalfCharSimpleInfo in p1.FirstHalfCharSimpleInfos)
		{
			bool p2 = false;
			SoulAbyssNewHardLastHalfHeroItemUIController soulAbyssNewHardLastHalfHeroItemUIController = m_firstPassFormationPool.Allocate(out p2);
			if (p2)
			{
				soulAbyssNewHardLastHalfHeroItemUIController.Init();
			}
			soulAbyssNewHardLastHalfHeroItemUIController.UpdateNormalItem(firstHalfCharSimpleInfo);
		}
	}

	private void RefreshBuffInfo(AbyssChallengeRoundInfo p1)
	{
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(p1.FirstHalfConfId);
		m_buffDescText.SetTextSafely(configDataAbysslChallengeHalfPartInfo.FirstHalfBufDesc);
		m_buffEffectSignPool.Deactive();
		foreach (int firstRandomEffectId in p1.FirstRandomEffectIds)
		{
			ConfigDataAbysslChallengeRandomEffectInfo configDataAbysslChallengeRandomEffectInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRandomEffectInfo(firstRandomEffectId);
			bool p2 = false;
			SoulAbyssNewHardFirstHalfRandomEffectItemUIController soulAbyssNewHardFirstHalfRandomEffectItemUIController = m_buffEffectSignPool.Allocate(out p2);
			if (p2)
			{
				soulAbyssNewHardFirstHalfRandomEffectItemUIController.Init(OnBuffItemClick);
			}
			soulAbyssNewHardFirstHalfRandomEffectItemUIController.UpdateItem(configDataAbysslChallengeRandomEffectInfo.AssistIds.GetValueSafely(0, 0), configDataAbysslChallengeRandomEffectInfo.Sign);
		}
	}

	private void OnBuffItemClick(int p1, GameObject p2)
	{
		if (EventOnBuffItemClick != null)
		{
			EventOnBuffItemClick(p1, p2);
		}
	}

	private void OnFormationDescButtonClick(UIControllerBase p1)
	{
		if (EventOnFormationDescButtonClick != null)
		{
			EventOnFormationDescButtonClick();
		}
	}
}
