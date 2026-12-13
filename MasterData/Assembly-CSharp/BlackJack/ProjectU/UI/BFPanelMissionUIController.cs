using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFPanelMissionUIController : BFPanelBaseUIController
{
	private int m_lastSelectDay;

	private List<int> m_tmpMissionIds = new List<int>();

	public Transform m_buttonGroup;

	public Transform m_missionItemGroup;

	public BFMissionBottomScoreTextUIController[] m_missionNoviceTxts;

	public BFMissionBottomScoreItemUIController[] m_missionNoviceItems;

	public Text m_allNoviceTxt;

	public Text m_timeTxt;

	protected override void OnInit()
	{
		base.OnInit();
		m_buttonGroup = base.transform.Find("ButtonScrollView/ViewPort/ButtonGroup");
		m_missionItemGroup = base.transform.Find("ListScrollView/Viewport/Content");
		m_allNoviceTxt = base.transform.Find("UnderPanel/NowPoint/ValuText").GetComponent<Text>();
		m_timeTxt = base.transform.Find("TimeGroup/Text").GetComponent<Text>();
		m_missionNoviceTxts = new BFMissionBottomScoreTextUIController[5];
		m_missionNoviceItems = new BFMissionBottomScoreItemUIController[5];
		for (int i = 0; i < 5; i++)
		{
			string n = "UnderPanel/Text" + (i + 1);
			string n2 = "UnderPanel/ItemGroup/Item" + (i + 1);
			Transform transform = base.transform.Find(n);
			m_missionNoviceTxts[i] = transform.gameObject.AddComponent<BFMissionBottomScoreTextUIController>();
			Transform transform2 = base.transform.Find(n2);
			m_missionNoviceItems[i] = transform2.gameObject.AddComponent<BFMissionBottomScoreItemUIController>();
		}
		for (int j = 0; j < m_buttonGroup.childCount; j++)
		{
			m_buttonGroup.GetChild(j).gameObject.AddComponent<BFMissionDayBtnUIController>();
		}
		for (int k = 0; k < m_missionItemGroup.childCount; k++)
		{
			m_missionItemGroup.GetChild(k).gameObject.AddComponent<BFMissionItemUIController>();
		}
	}

	public override void UpdateInfo(ConfigDataBackFlowActivity _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			m_timeTxt.text = OperateBackFlowUtil.GetTimeStr();
			ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(_1.BackFlowID);
			int num = rewardInfo?.BackFlowPoints.Count ?? 0;
			int num2 = m_missionNoviceTxts.Length;
			for (int i = 0; i < num && i < num2; i++)
			{
				m_missionNoviceTxts[i].SetActiveSafely(_1: true);
				m_missionNoviceTxts[i].UpdateInfo(rewardInfo.BackFlowPoints.get_Item(i));
				m_missionNoviceItems[i].SetActiveSafely(_1: true);
				m_missionNoviceItems[i].UpdateInfo(rewardInfo.BackFlowPoints.get_Item(i), rewardInfo.DropReward.get_Item(i), OnRewardItemClick);
			}
			for (int j = num; j < num2; j++)
			{
				m_missionNoviceTxts[j].SetActiveSafely(_1: false);
				m_missionNoviceItems[j].SetActiveSafely(_1: false);
			}
			m_allNoviceTxt.text = OperateBackFlowUtil.GetMissionMaxScore().ToString();
			int count = _1.OperationalActivityParms.Count;
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_buttonGroup.gameObject, count);
			for (int k = 0; k < count && k < m_buttonGroup.childCount; k++)
			{
				BFMissionDayBtnUIController component = m_buttonGroup.GetChild(k).GetComponent<BFMissionDayBtnUIController>();
				component.UpdateInfo(k, OnDayBtnClick);
				component.UpdateState(k == m_lastSelectDay, CanDayGetReward(k));
			}
			UpdateMission();
		}
	}

	private List<int> GetMissionIds(ConfigDataBackFlowActivity _1, int _1)
	{
		m_tmpMissionIds.Clear();
		if (_1 == null)
		{
			return m_tmpMissionIds;
		}
		foreach (ActivityParam operationalActivityParm in _1.OperationalActivityParms)
		{
			if (operationalActivityParm.P2 == _1)
			{
				m_tmpMissionIds.Add(operationalActivityParm.P1);
			}
		}
		return m_tmpMissionIds;
	}

	private void OnRewardItemClick(int _1)
	{
		if (m_onTaskScoreItemClick != null)
		{
			m_onTaskScoreItemClick(ActivityInfo, _1);
		}
	}

	private void OnDayBtnClick(int _1)
	{
		if (m_lastSelectDay == _1)
		{
			return;
		}
		OperateBackFlowUtil.GetBackFlowActivityBase()?._0024tce();
		if (OperateBackFlowUtil.GetMissionDay() > _1)
		{
			m_lastSelectDay = _1;
			for (int i = 0; i < m_buttonGroup.childCount; i++)
			{
				m_buttonGroup.GetChild(i).GetComponent<BFMissionDayBtnUIController>().UpdateState(i == m_lastSelectDay, CanDayGetReward(i));
			}
			UpdateMission();
		}
	}

	private bool CanDayGetReward(int _1)
	{
		OperateBackFlowUtil.GetBackFlowActivityBase()?._0024tce();
		if (OperateBackFlowUtil.GetMissionDay() <= _1)
		{
			return false;
		}
		foreach (int missionId in GetMissionIds(ActivityInfo, _1 + 1))
		{
			if (OperateBackFlowUtil.CanGetMissionReward(missionId))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateMission()
	{
		List<int> missionIds = GetMissionIds(ActivityInfo, m_lastSelectDay + 1);
		missionIds = OperateBackFlowUtil.SortMissions(missionIds);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_missionItemGroup.gameObject, missionIds.Count);
		for (int i = 0; i < missionIds.Count; i++)
		{
			BFMissionItemUIController bFMissionItemUIController = null;
			if (m_missionItemGroup.childCount <= i)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_missionItemGroup.GetChild(0).gameObject);
				gameObject.transform.SetParent(m_missionItemGroup.transform, worldPositionStays: false);
				bFMissionItemUIController = gameObject.GetComponent<BFMissionItemUIController>();
			}
			else
			{
				bFMissionItemUIController = m_missionItemGroup.GetChild(i).GetComponent<BFMissionItemUIController>();
			}
			bFMissionItemUIController.UpdateInfo(missionIds.get_Item(i), OnMissionBtnClick);
		}
	}

	private void OnMissionBtnClick(int _1)
	{
		if (m_onTaskMissionClick != null)
		{
			m_onTaskMissionClick(ActivityInfo, _1);
		}
	}
}
