[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__3310073683
{
	public static void CreateJobReflectionData()
	{
		try
		{
			switch (0)
			{
			default:
				IJobExtensions.EarlyJobInit<StaticInstanceManager.CullJob>();
				break;
			}
		}
		catch (Exception ex)
		{
			switch (0)
			{
			default:
				EarlyInitHelpers.JobReflectionDataCreationFailed((Exception)(ex), (Type)(typeof(StaticInstanceManager.CullJob)));
				break;
			}
		}
		try
		{
			switch (0)
			{
			}
			IJobExtensions.EarlyJobInit<SoftwareOcclusionJob>();
		}
		catch (Exception ex2)
		{
			switch (0)
			{
			}
			EarlyInitHelpers.JobReflectionDataCreationFailed((Exception)(ex2), (Type)(typeof(SoftwareOcclusionJob)));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
