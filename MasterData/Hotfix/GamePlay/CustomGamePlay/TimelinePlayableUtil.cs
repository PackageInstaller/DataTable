#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public static class TimelinePlayableUtil
{
	public static void PlayTimeline(World world, int timelineId)
	{
		GameFaceDataComponent singletonComponent = world.GetSingletonComponent<GameFaceDataComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.bNeedPlayTimeline = true;
			singletonComponent.TimelineInstanceId = timelineId;
		}
		else
		{
			Log.Error("[TimelinePlayableUtil] GameFaceDataComponent is null");
		}
	}
}
