namespace UnityEngine.Animations.Rigging
{
	public class BendCorrectionConstraintJobBinder<T> : AnimationJobBinder<BendCorrectionConstraintJob, T> where T : struct, IAnimationJobData, IBendCorrectionConstraintData
	{
		private const float k_SoftRangeRatio = 0.1f;

		private static readonly string[] k_PushProperties = new string[4] { ".m_Push1Positive", ".m_Push1Negative", ".m_Push2Positive", ".m_Push2Negative" };

		public override BendCorrectionConstraintJob Create(Animator animator, ref T data, Component component)
		{
			Vector3 normalized = data.boneAxis.normalized;
			Vector3 vector = new Vector3(normalized.z, normalized.x, normalized.y);
			float num = Mathf.Max(data.maxAngle, 1f);
			BendCorrectionConstraintJob result = new BendCorrectionConstraintJob
			{
				source = ReadOnlyTransformHandle.Bind(animator, data.source),
				sourceInverseBindRotation = Quaternion.Inverse(data.source.localRotation),
				boneAxis = normalized,
				bendAxis1 = vector,
				bendAxis2 = Vector3.Cross(normalized, vector),
				maxAngle = num,
				softRange = Mathf.Min(num * 0.1f, 180f - num),
				bendFollow = Mathf.Clamp01(data.bendFollow),
				twistFollow = data.twistFollow
			};
			BendCorrectionTargetArray targets = data.targets;
			int count = targets.Count;
			result.targets = new NativeArray<ReadWriteTransformHandle>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.targetWeights = new NativeArray<FloatProperty>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.targetPushes = new NativeArray<FloatProperty>(count * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.targetPushDirections = new NativeArray<Vector3>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.targetBindPositions = new NativeArray<Vector3>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			result.targetBindRotations = new NativeArray<Quaternion>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < count; i++)
			{
				Transform transform = targets[i].transform;
				string text = data.targetsProperty + ".m_Item" + i;
				result.targets[i] = ReadWriteTransformHandle.Bind(animator, transform);
				result.targetWeights[i] = FloatProperty.Bind(animator, component, text + ".m_Weight");
				for (int j = 0; j < 4; j++)
				{
					result.targetPushes[i * 4 + j] = FloatProperty.Bind(animator, component, text + k_PushProperties[j]);
				}
				result.targetPushDirections[i] = BendCorrectionUtils.PushDirection(transform.localPosition);
				result.targetBindPositions[i] = transform.localPosition;
				result.targetBindRotations[i] = transform.localRotation;
			}
			return result;
		}

		public override void Destroy(BendCorrectionConstraintJob job)
		{
			job.targets.Dispose();
			job.targetWeights.Dispose();
			job.targetPushes.Dispose();
			job.targetPushDirections.Dispose();
			job.targetBindPositions.Dispose();
			job.targetBindRotations.Dispose();
		}
	}
}
