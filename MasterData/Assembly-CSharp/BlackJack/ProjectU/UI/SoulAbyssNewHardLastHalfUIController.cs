using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardLastHalfUIController : UIControllerBase
{
	private SoulAbyssNewHardDamageAchievementController m_damageAchievementCtrl;

	private SoulAbyssNewHardLastHalfFormationListUIController m_formationListCtrl;

	private GameObjectPool<SoulAbyssNewHardBuffItemUIController> m_bufItemPool = new GameObjectPool<SoulAbyssNewHardBuffItemUIController>();

	[AutoBind("./Root/PlayerCurrency/Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeTimeText;

	[AutoBind("./Root/DamagePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_damagePanelRoot;

	[AutoBind("./Root/DaysLeftPanel/SecondHalfActivateBuffGroup/IconScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffRoot;

	[AutoBind("./Root/DaysLeftPanel/SecondHalfActivateBuffGroup/IconScrollView/Viewport/Content/IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItem;

	[AutoBind("./Root/SecondHalfLineUpPannel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_formationListRoot;

	[AutoBind("./Root/DaysLeftPanel/SecondHalfActivateBuffGroup/Status", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffStateCtrl;

	public event Action<int> EventOnHeroIconClick;

	public event Action<int, GameObject> EventOnBuffItemClick;

	public event Action EventOnFormationDescButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageAchievementCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardDamageAchievementController>(m_damagePanelRoot);
		GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardBuffItemUIController>(m_buffItem);
		m_bufItemPool.Setup(m_buffItem, m_buffRoot);
		m_buffItem.SetActiveSafely(_1: false);
		m_formationListCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssNewHardLastHalfFormationListUIController>(m_formationListRoot);
		m_formationListCtrl.EventOnHeroIconClick += OnFormationHeroItemClick;
		m_formationListCtrl.EventOnFormationDescButtonClick += OnFormationDescButtonClick;
	}

	public void UpdatePanel(AbyssChallengeRoundInfo _1)
	{
		RefreshChallengeInfo(_1);
		RefreshBuffList(_1);
		RefreshFormationInfo(_1);
		RefreshDamageAchievementList(_1);
	}

	public void RefreshFormationInfo(AbyssChallengeRoundInfo _1)
	{
		m_formationListCtrl.RefreshFormationInfo(_1);
	}

	private void RefreshDamageAchievementList(AbyssChallengeRoundInfo _1)
	{
		m_damageAchievementCtrl.FillItems(_1);
	}

	private void RefreshBuffList(AbyssChallengeRoundInfo _1)
	{
		m_bufItemPool.Deactive();
		ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(_1.FirstBattlePoolId);
		m_buffStateCtrl.SetToUIStateExtra((_1.FirstHalfAchievementIds.Count > 0) ? "Common" : "None");
		foreach (int firstHalfAchievementId in _1.FirstHalfAchievementIds)
		{
			int num = configDataAbysslChallengeBattlePoolInfo.BattleAchIds.IndexOf(firstHalfAchievementId);
			int valueSafely = configDataAbysslChallengeBattlePoolInfo.NewHardAchIds.GetValueSafely(num, 0);
			int value = 0;
			_1.AchievementRandomEffects.TryGetValue(valueSafely, out value);
			ConfigDataAbysslChallengeAchieveAssistInfo configDataAbysslChallengeAchieveAssistInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeAchieveAssistInfo(value);
			if (configDataAbysslChallengeAchieveAssistInfo != null)
			{
				bool _2 = false;
				SoulAbyssNewHardBuffItemUIController soulAbyssNewHardBuffItemUIController = m_bufItemPool.Allocate(out _2);
				if (_2)
				{
					soulAbyssNewHardBuffItemUIController.Init(OnBuffItemClick);
				}
				soulAbyssNewHardBuffItemUIController.UpdateItem(configDataAbysslChallengeAchieveAssistInfo?.ID ?? 0);
			}
		}
	}

	public void RefreshChallengeInfo(AbyssChallengeRoundInfo _1)
	{
		m_challengeTimeText.SetTextSafely($"{ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - _1.WeekSweepTimes}/{ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum}");
	}

	private void OnBuffItemClick(int _1, GameObject _1)
	{
		if (EventOnBuffItemClick != null)
		{
			EventOnBuffItemClick(_1, _1);
		}
	}

	private void OnFormationHeroItemClick(int _1)
	{
		if (EventOnHeroIconClick != null)
		{
			EventOnHeroIconClick(_1);
		}
	}

	private void OnFormationDescButtonClick()
	{
		if (EventOnFormationDescButtonClick != null)
		{
			EventOnFormationDescButtonClick();
		}
	}
}
