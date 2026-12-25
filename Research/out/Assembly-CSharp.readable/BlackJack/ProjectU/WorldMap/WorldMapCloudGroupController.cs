using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapCloudGroupController : PrefabControllerBase
{
	private List<WorldMapCloudController> m_cloudCtrls = new List<WorldMapCloudController>();

	private WorldMapTaskBase m_mapTask;

	protected ConfigDataWorldMapInfo CurMapInfo
	{
		get
		{
			int p = m_playerContext.GamePlayer._0024mED();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapCloudGroupController CreateCloudGroupCtrl(GameObject p1, WorldMapTaskBase p2)
	{
		WorldMapCloudGroupController worldMapCloudGroupController = GameObjectUtility.AddControllerToGameObject<WorldMapCloudGroupController>(p1);
		worldMapCloudGroupController.Initialize(p2);
		worldMapCloudGroupController.SetActiveSafely(p2: true);
		return worldMapCloudGroupController;
	}

	private void Initialize(WorldMapTaskBase p1)
	{
		m_mapTask = p1;
		m_cloudCtrls.Clear();
		WorldMapCloudDes[] componentsInChildren = gameObject.GetComponentsInChildren<WorldMapCloudDes>(includeInactive: true);
		if (componentsInChildren != null)
		{
			WorldMapCloudDes[] array = componentsInChildren;
			foreach (WorldMapCloudDes p2 in array)
			{
				WorldMapCloudController item = CreateCloudByDes(p2, CurMapInfo.Type);
				m_cloudCtrls.Add(item);
			}
		}
	}

	private WorldMapCloudController CreateCloudByDes(WorldMapCloudDes p1, WorldMapType p2)
	{
		if (p2 == WorldMapType.WorldMapType_Maze || p2 == WorldMapType.WorldMapType_Maze2)
		{
			return WorldMapMazeCloudController.CreateMazeCloud(p1);
		}
		return WorldMapCloudController.CreateCloud(p1);
	}

	public void UpdateCloudGroup()
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			cloudCtrl.UpdateCloudState();
		}
	}

	public WorldMapCloudController GetMapCtrlByChapterId(int p1)
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			if (cloudCtrl.ChapterId == p1)
			{
				return cloudCtrl;
			}
		}
		return null;
	}

	public void SetCloudActive(int p1, bool p2)
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			if (cloudCtrl.ChapterId == p1)
			{
				cloudCtrl.SetCloundActive(p2);
			}
		}
	}

	public void ShowChapterCloud(int p1, Action p2)
	{
		List<WorldMapCloudController> list = new List<WorldMapCloudController>();
		WorldMapCloudController mapCtrlByChapterId = GetMapCtrlByChapterId(p1);
		if (mapCtrlByChapterId != null)
		{
			list.Add(mapCtrlByChapterId);
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1);
		PlayCloudAni(list, configDataWayPointChapterInfo, p2);
	}

	public void ShowMazeCloudAni(Action p1 = null)
	{
		List<WorldMapCloudController> p2 = new List<WorldMapCloudController>();
		int p3 = 0;
		GetCloudCtrlAndChapter(ref p2, ref p3);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p3);
		PlayCloudAni(p2, configDataWayPointChapterInfo, p1);
	}

	private void PlayCloudAni(List<WorldMapCloudController> p1, ConfigDataWayPointChapterInfo p2, Action p3 = null)
	{
		if (p1.Count == 0)
		{
			Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
			if (p3 != null)
			{
				p3();
			}
		}
		else if (p2 != null)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
			m_mapTask.SetCameraToScenario(p2.LookAtWayPoint, () =>
			{
				SetCloundCtrlAni(p1);
				Singleton<TimerManager>.Instance.Start(2f, () =>
				{
					m_mapTask.ResetCamera(p3);
					LockUITask.HideLockUI();
				});
				Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
			});
		}
		else
		{
			if (p3 != null)
			{
				p3();
			}
			SetCloundCtrlAni(p1);
			Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
		}
	}

	private void GetCloudCtrlAndChapter(ref List<WorldMapCloudController> p1, ref int p2)
	{
		List<WayPointChapterState> allWayPointChapterState = Singleton<HappeningManager>.Instance.MapVarContent.GetAllWayPointChapterState();
		p1.Clear();
		foreach (WayPointChapterState item in allWayPointChapterState)
		{
			if (CurMapInfo.ChapterId2Info.ContainsKey(item.m_chapterId))
			{
				WorldMapCloudController mapCtrlByChapterId = GetMapCtrlByChapterId(item.m_chapterId);
				if (mapCtrlByChapterId != null)
				{
					p1.Add(mapCtrlByChapterId);
				}
				if (item.m_state == WorldChapterState.Completed || item.m_state == WorldChapterState.Unlock)
				{
					p2 = item.m_chapterId;
				}
			}
		}
	}

	private void SetCloundCtrlAni(List<WorldMapCloudController> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (WorldMapCloudController item in p1)
		{
			item.ShowAni();
		}
	}
}
