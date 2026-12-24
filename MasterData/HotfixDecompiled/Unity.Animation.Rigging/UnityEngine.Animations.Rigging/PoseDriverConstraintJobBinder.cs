namespace UnityEngine.Animations.Rigging
{
	public class PoseDriverConstraintJobBinder<T> : AnimationJobBinder<PoseDriverConstraintJob, T> where T : struct, IAnimationJobData, IPoseDriverConstraintData
	{
		public override PoseDriverConstraintJob Create(Animator animator, ref T data, Component component)
		{
			PoseDriverConstraintJob result = new PoseDriverConstraintJob
			{
				source = ReadOnlyTransformHandle.Bind(animator, data.source)
			};
			WeightedTransformArray targets = data.targets;
			WeightedTransformArrayBinder.BindReadWriteTransforms(animator, component, targets, out result.targets);
			WeightedTransformArrayBinder.BindWeights(animator, component, targets, data.targetsProperty, out result.targetWeights);
			result.weightBuffer = new NativeArray<float>(targets.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			PoseDriverSolver.TryCreate(data.sourceRotations, data.targetTransforms, targets.Count, data.ignoreTwist, data.twistAxis, data.radiusScale, Allocator.Persistent, out result.solver, out var _);
			return result;
		}

		public override void Destroy(PoseDriverConstraintJob job)
		{
			job.targets.Dispose();
			job.targetWeights.Dispose();
			job.weightBuffer.Dispose();
			job.solver.Dispose();
		}
	}
}
