using System;
using CSnap.Client.Job;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

[Unity.Jobs.DOTSCompilerGenerated]
internal class __JobReflectionRegistrationOutput__17679008770249323731
{
	public static void CreateJobReflectionData()
	{
		try
		{
			IJobExtensions.EarlyJobInit<DictionaryPerformanceTest.DictionaryTestJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<BulletEndPosUpdateSystem.InternalJob>();
			IJobParallelForExtensions.EarlyJobInit<BulletSpeedUpdateSystem.InternalJob>();
			IJobParallelForTransformExtensions.EarlyJobInit<TeamNodeInitSystem.InternalJob>();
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
