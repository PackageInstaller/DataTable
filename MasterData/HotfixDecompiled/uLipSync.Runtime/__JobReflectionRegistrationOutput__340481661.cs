[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__340481661
{
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobExtensions.EarlyJobInit<LipSyncJob>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(LipSyncJob));
		}
		try
		{
			IJobExtensions.EarlyJobInit<TextureCreator.CreateBakedDataWaveTextureJob>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(TextureCreator.CreateBakedDataWaveTextureJob));
		}
		try
		{
			IJobExtensions.EarlyJobInit<TextureCreator.CreateMfccTextureJob>();
		}
		catch (Exception ex3)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(TextureCreator.CreateMfccTextureJob));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
