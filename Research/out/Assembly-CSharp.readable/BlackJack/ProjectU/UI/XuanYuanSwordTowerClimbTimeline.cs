using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerClimbTimeline : MonoBehaviour
{
	private XuanYuanSwordTowerUIController m_uiCtrl;

	private XuanYuanSwordTowerContext m_context;

	private XuanYuanSwordTower3DController m_3dCtrl;

	private XuanYuanSwordTowerHeroClimb m_leftHeroStep;

	private XuanYuanTowerTimelineParallelProcess m_timeline = new XuanYuanTowerTimelineParallelProcess();

	public void InitCmps(XuanYuanSwordTowerUIController p1, XuanYuanSwordTower3DController p2, XuanYuanSwordTowerContext p3)
	{
		m_uiCtrl = p1;
		m_context = p3;
		m_3dCtrl = p2;
		m_leftHeroStep = new XuanYuanSwordTowerHeroClimb();
		m_leftHeroStep.InitGameObjects(m_uiCtrl.m_towerStepParent, m_uiCtrl.m_towerStepItem, m_uiCtrl.m_littlePeople);
	}

	public void InitSteps(int p1)
	{
		if (m_leftHeroStep.m_totalSteps != p1)
		{
			StopCurrentTimeline();
			m_leftHeroStep.InitSteps(p1);
		}
	}

	public void SetCurStep(int p1, bool p2 = false, Action p3 = null)
	{
		StopCurrentTimeline();
		_ = m_leftHeroStep.m_heroStep;
		Vector3 heroPos = m_leftHeroStep.m_heroPos;
		Vector3 p4 = m_leftHeroStep.Step2HeroLocal(p1);
		p2 = p2 || Mathf.Approximately(p4.y, heroPos.y) || p4.y < heroPos.y;
		float p5 = (p2 ? 0f : ((p4.y - heroPos.y) / m_context.m_climbSpeed));
		AddVector3Process(ENXuanYuanSwordTowerClimbType.Climb, heroPos, p4, p5);
		float verticalNormalizedPosition = m_uiCtrl.m_bgScroll.verticalNormalizedPosition;
		float bgScrollNormalPos = XuanYuanSwordTowerEvents.GetBgScrollNormalPos(p1, m_context.m_curAreaTotalSteps);
		float p6 = (p2 ? 0f : m_context.m_bgscrollTime);
		verticalNormalizedPosition = ((bgScrollNormalPos - m_context.m_bgscrollDistance > 0f) ? (bgScrollNormalPos - m_context.m_bgscrollDistance) : 0f);
		AddFloatProcess(ENXuanYuanSwordTowerClimbType.BackgroundMove, verticalNormalizedPosition, bgScrollNormalPos, p6);
		Vector3 p7 = m_3dCtrl.m_3dHeroInitWorldPos;
		Vector3 p8 = new Vector3(p7.x, p7.y - m_context.m_runDistance, p7.z);
		if (!p2)
		{
			m_3dCtrl.m_3dHero.transform.position = Vector3.zero;
		}
		float p9 = (p2 ? 0f : m_context.m_runDistanceTime);
		AddVector3Process(ENXuanYuanSwordTowerClimbType.ThreeDMove, p8, p7, p9);
		m_timeline.m_onEnd = p3;
	}

	public void SelectWayPoint(int p1, Action p2)
	{
		StopCurrentTimeline();
		m_timeline.m_onEnd = p2;
		AddBaseProcess(ENXuanYuanSwordTowerClimbType.ThreeDRun, m_context.m_runTime);
	}

	private void AddBaseProcess(ENXuanYuanSwordTowerClimbType p1, float p2)
	{
		XuanYuanTowerTimelineProcessInfoBase xuanYuanTowerTimelineProcessInfoBase = new XuanYuanTowerTimelineProcessInfoBase(p2);
		xuanYuanTowerTimelineProcessInfoBase.m_param = p1;
		m_timeline.AddChild(xuanYuanTowerTimelineProcessInfoBase);
	}

	private void AddFloatProcess(ENXuanYuanSwordTowerClimbType p1, float p2, float p3, float p4)
	{
		XuanYuanTowerTimelineProcessInfoFloat xuanYuanTowerTimelineProcessInfoFloat = new XuanYuanTowerTimelineProcessInfoFloat(p2, p3, p4);
		xuanYuanTowerTimelineProcessInfoFloat.m_param = p1;
		m_timeline.AddChild(xuanYuanTowerTimelineProcessInfoFloat);
	}

	private void AddVector3Process(ENXuanYuanSwordTowerClimbType p1, Vector3 p2, Vector3 p3, float p4)
	{
		XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = new XuanYuanTowerTimelineProcessInfoVector3(p2, p3, p4);
		xuanYuanTowerTimelineProcessInfoVector.m_param = p1;
		m_timeline.AddChild(xuanYuanTowerTimelineProcessInfoVector);
	}

	private void StopCurrentTimeline()
	{
		foreach (XuanYuanTowerTimelineProcessInfoBase processing in m_timeline.GetProcessingList())
		{
			UpdateProcess(1f, processing);
		}
		CompleteTimeline();
	}

	private void CompleteTimeline()
	{
		Action onEnd = m_timeline.m_onEnd;
		m_timeline.m_onEnd = null;
		m_timeline.Clear();
		onEnd?.Invoke();
	}

	private void UpdateProcess(float p1, XuanYuanTowerTimelineProcessInfoBase p2)
	{
		switch (p2.m_param)
		{
		case ENXuanYuanSwordTowerClimbType.BackgroundMove:
		{
			XuanYuanTowerTimelineProcessInfoFloat xuanYuanTowerTimelineProcessInfoFloat = p2 as XuanYuanTowerTimelineProcessInfoFloat;
			m_uiCtrl.m_bgScroll.verticalNormalizedPosition = Mathf.Lerp(xuanYuanTowerTimelineProcessInfoFloat.m_start, xuanYuanTowerTimelineProcessInfoFloat.m_end, p1);
			break;
		}
		case ENXuanYuanSwordTowerClimbType.Climb:
		{
			XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = p2 as XuanYuanTowerTimelineProcessInfoVector3;
			m_leftHeroStep.UpdateHeroClimb(Vector3.Lerp(xuanYuanTowerTimelineProcessInfoVector.m_start, xuanYuanTowerTimelineProcessInfoVector.m_end, p1));
			if ((double)p1 >= 1.0)
			{
				m_leftHeroStep.Idle();
			}
			else
			{
				m_leftHeroStep.Run();
			}
			m_uiCtrl.UpdateAreaStep(m_context.m_curArea, m_leftHeroStep.m_heroStep, m_context.m_curAreaTotalSteps);
			break;
		}
		case ENXuanYuanSwordTowerClimbType.ThreeDMove:
		{
			XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = p2 as XuanYuanTowerTimelineProcessInfoVector3;
			m_3dCtrl.SetPosition(Vector3.Lerp(xuanYuanTowerTimelineProcessInfoVector.m_start, xuanYuanTowerTimelineProcessInfoVector.m_end, p1));
			if ((double)p1 >= 1.0)
			{
				m_3dCtrl.Idle();
			}
			else
			{
				m_3dCtrl.Run();
			}
			break;
		}
		case ENXuanYuanSwordTowerClimbType.ThreeDRun:
			if ((double)p1 >= 1.0)
			{
				m_3dCtrl.Idle();
			}
			else
			{
				m_3dCtrl.Run();
			}
			break;
		}
	}

	private void Update()
	{
		List<XuanYuanTowerTimelineProcessInfoBase> processingList = m_timeline.GetProcessingList();
		int count = processingList.Count;
		foreach (XuanYuanTowerTimelineProcessInfoBase item in processingList)
		{
			item.m_time += Time.deltaTime;
			UpdateProcess(item.Factor, item);
		}
		int count2 = m_timeline.GetProcessingList().Count;
		if (count != 0 && count2 == 0)
		{
			CompleteTimeline();
		}
	}
}
