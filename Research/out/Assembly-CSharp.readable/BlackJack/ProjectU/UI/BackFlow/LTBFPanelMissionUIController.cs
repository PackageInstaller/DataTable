using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelMissionUIController : LTBFPanelBaseUIController
{
	public Action<ConfigDataBackFlowActivity, int> ActionOnMissionItemClick;

	public Action<ConfigDataBackFlowActivity, int> ActionOnMissionScoreClick;

	private int m_selectedDay;

	private LTBFMissionDayToggleCtrl[] m_showingDayToggles;

	private LTBFMissionScoreUICtrl m_missionScoreCtrl;

	private GameObjectPool<LTBFMissionItemCtrl> m_missionItemPool = new GameObjectPool<LTBFMissionItemCtrl>();

	private GameObjectPool<LTBFMissionDayToggleCtrl> m_missionDayTogglePool = new GameObjectPool<LTBFMissionDayToggleCtrl>();

	[AutoBind("./ScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemProto;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemRoot;

	[AutoBind("./TopGroup/ScrollView/Viewport/Content/DayItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionDayToggleProto;

	[AutoBind("./TopGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionDayToggleRoot;

	[AutoBind("./TopGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_missionDayScrollRect;

	[AutoBind("./BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionScoreRoot;

	[AutoBind("./LeftGroup/ProgressGroup/CircleGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currentProgress;

	[AutoBind("./LeftGroup/ProgressGroup/CircleGroup/NumLine", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalProgress;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_missionItemPool.Setup(m_missionItemProto, m_missionItemRoot);
		m_missionItemProto.SetActiveSafely(p2: false);
		m_missionDayTogglePool.Setup(m_missionDayToggleProto, m_missionDayToggleRoot);
		m_missionDayToggleProto.SetActiveSafely(p2: false);
		m_missionScoreCtrl = GameObjectUtility.AddControllerToGameObject<LTBFMissionScoreUICtrl>(m_missionScoreRoot);
		m_missionScoreCtrl.ActionOnMissionScoreItemClick = (int p1) =>
		{
			if (ActionOnMissionScoreClick != null)
			{
				ActionOnMissionScoreClick(BackFlowInfo, p1);
			}
		};
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (ActivityParam operationalActivityParm in p1.OperationalActivityParms)
		{
			if (!dictionary.TryGetValue(operationalActivityParm.P2, out var value))
			{
				dictionary.Add(operationalActivityParm.P2, value: false);
			}
			if (!value && OperateBackFlowUtil.CanGetMissionReward(operationalActivityParm.P1))
			{
				dictionary.set_Item(operationalActivityParm.P2, true);
			}
		}
		int missionDay = OperateBackFlowUtil.GetMissionDay();
		foreach (KeyValuePair<int, bool> item in dictionary)
		{
			int p3 = ((missionDay >= item.Key && item.Value) ? 1 : 0);
			Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM, p3, p1.ID, item.Key);
		}
		Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM, 0, p1.ID, "ScorePointReward");
		ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(p1.BackFlowID);
		if (rewardInfo == null)
		{
			Debug.LogError("rewardInfo is null: " + p1.BackFlowID);
			return;
		}
		foreach (int backFlowPoint in rewardInfo.BackFlowPoints)
		{
			if (OperateBackFlowUtil.CanGetScoreReward(backFlowPoint))
			{
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY_ITEM, 1, p1.ID, "ScorePointReward");
				break;
			}
		}
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		base.UpdatePanel(p1, p2);
		int[] array = (from result in p1.OperationalActivityParms.Select((ActivityParam activityParam) => activityParam.P2).Distinct()
			orderby result
			select result).ToArray();
		if (m_showingDayToggles == null || m_showingDayToggles.Length != array.Count())
		{
			m_showingDayToggles = new LTBFMissionDayToggleCtrl[array.Count()];
			m_missionDayTogglePool.Deactive();
			for (int num = 0; num < array.Length; num++)
			{
				LTBFMissionDayToggleCtrl lTBFMissionDayToggleCtrl = m_missionDayTogglePool.Allocate();
				lTBFMissionDayToggleCtrl.InitInfo(p1, array[num]);
				lTBFMissionDayToggleCtrl.ActionOnDayBtnClick = OnMissionDayChange;
				lTBFMissionDayToggleCtrl.UpdateInfo(p1: false);
				m_showingDayToggles[num] = lTBFMissionDayToggleCtrl;
			}
			LTBFMissionDayToggleCtrl lTBFMissionDayToggleCtrl2 = m_showingDayToggles.LastOrDefault((LTBFMissionDayToggleCtrl lTBFMissionDayToggleCtrl3) => lTBFMissionDayToggleCtrl3.IsUnlock);
			m_selectedDay = ((lTBFMissionDayToggleCtrl2 != null) ? lTBFMissionDayToggleCtrl2.Day : array.FirstOrDefault());
		}
		OnMissionDayChange(m_selectedDay);
		m_missionDayScrollRect.horizontalNormalizedPosition = 1f * (float)Math.Max(0, m_selectedDay - 1) / (float)array.Length;
		UpdateScoreProgress();
	}

	private void OnMissionDayChange(int p1)
	{
		if (OperateBackFlowUtil.GetMissionDay() >= p1)
		{
			LTBFMissionDayToggleCtrl[] showingDayToggles = m_showingDayToggles;
			foreach (LTBFMissionDayToggleCtrl obj in showingDayToggles)
			{
				obj.UpdateInfo(obj.Day == p1);
			}
			m_selectedDay = p1;
			UpdateMissions();
		}
	}

	private void UpdateMissions()
	{
		UpdateRedPoint(BackFlowInfo);
		m_missionItemPool.Deactive();
		List<int> p = (from activityParam in BackFlowInfo.OperationalActivityParms
			where activityParam.P2 == m_selectedDay
			select activityParam.P1).ToList();
		p = OperateBackFlowUtil.SortMissions(p);
		int num = 0;
		foreach (int item in p)
		{
			LTBFMissionItemCtrl lTBFMissionItemCtrl = m_missionItemPool.Allocate();
			lTBFMissionItemCtrl.UpdateInfo(item);
			lTBFMissionItemCtrl.ActionOnMissionBtnClick = (int arg) =>
			{
				if (ActionOnMissionItemClick != null)
				{
					ActionOnMissionItemClick(BackFlowInfo, arg);
				}
			};
			if (OperateBackFlowUtil.IsMissionComplete(item))
			{
				num++;
			}
		}
		m_currentProgress.SetTextSafely(num);
		m_totalProgress.SetTextSafely(p.Count);
	}

	private void UpdateScoreProgress()
	{
		m_missionScoreCtrl.UpdateInfo(BackFlowInfo);
	}
}
