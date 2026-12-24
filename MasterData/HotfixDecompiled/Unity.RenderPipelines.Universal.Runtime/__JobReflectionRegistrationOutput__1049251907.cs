[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__1049251907
{
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobExtensions.EarlyJobInit<DecalCreateDrawCallSystem.DrawCallJob>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex, typeof(DecalCreateDrawCallSystem.DrawCallJob));
		}
		try
		{
			IJobParallelForTransformExtensions.EarlyJobInit<DecalUpdateCachedSystem.UpdateTransformsJob>();
		}
		catch (Exception ex2)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex2, typeof(DecalUpdateCachedSystem.UpdateTransformsJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<AdditionalLightBudgetMeasureJob>();
		}
		catch (Exception ex3)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex3, typeof(AdditionalLightBudgetMeasureJob));
		}
		try
		{
			IJobExtensions.EarlyJobInit<AdditionalLightBudgetJob>();
		}
		catch (Exception ex4)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex4, typeof(AdditionalLightBudgetJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<LightMinMaxZJob>();
		}
		catch (Exception ex5)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex5, typeof(LightMinMaxZJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<ReflectionProbeMinMaxZJob>();
		}
		catch (Exception ex6)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex6, typeof(ReflectionProbeMinMaxZJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<TileRangeExpansionJob>();
		}
		catch (Exception ex7)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex7, typeof(TileRangeExpansionJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<TilingJob>();
		}
		catch (Exception ex8)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex8, typeof(TilingJob));
		}
		try
		{
			IJobForExtensions.EarlyJobInit<ZBinningJob>();
		}
		catch (Exception ex9)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex9, typeof(ZBinningJob));
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
