using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionDialogAfter : WorldMapStepActionBase
{
	public WorldMapStepActionDialogAfter()
	{
		m_setp = HappeningStep.DialogAfter;
	}

	protected override void OnStart()
	{
		DialogUITask.StartDialogUITask(GetClassParam<ConfigDataDialogueInfo>("DialogInfo").ID, DialogCallType.Normal, DialogEnd, p4: true);
		if (CanShowMaze())
		{
			WorldMapUITask.Instance.ShowOrHideMazeUI(p1: false);
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.WorldMapStepDialogAfterStart);
	}

	protected void DialogEnd(int p1)
	{
		if (HappeningManager.IsOncePerformanceEnable())
		{
			HappeningManager.SetDialogOrSceneIsPlayed(GetClassParam<ConfigDataDialogueInfo>("DialogInfo").ID, BossPerformanceEnum.After_Dialog);
		}
		if (Singleton<HappeningManager>.HasInstance)
		{
			if (CanShowMaze())
			{
				WorldMapUITask.Instance.ShowOrHideMazeUI(p1: true);
			}
			if (WorldMapTask.IsActive && m_happeningManager.Happening.ActionBase.Count == 0 && WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == Task.TaskState.Running)
			{
				CommonUtility.FireWorldMapEnterEnd();
			}
			m_happeningManager.NextHappeningStep();
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMapStepDialogAfterEnd);
			End();
		}
	}

	protected bool CanShowMaze()
	{
		if (WorldMapUtil.GetCurMapInfo() == null || WorldMapUITask.Instance == null)
		{
			return false;
		}
		if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_Maze || WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_Maze2)
		{
			return true;
		}
		return false;
	}
}
