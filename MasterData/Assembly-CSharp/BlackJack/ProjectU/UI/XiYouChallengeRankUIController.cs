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

public class XiYouChallengeRankUIController : RankingListUIController
{
	private int m_selectedLevelId;

	private List<int> m_openedLevelIds;

	public Action ActionOnBackBtnClick;

	public Action<int> ActionOnRankLevelChange;

	public Action<string, Vector3> ActionOnPlayerItemClick;

	private GameObjectPool<LevelToggleEx> m_ToggleBtnPool = new GameObjectPool<LevelToggleEx>();

	private Dictionary<int, LevelToggleEx> m_levelToggles;

	private Dictionary<int, UTuple<Text, Text>> m_levelToggleTexts;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup m_rankToggleGroup;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/Group/ToggleItem/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_rankToggleItem;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle/ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankTitle;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ToggleBtnPool.Setup(m_rankToggleItem.gameObject, m_rankToggleGroup.gameObject);
		m_rankToggleItem.gameObject.SetActive(value: false);
		m_rankToggleGroup.UnregisterToggle(m_rankToggleItem);
		CloseBtn.AddClickListener(OnBackBtnClick);
		m_rankToggleGroup.allowSwitchOff = false;
		EventOnPlayerItemClick -= OnPlayerItemClick;
		EventOnPlayerItemClick += OnPlayerItemClick;
	}

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<XiYouChallengeRankListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<XiYouChallengeRankListItemController>(SelfItem);
		m_selfItemCtrl.StrongCharBtn.SetActiveSafely(p2: false);
	}

	public void Close(Action p1)
	{
		StateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo p1, int p2, List<int> p3, RankingListType p4 = RankingListType.RankingListType_XiyouBossChallenge, bool p5 = true)
	{
		ShowRankingList(p1, p4);
		UpdateRankTabState(p2, p3);
		if (p1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				int num = GameStaticVar.gamePlayer._0024WGe(p2);
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(num));
			}
		}
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p4);
		string p6 = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024Shb(configDataRankingListInfo.NameStrKey) : string.Empty);
		m_rankTitle.SetTextSafely(p6);
		if (p5)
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
			BuildToggles();
		}
		List<XiyouBossBattleInfo> source = GameStaticVar.gamePlayer._0024vGe().ToList();
		foreach (KeyValuePair<int, UTuple<Text, Text>> levelToggleTextPair in m_levelToggleTexts)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = source.FirstOrDefault((XiyouBossBattleInfo xiyouBossBattleInfo2) => xiyouBossBattleInfo2.Id == levelToggleTextPair.Key);
			if (xiyouBossBattleInfo == null)
			{
				Debug.LogError("bossChallengeInfo == null: " + levelToggleTextPair.Key);
				continue;
			}
			string p3 = xiyouBossBattleInfo.BossConf.Name;
			levelToggleTextPair.Value.Item1.SetTextSafely(p3);
			levelToggleTextPair.Value.Item2.SetTextSafely(p3);
		}
		if (!m_levelToggles.TryGetValue(p1, out var _))
		{
			Debug.LogError("toggleEx not found: " + p1);
			return;
		}
		bool flag = m_selectedLevelId != p1;
		m_selectedLevelId = p1;
		m_openedLevelIds = p2;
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

	private void BuildToggles()
	{
		List<int> list = (from p1 in GameStaticVar.gamePlayer._0024vGe()
			select p1.Id).ToList();
		m_levelToggles = new Dictionary<int, LevelToggleEx>();
		m_levelToggleTexts = new Dictionary<int, UTuple<Text, Text>>();
		m_ToggleBtnPool.Deactive();
		for (int num = 0; num < list.Count; num++)
		{
			int bossBattleId = list.get_Item(num);
			LevelToggleEx levelToggleEx = m_ToggleBtnPool.Allocate();
			m_levelToggles.Add(bossBattleId, levelToggleEx);
			m_levelToggleTexts.Add(bossBattleId, new UTuple<Text, Text>(levelToggleEx.m_levelNameText, levelToggleEx.m_lightLevelNameText));
			levelToggleEx.m_toggleEx.onValueChanged.AddListener((bool p1) =>
			{
				OnToggleChange(bossBattleId);
			});
			m_rankToggleGroup.RegisterToggle(levelToggleEx.m_toggleEx);
		}
		m_rankToggleGroup.SetAllTogglesOff();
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
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(RankingListType.RankingListType_XiyouBossChallenge, p1, m_selectedLevelId);
		if (playerSummaryInfo == null)
		{
			Debug.LogError($"SoulAbyssRankUIController {RankingListType.RankingListType_XiyouBossChallenge} PlayerClick userSummary Error index={p1}");
		}
		else if (!(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024qkD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(playerSummaryInfo.UserId);
		}
	}
}
