namespace FrameSync.Utils
{
	public class FrameSyncTime
	{
		public static DateTime DateTimeAppStart = new DateTime(1970, 1, 1, 8, 0, 0);

		public static float GetTimeSinceStartup()
		{
			return (float)DateTime.Now.ToLocalTime().Subtract(DateTimeAppStart).TotalSeconds;
		}
	}
}
