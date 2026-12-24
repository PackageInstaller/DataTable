namespace MagicLightProbes
{
	[Unity.Jobs.DOTSCompilerGenerated]
	internal class __JobReflectionRegistrationOutput__140018645
	{
		public static void CreateJobReflectionData()
		{
			try
			{
				IJobParallelForExtensions.EarlyJobInit<RaycastCommandMultihit.GatherHitsAndCreateNewCommands>();
			}
			catch (Exception ex)
			{
				EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(RaycastCommandMultihit.GatherHitsAndCreateNewCommands));
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		public static void EarlyInit()
		{
			CreateJobReflectionData();
		}
	}
}
