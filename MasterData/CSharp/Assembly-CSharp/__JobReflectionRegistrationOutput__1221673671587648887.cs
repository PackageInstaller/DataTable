using System;
using AzurEngine.Streaming.BRG.FillAll.Jobs;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Simulate.Boid;
using Lens.Simulate.Flock;
using SamDriver.Decal;
using Unity.Jobs;
using UnityEngine;

[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__1221673671587648887
{
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobParallelForExtensions.EarlyJobInit<MeshProjection.TrimTriangleParallelJob>();
			IJobParallelForExtensions.EarlyJobInit<Lens.Simulate.Flock.AnimJob>();
			IJobParallelForExtensions.EarlyJobInit<Lens.Simulate.Boid.AnimJob>();
			IJobParallelForExtensions.EarlyJobInit<EntityManager.UpdateStateConditions>();
			IJobParallelForBatchExtensions.EarlyJobInit<VisibleSubRendererCalcJob<WithObj>>();
			IJobParallelForBatchExtensions.EarlyJobInit<VisibleSubRendererCalcJob<WithShadow>>();
			IJobParallelForDeferExtensions.EarlyJobInit<BatchDrawCommandJob<DebugNone>>();
			IJobParallelForDeferExtensions.EarlyJobInit<BatchDrawCommandJob<DebugFull>>();
		}
		catch (Exception ex)
		{
			EarlyInitHelpers.JobReflectionDataCreationFailed(ex);
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	public static void EarlyInit()
	{
		CreateJobReflectionData();
	}
}
