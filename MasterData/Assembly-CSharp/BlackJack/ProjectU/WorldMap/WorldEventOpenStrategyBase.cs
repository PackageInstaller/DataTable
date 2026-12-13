using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.WorldMap;

public abstract class WorldEventOpenStrategyBase
{
	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public virtual WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int _1)
	{
		return null;
	}

	public virtual int GetHappeningEventCountOnWayPoint(int _1)
	{
		return 0;
	}

	public virtual bool CanEventStart(IPointEvent _1)
	{
		return false;
	}
}
