using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapVarContent
{
	private List<WayPointChapterState> m_chapterStateChange = new List<WayPointChapterState>();

	public int m_campUnLockWayPointId;

	public void Init()
	{
		m_campUnLockWayPointId = 0;
	}

	public void UnInit()
	{
		m_campUnLockWayPointId = 0;
		m_chapterStateChange.Clear();
	}

	public void ClearChapterState()
	{
		m_chapterStateChange.Clear();
	}

	public WayPointChapterState GetChapterStateInfo(int p1)
	{
		foreach (WayPointChapterState item in m_chapterStateChange)
		{
			if (item.m_chapterId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public void OnWayPointChapterStateChange(List<Tuple<int, WorldChapterState, WorldChapterState>> p1)
	{
		if (p1.Count <= 0)
		{
			return;
		}
		m_chapterStateChange.Clear();
		foreach (Tuple<int, WorldChapterState, WorldChapterState> item2 in p1)
		{
			WayPointChapterState item = new WayPointChapterState(item2.Item1, item2.Item2, item2.Item3);
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item2.Item1);
			if (configDataWayPointChapterInfo == null)
			{
				continue;
			}
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
			if (configDataWorldMapInfo != null)
			{
				if (WorldMapUtil.IsWorldMapByType(configDataWorldMapInfo.Type))
				{
					m_chapterStateChange.Clear();
					return;
				}
				m_chapterStateChange.Add(item);
			}
		}
		if (Singleton<HappeningManager>.Instance.Happening.m_step != HappeningStep.MoveToWaypoint && Singleton<HappeningManager>.Instance.Happening.m_step != HappeningStep.DialogAfter)
		{
			if (WorldMapTask.IsActive)
			{
				WorldMapTask.Instance().CheckChapterCloudAni();
			}
			if (XianJianMapTask.IsActive)
			{
				XianJianMapTask.Instance().CheckChapterCloudAni();
			}
			if (BaoQingTianMapTask.IsActive)
			{
				BaoQingTianMapTask.Instance().CheckChapterCloudAni();
			}
		}
	}

	public void PointEventOpen(IPointEvent p1)
	{
		int num = p1._0024coE();
		m_campUnLockWayPointId = ((m_campUnLockWayPointId > num) ? m_campUnLockWayPointId : num);
	}

	public List<WayPointChapterState> GetAllWayPointChapterState()
	{
		return m_chapterStateChange;
	}
}
