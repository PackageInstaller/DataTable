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
			int num = m_playerContext.GamePlayer._0024MYd();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static WorldMapCloudGroupController CreateCloudGroupCtrl(GameObject _1, WorldMapTaskBase _1)
	{
		WorldMapCloudGroupController worldMapCloudGroupController = GameObjectUtility.AddControllerToGameObject<WorldMapCloudGroupController>(_1);
		worldMapCloudGroupController.Initialize(_1);
		worldMapCloudGroupController.SetActiveSafely(_1: true);
		return worldMapCloudGroupController;
	}

	private void Initialize(WorldMapTaskBase _1)
	{
		m_mapTask = _1;
		m_cloudCtrls.Clear();
		WorldMapCloudDes[] componentsInChildren = gameObject.GetComponentsInChildren<WorldMapCloudDes>(includeInactive: true);
		if (componentsInChildren != null)
		{
			WorldMapCloudDes[] array = componentsInChildren;
			foreach (WorldMapCloudDes worldMapCloudDes in array)
			{
				WorldMapCloudController item = CreateCloudByDes(worldMapCloudDes, CurMapInfo.Type);
				m_cloudCtrls.Add(item);
			}
		}
	}

	private WorldMapCloudController CreateCloudByDes(WorldMapCloudDes _1, WorldMapType _1)
	{
		if (_1 == WorldMapType.WorldMapType_Maze || _1 == WorldMapType.WorldMapType_Maze2)
		{
			return WorldMapMazeCloudController.CreateMazeCloud(_1);
		}
		return WorldMapCloudController.CreateCloud(_1);
	}

	public void UpdateCloudGroup()
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			cloudCtrl.UpdateCloudState();
		}
	}

	public WorldMapCloudController GetMapCtrlByChapterId(int _1)
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			if (cloudCtrl.ChapterId == _1)
			{
				return cloudCtrl;
			}
		}
		return null;
	}

	public void SetCloudActive(int _1, bool _1)
	{
		foreach (WorldMapCloudController cloudCtrl in m_cloudCtrls)
		{
			if (cloudCtrl.ChapterId == _1)
			{
				cloudCtrl.SetCloundActive(_1);
			}
		}
	}

	public void ShowChapterCloud(int _1, Action _1)
	{
		List<WorldMapCloudController> list = new List<WorldMapCloudController>();
		WorldMapCloudController mapCtrlByChapterId = GetMapCtrlByChapterId(_1);
		if (mapCtrlByChapterId != null)
		{
			list.Add(mapCtrlByChapterId);
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		PlayCloudAni(list, configDataWayPointChapterInfo, _1);
	}

	public void ShowMazeCloudAni(Action _1 = null)
	{
		List<WorldMapCloudController> _2 = new List<WorldMapCloudController>();
		int _3 = 0;
		GetCloudCtrlAndChapter(ref _2, ref _3);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_3);
		PlayCloudAni(_2, configDataWayPointChapterInfo, _1);
	}

	private void PlayCloudAni(List<WorldMapCloudController> _1, ConfigDataWayPointChapterInfo _1, Action _1 = null)
	{
		if (_1.Count == 0)
		{
			Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
			if (_1 != null)
			{
				_1();
			}
		}
		else if (_1 != null)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
			m_mapTask.SetCameraToScenario(_1.LookAtWayPoint, () =>
			{
				SetCloundCtrlAni(_1);
				Singleton<TimerManager>.Instance.Start(2f, () =>
				{
					m_mapTask.ResetCamera(_1);
					LockUITask.HideLockUI();
				});
				Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
			});
		}
		else
		{
			if (_1 != null)
			{
				_1();
			}
			SetCloundCtrlAni(_1);
			Singleton<HappeningManager>.Instance.MapVarContent.ClearChapterState();
		}
	}

	private void GetCloudCtrlAndChapter(ref List<WorldMapCloudController> _1, ref int _1)
	{
		List<WayPointChapterState> allWayPointChapterState = Singleton<HappeningManager>.Instance.MapVarContent.GetAllWayPointChapterState();
		_1.Clear();
		foreach (WayPointChapterState item in allWayPointChapterState)
		{
			if (CurMapInfo.ChapterId2Info.ContainsKey(item.m_chapterId))
			{
				WorldMapCloudController mapCtrlByChapterId = GetMapCtrlByChapterId(item.m_chapterId);
				if (mapCtrlByChapterId != null)
				{
					_1.Add(mapCtrlByChapterId);
				}
				if (item.m_state == WorldChapterState.Completed || item.m_state == WorldChapterState.Unlock)
				{
					_1 = item.m_chapterId;
				}
			}
		}
	}

	private void SetCloundCtrlAni(List<WorldMapCloudController> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (WorldMapCloudController item in _1)
		{
			item.ShowAni();
		}
	}
}
