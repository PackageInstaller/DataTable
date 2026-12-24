[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__2226378708
{
	public static void CreateJobReflectionData()
	{
		try
		{
			switch (0)
			{
			}
			IJobExtensions.EarlyJobInit<UpdatePillarsAlphaJob>();
		}
		catch (Exception ex)
		{
			switch (0)
			{
			}
			EarlyInitHelpers.JobReflectionDataCreationFailed((Exception)(ex), (Type)(typeof(UpdatePillarsAlphaJob)));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
