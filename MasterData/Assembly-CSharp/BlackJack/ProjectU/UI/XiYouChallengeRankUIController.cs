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
		m_selfItemCtrl.StrongCharBtn.SetActiveSafely(_1: false);
	}

	public void Close(Action _1)
	{
		StateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void ShowRankingList(RankingListInfo _1, int _1, List<int> _1, RankingListType _1 = RankingListType.RankingListType_XiyouBossChallenge, bool _1 = true)
	{
		ShowRankingList(_1, _1);
		UpdateRankTabState(_1, _1);
		if (_1 == null)
		{
			AbyssChallengeRankingListItemController abyssChallengeRankingListItemController = m_selfItemCtrl as AbyssChallengeRankingListItemController;
			if (abyssChallengeRankingListItemController != null)
			{
				int num = GameStaticVar.gamePlayer._0024mFe(_1);
				abyssChallengeRankingListItemController.SetSelfDefaultScore(SoulAbyssUtility.GetFormatDamageNum(num));
			}
		}
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		string text = ((configDataRankingListInfo != null) ? ConfigDataUtils._0024MGb(configDataRankingListInfo.NameStrKey) : string.Empty);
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
			BuildToggles();
		}
		List<XiyouBossBattleInfo> source = GameStaticVar.gamePlayer._0024KFe().ToList();
		foreach (KeyValuePair<int, UTuple<Text, Text>> levelToggleTextPair in m_levelToggleTexts)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = source.FirstOrDefault((XiyouBossBattleInfo xiyouBossBattleInfo2) => xiyouBossBattleInfo2.Id == levelToggleTextPair.Key);
			if (xiyouBossBattleInfo == null)
			{
				Debug.LogError("bossChallengeInfo == null: " + levelToggleTextPair.Key);
				continue;
			}
			string text = xiyouBossBattleInfo.BossConf.Name;
			levelToggleTextPair.Value.Item1.SetTextSafely(text);
			levelToggleTextPair.Value.Item2.SetTextSafely(text);
		}
		if (!m_levelToggles.TryGetValue(_1, out var _))
		{
			Debug.LogError("toggleEx not found: " + _1);
			return;
		}
		bool flag = m_selectedLevelId != _1;
		m_selectedLevelId = _1;
		m_openedLevelIds = _1;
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

	private void BuildToggles()
	{
		List<int> list = (from xiyouBossBattleInfo in GameStaticVar.gamePlayer._0024KFe()
			select xiyouBossBattleInfo.Id).ToList();
		m_levelToggles = new Dictionary<int, LevelToggleEx>();
		m_levelToggleTexts = new Dictionary<int, UTuple<Text, Text>>();
		m_ToggleBtnPool.Deactive();
		for (int num = 0; num < list.Count; num++)
		{
			int bossBattleId = list.get_Item(num);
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

	private void OnBackBtnClick()
	{
		if (ActionOnBackBtnClick != null)
		{
			ActionOnBackBtnClick();
		}
	}

	private void OnPlayerItemClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(RankingListType.RankingListType_XiyouBossChallenge, _1, m_selectedLevelId);
		if (playerSummaryInfo == null)
		{
			Debug.LogError($"SoulAbyssRankUIController {RankingListType.RankingListType_XiyouBossChallenge} PlayerClick userSummary Error index={_1}");
		}
		else if (!(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024ojD()))
		{
			GuildBattleMainUIUtil.ShowPlayerSimpleInfoUITask(playerSummaryInfo.UserId);
		}
	}
}
