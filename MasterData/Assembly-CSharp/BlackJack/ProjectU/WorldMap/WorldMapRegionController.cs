using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapRegionController : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public List<WorldMapWayPointDes> m_wayPointDesc = new List<WorldMapWayPointDes>();

	private List<WorldMapWayPointBaseController> m_wayPointCtrls = new List<WorldMapWayPointBaseController>();

	public List<WorldMapWayPointRelateDesc> m_wayPointRelateDesc = new List<WorldMapWayPointRelateDesc>();

	public List<WorldMapWayPointBigController> m_wayPointBigCtrls = new List<WorldMapWayPointBigController>();

	private WorldMapRegionDes m_desCtrl;

	private ConfigDataWayPointChapterInfo m_chapterInfo;

	public List<WorldMapWayPointBaseController> WayPointLst => m_wayPointCtrls;

	public List<WorldMapWayPointBigController> WayBigPointLst => m_wayPointBigCtrls;

	public ConfigDataWayPointChapterInfo ChapterInfo => m_chapterInfo;

	public static WorldMapRegionController CreateRegion(ConfigDataWayPointChapterInfo _1, WorldMapRegionDes _1)
	{
		WorldMapRegionController orAddComponent = _1.gameObject.GetOrAddComponent<WorldMapRegionController>();
		orAddComponent.transform.SetParent(_1.transform, worldPositionStays: false);
		orAddComponent.transform.localPosition = Vector3.zero;
		orAddComponent.transform.localScale = Vector3.one;
		orAddComponent.transform.localRotation = Quaternion.identity;
		orAddComponent.Initialize(_1, _1);
		orAddComponent.InitRoadPointList();
		return orAddComponent;
	}

	public void Initialize(ConfigDataWayPointChapterInfo _1, WorldMapRegionDes _1)
	{
		m_desCtrl = _1;
		m_chapterInfo = _1;
		InitWayPointDescList();
	}

	public WorldMapWayPointBaseController GetWayPoint(int _1)
	{
		foreach (WorldMapWayPointBaseController wayPointCtrl in m_wayPointCtrls)
		{
			if (wayPointCtrl != null && wayPointCtrl.WayPointInfo != null && wayPointCtrl.WayPointInfo.m_id == _1)
			{
				return wayPointCtrl;
			}
		}
		return null;
	}

	public void OnPointerClick(PointerEventData _1)
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.WolrdMap_OnRoadRegionClick, m_chapterInfo);
	}

	public void UpdateWaypointState()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (WorldMapWayPointBaseController wayPointCtrl in m_wayPointCtrls)
		{
			WayPointInfo wayPointInfo = projectUPlayerContext.GamePlayer._0024cWD(wayPointCtrl.WayPointInfo.m_id);
			wayPointCtrl.UpdateInfoView(wayPointInfo);
		}
		foreach (WorldMapWayPointBigController wayPointBigCtrl in m_wayPointBigCtrls)
		{
			WayPointInfo wayPointInfo2 = projectUPlayerContext.GamePlayer._0024cWD(wayPointBigCtrl.WayPointInfo.m_id);
			wayPointBigCtrl.UpdateInfoView(wayPointInfo2);
		}
	}

	public void Tick()
	{
		foreach (WorldMapWayPointBaseController wayPointCtrl in m_wayPointCtrls)
		{
			wayPointCtrl.Tick();
		}
		foreach (WorldMapWayPointBigController wayPointBigCtrl in m_wayPointBigCtrls)
		{
			wayPointBigCtrl.Tick();
		}
	}

	private void InitRoadPointList()
	{
		m_wayPointCtrls.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (WorldMapWayPointDes item in m_wayPointDesc)
		{
			WayPointInfo wayPointInfo = projectUPlayerContext.GamePlayer._0024cWD(item.m_id);
			if (wayPointInfo == null)
			{
				Debug.LogError("in InitRoadPointList,  wayPointInfo is null, wayPoint Id is  ", item.m_id);
				continue;
			}
			WorldMapWayPointBaseController worldMapWayPointBaseController = WorldMapWayPointBaseController.CreateWayPoint(wayPointInfo, item, this);
			if ((bool)worldMapWayPointBaseController)
			{
				m_wayPointCtrls.Add(worldMapWayPointBaseController);
			}
		}
		foreach (WorldMapWayPointRelateDesc item2 in m_wayPointRelateDesc)
		{
			WayPointInfo wayPointInfo2 = projectUPlayerContext.GamePlayer._0024cWD(item2.WayPointId);
			if (wayPointInfo2 == null)
			{
				Debug.LogError("in InitRoadPointList,  relate wayPointInfo is null, wayPoint Id is  ", item2.m_id);
			}
			else
			{
				WorldMapWayPointBigController worldMapWayPointBigController = GameObjectUtility.AddControllerToGameObject<WorldMapWayPointBigController>(item2.gameObject);
				worldMapWayPointBigController.m_relateDesc = item2;
				worldMapWayPointBigController.Initialize(wayPointInfo2, this);
				m_wayPointBigCtrls.Add(worldMapWayPointBigController);
			}
		}
	}

	private void InitWayPointDescList()
	{
		m_wayPointDesc.Clear();
		foreach (KeyValuePair<int, ConfigDataWayPointInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointInfo())
		{
			ConfigDataWayPointInfo value = item.Value;
			if (value != null && m_chapterInfo.ID == value.Chapter && !string.IsNullOrEmpty(value.WayPointRes))
			{
				Transform transform = base.transform.Find(value.WayPointRes);
				if ((bool)transform)
				{
					WorldMapWayPointDes orAddComponent = transform.gameObject.GetOrAddComponent<WorldMapWayPointDes>();
					orAddComponent.Initlize(value.ID);
					m_wayPointDesc.Add(orAddComponent);
				}
				else
				{
					Debug.LogError("conf.WayPointRes is ......  ", value.WayPointRes, "   wayPoint id ", value.ID);
				}
			}
		}
		m_wayPointRelateDesc = m_desCtrl.GetComponentsInChildren<WorldMapWayPointRelateDesc>().ToList();
	}

	public WorldMapWayPointRelateDesc GetRelateDescById(int _1)
	{
		return m_wayPointRelateDesc.Find((WorldMapWayPointRelateDesc worldMapWayPointRelateDesc) => worldMapWayPointRelateDesc.WayPointId == _1);
	}

	public void ShowOrHidePositionText(bool _1)
	{
		foreach (WorldMapWayPointBaseController wayPointCtrl in m_wayPointCtrls)
		{
			wayPointCtrl.ShowOrHidePositionText(_1);
		}
		foreach (WorldMapWayPointBigController wayPointBigCtrl in m_wayPointBigCtrls)
		{
			wayPointBigCtrl.ShowOrHidePositionText(_1);
		}
	}
}
