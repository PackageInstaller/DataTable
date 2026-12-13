using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanRankUIController : AbyssChallengeRankingListUIController
{
	private int m_selectedLevelId;

	public Action ActionOnBackBtnClick;

	public Action<int> ActionOnRankLevelChange;

	public Action<RankingListPlayerInfo, int> ActionOnQueryLevelPassInfo;

	public Action<string, int> ActionOnPassHeroIconClick;

	private RankingListPlayerInfo m_showingPlayerInfo;

	private SoulAbyssLevelPassInfoController m_LevelPassInfoCtrl;

	private GameObjectPool<LevelToggleEx> m_ToggleBtnPool = new GameObjectPool<LevelToggleEx>();

	private Dictionary<int, LevelToggleEx> m_levelToggles;

	private Dictionary<int, UTuple<Text, Text>> m_levelToggleTexts;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_rankToggleGroup;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rankToggleItem;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankTitle;

	[AutoBind("./AbyssTip", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelPassInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ToggleBtnPool.Setup(m_rankToggleItem.gameObject, m_rankToggleGroup.gameObject);
		m_rankToggleItem.gameObject.SetActive(value: false);
		m_rankToggleGroup.UnregisterToggle(m_rankToggleItem);
		CloseBtn.AddClickListener(OnBackBtnClick);
		m_rankToggleGroup.allowSwitchOff = false;
		EventOnPlayerStrongCharClick = OnStrongCharClick;
		EventOnSelfStrongCharClick -= OnStrongCharClick;
		EventOnSelfStrongCharClick += OnStrongCharClick;
		EventOnPlayerItemClick -= OnPlayerItemClick;
		EventOnPlayerItemClick += OnPlayerItemClick;
		m_LevelPassInfoCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssLevelPassInfoController>(m_levelPassInfo);
		m_LevelPassInfoCtrl.ActionOnPassHeroIconClick = OnPassHeroIconClick;
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankingListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankingListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfStrongCharBtnClick;
	}

	public void Close(Action _1 = null)
	{
		StateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo _1, AbyssReappearLevelInfo _1, RankingListType _1 = RankingListType.RankingListType_AbyssReappearDamage, bool _1 = true)
	{
		ShowRankingList(_1, _1);
		UpdateRankTabState(_1.LevelId, new List<int> { _1.LevelId });
		if (_1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				int topDamage = _1.TopDamage;
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(topDamage));
			}
		}
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		string text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024kGb(configDataRankingListInfo.NameStrKey) : string.Empty);
		m_rankTitle.SetTextSafely(text);
		if (_1)
		{
			StateCtrl.SetToUIStateExtra("Open");
		}
	}

	private void OnToggleChange(int _1)
	{
		if (m_levelToggles.TryGetValue(_1, out var value) && value.isOn && m_selectedLevelId != _1)
		{
			ActionOnRankLevelChange(_1);
		}
	}

	private void UpdateRankTabState(int _1, List<int> _1)
	{
		if (m_levelToggles == null || m_levelToggles.Count == 0)
		{
			BuildToggles(_1);
		}
		foreach (KeyValuePair<int, UTuple<Text, Text>> levelToggleText in m_levelToggleTexts)
		{
			ConfigDataAbyssReappearLevelInfo configDataAbyssReappearLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbyssReappearLevelInfo(levelToggleText.Key);
			if (configDataAbyssReappearLevelInfo == null)
			{
				Debug.LogError("levelConf == null: " + levelToggleText.Key);
				continue;
			}
			levelToggleText.Value.Item1.SetTextSafely(configDataAbyssReappearLevelInfo.Name);
			levelToggleText.Value.Item2.SetTextSafely(configDataAbyssReappearLevelInfo.Name);
		}
		if (!m_levelToggles.TryGetValue(_1, out var _))
		{
			Debug.LogError("toggleEx not found: " + _1);
			return;
		}
		bool flag = m_selectedLevelId != _1;
		m_selectedLevelId = _1;
		foreach (KeyValuePair<int, LevelToggleEx> levelToggle in m_levelToggles)
		{
			m_rankToggleGroup.RegisterToggle(levelToggle.Value.m_toggleEx);
		}
		if (flag && m_levelToggles.TryGetValue(_1, out var value2))
		{
			m_rankToggleGroup.SetAllTogglesOff();
			value2.isOn = true;
		}
	}

	private void BuildToggles(List<int> _1)
	{
		m_levelToggles = new Dictionary<int, LevelToggleEx>();
		m_levelToggleTexts = new Dictionary<int, UTuple<Text, Text>>();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			int bossBattleId = _1.get_Item(i);
			LevelToggleEx levelToggleEx = m_ToggleBtnPool.Allocate();
			m_levelToggles.Add(bossBattleId, levelToggleEx);
			m_levelToggleTexts.Add(bossBattleId, new UTuple<Text, Text>(levelToggleEx.m_levelNameText, levelToggleEx.m_lightLevelNameText));
			levelToggleEx.m_toggleEx.onValueChanged.AddListener(delegate
			{
				OnToggleChange(bossBattleId);
			});
			m_rankToggleGroup.RegisterToggle(levelToggleEx.m_toggleEx);
		}
		m_rankToggleGroup.SetAllTogglesOff();
	}

	public void ShowCompletedLevelInfo(AbyssReappearLevelCompletedInfo _1)
	{
		AbysslChallengeLevelCompletedInfo abysslChallengeLevelCompletedInfo = new AbysslChallengeLevelCompletedInfo
		{
			CompletedCharSimpleInfos = _1.CompletedTopDamageCharInfos
		};
		m_LevelPassInfoCtrl.Show(abysslChallengeLevelCompletedInfo);
	}

	private new void OnSelfStrongCharBtnClick(UIControllerBase _1)
	{
		if (m_rankingListInfo != null && m_rankingListInfo.PlayerList != null)
		{
			RankingListPlayerInfo rankingListPlayerInfo = m_rankingListInfo.PlayerList.FirstOrDefault((RankingListPlayerInfo rankingListPlayerInfo2) => rankingListPlayerInfo2.UserSummary != null && rankingListPlayerInfo2.UserSummary.UserId == GameStaticVar.gamePlayer._0024PeD());
			if (rankingListPlayerInfo == null)
			{
				rankingListPlayerInfo = new RankingListPlayerInfo
				{
					UserSummary = new UserSummary
					{
						UserId = GameStaticVar.gamePlayer._0024PeD()
					}
				};
			}
			OnStrongCharClick(rankingListPlayerInfo);
		}
	}

	private void OnStrongCharClick(RankingListPlayerInfo _1)
	{
		if (_1 == m_showingPlayerInfo && m_LevelPassInfoCtrl.IsShow())
		{
			m_LevelPassInfoCtrl.Hide();
		}
		else if (ActionOnQueryLevelPassInfo != null)
		{
			ActionOnQueryLevelPassInfo(_1, m_selectedLevelId);
			m_showingPlayerInfo = _1;
		}
	}

	private void OnPassHeroIconClick(int _1)
	{
		if (ActionOnPassHeroIconClick != null && m_showingPlayerInfo != null && m_showingPlayerInfo.UserSummary != null)
		{
			ActionOnPassHeroIconClick(m_showingPlayerInfo.UserSummary.UserId, _1);
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnPlayerItemClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(RankingListType.RankingListType_AbyssReappearDamage, _1, m_selectedLevelId);
		if (playerSummaryInfo == null)
		{
			Debug.LogWarning($"WangZhiYuanRankUIController {RankingListType.RankingListType_AbyssReappearDamage} PlayerClick userSummary Error index={_1}");
		}
		else if (!(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024PeD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(playerSummaryInfo.UserId);
		}
	}
}
