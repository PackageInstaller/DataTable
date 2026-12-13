using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MissionDailyScoreUIController : UIControllerBase
{
	private int m_lastLightScore;

	private int m_curLightScore;

	private int m_itemNumOfPage;

	private float m_tweenFloatScore;

	private List<MissionDailyScoreItemUIController> m_itemCtrls = new List<MissionDailyScoreItemUIController>();

	private GameObjectPool<MissionDailyScoreItemUIController> m_pool = new GameObjectPool<MissionDailyScoreItemUIController>();

	[AutoBind("./Top", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Top/TopValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentScore;

	[AutoBind("./Top/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalScore;

	[AutoBind("./Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scroll;

	[AutoBind("./Scroll/Item", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_scoreItemPrefab;

	public event Action<int> EventOnGetDailyScoreMissionReward;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Setup(m_scoreItemPrefab.gameObject, m_scroll.content.gameObject);
		m_itemNumOfPage = Mathf.FloorToInt(m_scroll.viewport.rect.size.y / m_scoreItemPrefab.GetComponent<LayoutElement>().preferredHeight);
	}

	public void UpdateView(bool _1)
	{
		m_pool.Deactive();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataDailyMissionScoreRewardInfo dailyMissionScoreCnf = MissionUIController.GetDailyMissionScoreCnf();
		if (dailyMissionScoreCnf == null)
		{
			return;
		}
		m_itemCtrls.Clear();
		int num = 0;
		int num2 = 0;
		bool _2 = false;
		bool flag = false;
		for (int i = 0; i < dailyMissionScoreCnf.ScoreList.Count; i++)
		{
			int num3 = ((i > 0) ? dailyMissionScoreCnf.ScoreList.get_Item(i - 1) : 0);
			int num4 = dailyMissionScoreCnf.ScoreList.get_Item(i);
			MissionDailyScoreItemUIController missionDailyScoreItemUIController = m_pool.Allocate(out _2);
			if (_2)
			{
				missionDailyScoreItemUIController.EventOnGetMissionReward += OnGetDailyMissionReward;
			}
			int num5 = ((dailyMissionScoreCnf.DropList.Count > i) ? dailyMissionScoreCnf.DropList.get_Item(i) : (-1));
			int num6 = -1;
			if (GameStaticVar.gamePlayer._0024jjD())
			{
				num6 = ((dailyMissionScoreCnf.NoviceSpeedDropList.Count > i) ? dailyMissionScoreCnf.NoviceSpeedDropList.get_Item(i) : (-1));
			}
			bool flag2 = MissionUIController.CangetDailyMissionScore(num4);
			bool flag3 = projectUPlayerContext.GamePlayer._0024Gyd(num4);
			flag |= flag2;
			if (flag2 && i > num)
			{
				num = i;
			}
			if (flag3 && i > num2)
			{
				num2 = i;
			}
			m_itemCtrls.Add(missionDailyScoreItemUIController);
			missionDailyScoreItemUIController.UpdateView(num3, num4, num5, num6);
		}
		m_curLightScore = projectUPlayerContext.GamePlayer._0024gyd();
		if (_1)
		{
			m_lastLightScore = m_curLightScore;
		}
		m_tweenFloatScore = m_lastLightScore;
		m_stateCtrl.SetToUIStateExtra(flag ? "Light" : "Normal");
		m_currentScore.text = m_curLightScore.ToString();
		m_totalScore.text = dailyMissionScoreCnf.ScoreList.get_Item(dailyMissionScoreCnf.ScoreList.Count - 1).ToString();
		if (m_curLightScore > m_lastLightScore)
		{
			return;
		}
		for (int j = 0; j < m_itemCtrls.Count; j++)
		{
			m_itemCtrls.get_Item(j).UpdateLightState();
		}
		if (_1)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_scroll.content);
			int num7 = ((num > 0) ? num : num2);
			int count = dailyMissionScoreCnf.ScoreList.Count;
			if (num7 < m_itemNumOfPage)
			{
				m_scroll.verticalNormalizedPosition = 1f;
				return;
			}
			if (num7 + m_itemNumOfPage > count)
			{
				m_scroll.verticalNormalizedPosition = 0f;
				return;
			}
			float value = 1f - (float)(num7 - m_itemNumOfPage + m_itemNumOfPage / 2) * 1f / (float)(count - m_itemNumOfPage);
			value = Mathf.Clamp01(value);
			m_scroll.verticalNormalizedPosition = value;
		}
	}

	private void Update()
	{
		if (m_lastLightScore >= m_curLightScore)
		{
			return;
		}
		m_tweenFloatScore += Time.deltaTime * 20f;
		m_lastLightScore = Mathf.FloorToInt(m_tweenFloatScore);
		m_lastLightScore = ((m_lastLightScore > m_curLightScore) ? m_curLightScore : m_lastLightScore);
		int num = 0;
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			MissionDailyScoreItemUIController missionDailyScoreItemUIController = m_itemCtrls.get_Item(i);
			bool flag = missionDailyScoreItemUIController.m_targetScore < m_lastLightScore || missionDailyScoreItemUIController.m_startScore > m_curLightScore;
			float value = (flag ? 0f : ((float)(m_lastLightScore - missionDailyScoreItemUIController.m_startScore) * 1f / (float)(missionDailyScoreItemUIController.m_targetScore - missionDailyScoreItemUIController.m_startScore)));
			value = Mathf.Clamp01(value);
			missionDailyScoreItemUIController.UpdateLightState(flag, value);
			if (value > 0f && value <= 1f)
			{
				num = i;
			}
			else if (missionDailyScoreItemUIController.m_targetScore < m_lastLightScore && i > num)
			{
				num = i;
			}
		}
		float verticalNormalizedPosition = m_scroll.verticalNormalizedPosition;
		if (num <= m_itemNumOfPage)
		{
			m_scroll.verticalNormalizedPosition = ((1f - verticalNormalizedPosition > 0.2f) ? 1f : verticalNormalizedPosition);
			return;
		}
		int count = m_itemCtrls.Count;
		float value2 = 1f - (float)(num - m_itemNumOfPage + m_itemNumOfPage / 2) * 1f / (float)(count - m_itemNumOfPage);
		value2 = Mathf.Clamp01(value2);
		m_scroll.verticalNormalizedPosition = ((Mathf.Abs(verticalNormalizedPosition - value2) > 0.2f) ? value2 : verticalNormalizedPosition);
	}

	private void OnGetDailyMissionReward(int _1)
	{
		if (EventOnGetDailyScoreMissionReward != null)
		{
			EventOnGetDailyScoreMissionReward(_1);
		}
	}
}
