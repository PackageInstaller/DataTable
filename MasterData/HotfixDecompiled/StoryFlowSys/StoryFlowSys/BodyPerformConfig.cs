namespace StoryFlowSys
{
	[ExecuteAlways]
	public class BodyPerformConfig
	{
		public PerformConfigMeta bodyPerformConfig;

		public BreathPerformConfig breathPerformConfig;

		public StoryBodyRootMotionData rootMotion;

		public BodyPerformConfig()
		{
			bodyPerformConfig = new PerformConfigMeta();
			breathPerformConfig = new BreathPerformConfig();
		}
	}
}
