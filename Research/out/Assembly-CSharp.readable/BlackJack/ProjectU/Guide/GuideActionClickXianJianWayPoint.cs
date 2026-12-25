using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickXianJianWayPoint)]
public class GuideActionClickXianJianWayPoint : GuideActionClickBase
{
	private int m_wayPointId;

	private bool m_showMask;

	private bool m_isCameraStarted;

	public override void OnRelease()
	{
		m_showMask = false;
		m_isCameraStarted = false;
		base.OnRelease();
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		Singleton<EventManager>.Instance._0024wob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		base.UnRegisterListener();
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideTouchMaskHide);
		End();
		WayPointInfo p = GameStaticVar.gamePlayer._0024eXD(m_wayPointId);
		Singleton<EventManager>.Instance._0024BOb(EventID.WolrdMap_OnRoadPointClick, p);
	}

	protected override void OnTickAction(float p1)
	{
		m_wayPointId = GetParam<int>(0);
		if (ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointId) == null || XianJianMapTask.Instance() == null)
		{
			return;
		}
		WorldMapWayPointBaseController wayPoint = XianJianMapTask.Instance().GetWayPoint(m_wayPointId);
		if (wayPoint == null || wayPoint.GetComponentInChildren<Collider>() == null)
		{
			return;
		}
		if (!m_isCameraStarted)
		{
			m_isCameraStarted = true;
			MonoSingleton<WorldMapCameraManager>.Instance.SetCameraLookAtPos(wayPoint.transform.position, () =>
			{
				StartTimer(0f, StartShowMask);
			});
		}
		if (m_showMask)
		{
			HandleCommonParamsFrom(1);
			Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByBounds, wayPoint.GetComponentInChildren<Collider>().bounds);
		}
	}

	private void StartShowMask()
	{
		m_showMask = true;
	}
}
