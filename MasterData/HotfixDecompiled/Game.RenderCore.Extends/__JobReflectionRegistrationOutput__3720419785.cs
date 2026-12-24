[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__3720419785
{
	public static void CreateJobReflectionData()
	{
		try
		{
			switch (0)
			{
			}
			IJobExtensions.EarlyJobInit<ClosestBoundsJob>();
		}
		catch (Exception ex)
		{
			switch (0)
			{
			}
			EarlyInitHelpers.JobReflectionDataCreationFailed((Exception)(ex), (Type)(typeof(ClosestBoundsJob)));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
