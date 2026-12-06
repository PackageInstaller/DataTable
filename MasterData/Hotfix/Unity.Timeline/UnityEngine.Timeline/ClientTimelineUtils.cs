namespace UnityEngine.Timeline;

public class ClientTimelineUtils
{
	public static int TimeToFrame(double time, double fps)
	{
		return TimeUtility.ToFrames(time, fps);
	}
}
