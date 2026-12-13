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

	public void InitCmps(XuanYuanSwordTowerUIController _1, XuanYuanSwordTower3DController _1, XuanYuanSwordTowerContext _1)
	{
		m_uiCtrl = _1;
		m_context = _1;
		m_3dCtrl = _1;
		m_leftHeroStep = new XuanYuanSwordTowerHeroClimb();
		m_leftHeroStep.InitGameObjects(m_uiCtrl.m_towerStepParent, m_uiCtrl.m_towerStepItem, m_uiCtrl.m_littlePeople);
	}

	public void InitSteps(int _1)
	{
		if (m_leftHeroStep.m_totalSteps != _1)
		{
			StopCurrentTimeline();
			m_leftHeroStep.InitSteps(_1);
		}
	}

	public void SetCurStep(int _1, bool _1 = false, Action _1 = null)
	{
		StopCurrentTimeline();
		_ = m_leftHeroStep.m_heroStep;
		Vector3 heroPos = m_leftHeroStep.m_heroPos;
		Vector3 vector = m_leftHeroStep.Step2HeroLocal(_1);
		_1 = _1 || Mathf.Approximately(vector.y, heroPos.y) || vector.y < heroPos.y;
		float num = (_1 ? 0f : ((vector.y - heroPos.y) / m_context.m_climbSpeed));
		AddVector3Process(ENXuanYuanSwordTowerClimbType.Climb, heroPos, vector, num);
		float verticalNormalizedPosition = m_uiCtrl.m_bgScroll.verticalNormalizedPosition;
		float bgScrollNormalPos = XuanYuanSwordTowerEvents.GetBgScrollNormalPos(_1, m_context.m_curAreaTotalSteps);
		float num2 = (_1 ? 0f : m_context.m_bgscrollTime);
		verticalNormalizedPosition = ((bgScrollNormalPos - m_context.m_bgscrollDistance > 0f) ? (bgScrollNormalPos - m_context.m_bgscrollDistance) : 0f);
		AddFloatProcess(ENXuanYuanSwordTowerClimbType.BackgroundMove, verticalNormalizedPosition, bgScrollNormalPos, num2);
		Vector3 vector2 = m_3dCtrl.m_3dHeroInitWorldPos;
		Vector3 vector3 = new Vector3(vector2.x, vector2.y - m_context.m_runDistance, vector2.z);
		if (!_1)
		{
			m_3dCtrl.m_3dHero.transform.position = Vector3.zero;
		}
		float num3 = (_1 ? 0f : m_context.m_runDistanceTime);
		AddVector3Process(ENXuanYuanSwordTowerClimbType.ThreeDMove, vector3, vector2, num3);
		m_timeline.m_onEnd = _1;
	}

	public void SelectWayPoint(int _1, Action _1)
	{
		StopCurrentTimeline();
		m_timeline.m_onEnd = _1;
		AddBaseProcess(ENXuanYuanSwordTowerClimbType.ThreeDRun, m_context.m_runTime);
	}

	private void AddBaseProcess(ENXuanYuanSwordTowerClimbType _1, float _1)
	{
		XuanYuanTowerTimelineProcessInfoBase xuanYuanTowerTimelineProcessInfoBase = new XuanYuanTowerTimelineProcessInfoBase(_1);
		xuanYuanTowerTimelineProcessInfoBase.m_param = _1;
		m_timeline.AddChild(xuanYuanTowerTimelineProcessInfoBase);
	}

	private void AddFloatProcess(ENXuanYuanSwordTowerClimbType _1, float _1, float _1, float _1)
	{
		XuanYuanTowerTimelineProcessInfoFloat xuanYuanTowerTimelineProcessInfoFloat = new XuanYuanTowerTimelineProcessInfoFloat(_1, _1, _1);
		xuanYuanTowerTimelineProcessInfoFloat.m_param = _1;
		m_timeline.AddChild(xuanYuanTowerTimelineProcessInfoFloat);
	}

	private void AddVector3Process(ENXuanYuanSwordTowerClimbType _1, Vector3 _1, Vector3 _1, float _1)
	{
		XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = new XuanYuanTowerTimelineProcessInfoVector3(_1, _1, _1);
		xuanYuanTowerTimelineProcessInfoVector.m_param = _1;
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

	private void UpdateProcess(float _1, XuanYuanTowerTimelineProcessInfoBase _1)
	{
		switch (_1.m_param)
		{
		case ENXuanYuanSwordTowerClimbType.BackgroundMove:
		{
			XuanYuanTowerTimelineProcessInfoFloat xuanYuanTowerTimelineProcessInfoFloat = _1 as XuanYuanTowerTimelineProcessInfoFloat;
			m_uiCtrl.m_bgScroll.verticalNormalizedPosition = Mathf.Lerp(xuanYuanTowerTimelineProcessInfoFloat.m_start, xuanYuanTowerTimelineProcessInfoFloat.m_end, _1);
			break;
		}
		case ENXuanYuanSwordTowerClimbType.Climb:
		{
			XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = _1 as XuanYuanTowerTimelineProcessInfoVector3;
			m_leftHeroStep.UpdateHeroClimb(Vector3.Lerp(xuanYuanTowerTimelineProcessInfoVector.m_start, xuanYuanTowerTimelineProcessInfoVector.m_end, _1));
			if ((double)_1 >= 1.0)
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
			XuanYuanTowerTimelineProcessInfoVector3 xuanYuanTowerTimelineProcessInfoVector = _1 as XuanYuanTowerTimelineProcessInfoVector3;
			m_3dCtrl.SetPosition(Vector3.Lerp(xuanYuanTowerTimelineProcessInfoVector.m_start, xuanYuanTowerTimelineProcessInfoVector.m_end, _1));
			if ((double)_1 >= 1.0)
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
			if ((double)_1 >= 1.0)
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
