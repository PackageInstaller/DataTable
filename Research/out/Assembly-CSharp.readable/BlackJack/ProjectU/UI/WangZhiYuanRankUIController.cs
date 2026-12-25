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

	public void Close(Action p1 = null)
	{
		StateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo p1, AbyssReappearLevelInfo p2, RankingListType p3 = RankingListType.RankingListType_AbyssReappearDamage, bool p4 = true)
	{
		ShowRankingList(p1, p3);
		UpdateRankTabState(p2.LevelId, new List<int> { p2.LevelId });
		if (p1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				int topDamage = p2.TopDamage;
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(topDamage));
			}
		}
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p3);
		string p5 = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024Shb(configDataRankingListInfo.NameStrKey) : string.Empty);
		m_rankTitle.SetTextSafely(p5);
		if (p4)
		{
			StateCtrl.SetToUIStateExtra("Open");
		}
	}

	private void OnToggleChange(int p1)
	{
		if (m_levelToggles.TryGetValue(p1, out var value) && value.isOn && m_selectedLevelId != p1)
		{
			ActionOnRankLevelChange(p1);
		}
	}

	private void UpdateRankTabState(int p1, List<int> p2)
	{
		if (m_levelToggles == null || m_levelToggles.Count == 0)
		{
			BuildToggles(p2);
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
		if (!m_levelToggles.TryGetValue(p1, out var _))
		{
			Debug.LogError("toggleEx not found: " + p1);
			return;
		}
		bool flag = m_selectedLevelId != p1;
		m_selectedLevelId = p1;
		foreach (KeyValuePair<int, LevelToggleEx> levelToggle in m_levelToggles)
		{
			m_rankToggleGroup.RegisterToggle(levelToggle.Value.m_toggleEx);
		}
		if (flag && m_levelToggles.TryGetValue(p1, out var value2))
		{
			m_rankToggleGroup.SetAllTogglesOff();
			value2.isOn = true;
		}
	}

	private void BuildToggles(List<int> p1)
	{
		m_levelToggles = new Dictionary<int, LevelToggleEx>();
		m_levelToggleTexts = new Dictionary<int, UTuple<Text, Text>>();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			int bossBattleId = p1.get_Item(i);
			LevelToggleEx levelToggleEx = m_ToggleBtnPool.Allocate();
			m_levelToggles.Add(bossBattleId, levelToggleEx);
			m_levelToggleTexts.Add(bossBattleId, new UTuple<Text, Text>(levelToggleEx.m_levelNameText, levelToggleEx.m_lightLevelNameText));
			levelToggleEx.m_toggleEx.onValueChanged.AddListener((bool flag) =>
			{
				OnToggleChange(bossBattleId);
			});
			m_rankToggleGroup.RegisterToggle(levelToggleEx.m_toggleEx);
		}
		m_rankToggleGroup.SetAllTogglesOff();
	}

	public void ShowCompletedLevelInfo(AbyssReappearLevelCompletedInfo p1)
	{
		AbysslChallengeLevelCompletedInfo p2 = new AbysslChallengeLevelCompletedInfo
		{
			CompletedCharSimpleInfos = p1.CompletedTopDamageCharInfos
		};
		m_LevelPassInfoCtrl.Show(p2);
	}

	private new void OnSelfStrongCharBtnClick(UIControllerBase p1)
	{
		if (m_rankingListInfo != null && m_rankingListInfo.PlayerList != null)
		{
			RankingListPlayerInfo rankingListPlayerInfo = m_rankingListInfo.PlayerList.FirstOrDefault((RankingListPlayerInfo rankingListPlayerInfo2) => rankingListPlayerInfo2.UserSummary != null && rankingListPlayerInfo2.UserSummary.UserId == GameStaticVar.gamePlayer._0024qkD());
			if (rankingListPlayerInfo == null)
			{
				rankingListPlayerInfo = new RankingListPlayerInfo
				{
					UserSummary = new UserSummary
					{
						UserId = GameStaticVar.gamePlayer._0024qkD()
					}
				};
			}
			OnStrongCharClick(rankingListPlayerInfo);
		}
	}

	private void OnStrongCharClick(RankingListPlayerInfo p1)
	{
		if (p1 == m_showingPlayerInfo && m_LevelPassInfoCtrl.IsShow())
		{
			m_LevelPassInfoCtrl.Hide();
		}
		else if (ActionOnQueryLevelPassInfo != null)
		{
			ActionOnQueryLevelPassInfo(p1, m_selectedLevelId);
			m_showingPlayerInfo = p1;
		}
	}

	private void OnPassHeroIconClick(int p1)
	{
		if (ActionOnPassHeroIconClick != null && m_showingPlayerInfo != null && m_showingPlayerInfo.UserSummary != null)
		{
			ActionOnPassHeroIconClick(m_showingPlayerInfo.UserSummary.UserId, p1);
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnPlayerItemClick(int p1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(RankingListType.RankingListType_AbyssReappearDamage, p1, m_selectedLevelId);
		if (playerSummaryInfo == null)
		{
			Debug.LogWarning($"WangZhiYuanRankUIController {RankingListType.RankingListType_AbyssReappearDamage} PlayerClick userSummary Error index={p1}");
		}
		else if (!(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024qkD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(playerSummaryInfo.UserId);
		}
	}
}
