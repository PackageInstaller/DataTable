namespace UnityEngine.Animations.Rigging
{
	[BurstCompile]
	public struct PoseDriverConstraintJob : IWeightedAnimationJob, IAnimationJob
	{
		public ReadOnlyTransformHandle source;

		public NativeArray<ReadWriteTransformHandle> targets;

		public NativeArray<PropertyStreamHandle> targetWeights;

		public NativeArray<float> weightBuffer;

		public PoseDriverSolver solver;

		public FloatProperty jobWeight { get; set; }

		public void ProcessRootMotion(AnimationStream stream)
		{
		}

		public void ProcessAnimation(AnimationStream stream)
		{
			float num = jobWeight.Get(stream);
			if (num > 0f && solver.isCreated)
			{
				AnimationStreamHandleUtility.ReadFloats(stream, targetWeights, weightBuffer);
				solver.Evaluate(source.GetLocalRotation(stream));
				for (int i = 0; i < targets.Length; i++)
				{
					ReadWriteTransformHandle readWriteTransformHandle = targets[i];
					float num2 = num * Mathf.Clamp01(weightBuffer[i]);
					if (num2 > 0f)
					{
						solver.Apply(i, num2, out var position, out var rotation, out var scale);
						readWriteTransformHandle.SetLocalTRS(stream, position, rotation, scale);
					}
					else
					{
						AnimationRuntimeUtils.PassThrough(stream, readWriteTransformHandle);
					}
					targets[i] = readWriteTransformHandle;
				}
			}
			else
			{
				for (int j = 0; j < targets.Length; j++)
				{
					AnimationRuntimeUtils.PassThrough(stream, targets[j]);
				}
			}
		}
	}
}
