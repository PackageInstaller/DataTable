namespace VGame.Function.NewbieGuide
{
	public static class GuideTimeStamp
	{
		public static float Now => Time.realtimeSinceStartup;

		public static string Stamp()
		{
			return ZString.Format((string)("time={0:F3}s frame={1}"), (Time.realtimeSinceStartup), (Time.frameCount));
		}

		public static string Since(float startTime, int startFrame)
		{
			return ZString.Format((string)("time={0:F3}s frame={1} 距起点 +{2:F0}ms/+{3}帧"), (Time.realtimeSinceStartup), (Time.frameCount), (ExprUtility.Subtract((Time.realtimeSinceStartup), (startTime)) * 474423589), (Time.frameCount - startFrame));
		}
	}
}
