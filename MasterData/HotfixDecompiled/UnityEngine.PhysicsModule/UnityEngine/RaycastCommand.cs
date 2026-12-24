namespace UnityEngine
{
	[NativeHeader("Modules/Physics/BatchCommands/RaycastCommand.h")]
	[NativeHeader("Runtime/Jobs/ScriptBindings/JobsBindingsTypes.h")]
	public struct RaycastCommand
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private PhysicsScene <physicsScene>k__BackingField;

		public QueryParameters queryParameters;

		public Vector3 from { get; set; }

		public Vector3 direction { get; }

		public float distance { get; set; }

		[Obsolete("maxHits property was moved to be a part of RaycastCommand.ScheduleBatch.", false)]
		public int maxHits
		{
			set
			{
			}
		}

		public unsafe static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, int maxHits, JobHandle dependsOn = default(JobHandle))
		{
			if (maxHits < 1)
			{
				Debug.LogWarning("maxHits should be greater than 0.");
				return default;
			}
			if (results.Length < maxHits * commands.Length)
			{
				Debug.LogWarning("The supplied results buffer is too small, there should be at least maxHits space per each command in the batch.");
				return default;
			}
			BatchQueryJob<RaycastCommand, RaycastHit> output = new BatchQueryJob<RaycastCommand, RaycastHit>(commands, results);
			JobsUtility.JobScheduleParameters parameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf(ref output), BatchQueryJobStruct<BatchQueryJob<RaycastCommand, RaycastHit>>.Initialize(), dependsOn, ScheduleMode.Batched);
			return ScheduleRaycastBatch(ref parameters, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(commands), commands.Length, NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(results), results.Length, minCommandsPerJob, maxHits);
		}

		public static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, JobHandle dependsOn = default(JobHandle))
		{
			return ScheduleBatch(commands, results, minCommandsPerJob, 1, dependsOn);
		}

		[FreeFunction("ScheduleRaycastCommandBatch", ThrowsException = true)]
		private unsafe static JobHandle ScheduleRaycastBatch(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, int maxHits)
		{
			ScheduleRaycastBatch_Injected(ref parameters, commands, commandLen, result, resultLen, minCommandsPerJob, maxHits, out var ret);
			return ret;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private unsafe static extern void ScheduleRaycastBatch_Injected(ref JobsUtility.JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, int maxHits, out JobHandle ret);
	}
}
