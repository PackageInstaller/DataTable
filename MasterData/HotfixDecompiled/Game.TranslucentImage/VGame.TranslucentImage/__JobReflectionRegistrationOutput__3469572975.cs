namespace VGame.TranslucentImage
{
	[Unity.Jobs.DOTSCompilerGenerated]
	internal class __JobReflectionRegistrationOutput__3469572975
	{
		public static void CreateJobReflectionData()
		{
			try
			{
				IJobExtensions.EarlyJobInit<ActiveRegionMergeJob>();
			}
			catch (Exception ex)
			{
				EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(ActiveRegionMergeJob));
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		public static void EarlyInit()
		{
			CreateJobReflectionData();
		}
	}
}
