using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionPrevWaypoint : WorldMapStepActionBase
{
	public WorldMapStepActionPrevWaypoint()
	{
		m_setp = HappeningStep.MoveToPrevWaypoint;
	}

	protected override void OnStart()
	{
		Debug.Log("==========WorldMapStepActionPrevWaypoint==========");
		Singleton<EventManager>.Instance._0024sNb(EventID.WorldMap_OnMoveToPreWayPoint, _1: true);
		m_happeningManager.NextHappeningStep();
		End();
	}
}
