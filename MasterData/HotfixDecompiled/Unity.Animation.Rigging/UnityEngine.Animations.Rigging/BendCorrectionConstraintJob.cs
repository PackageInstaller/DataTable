namespace UnityEngine.Animations.Rigging
{
	[BurstCompile]
	public struct BendCorrectionConstraintJob : IWeightedAnimationJob, IAnimationJob
	{
		public const int k_PushCount = 4;

		public ReadOnlyTransformHandle source;

		public Quaternion sourceInverseBindRotation;

		public Vector3 boneAxis;

		public Vector3 bendAxis1;

		public Vector3 bendAxis2;

		public float maxAngle;

		public float softRange;

		public float bendFollow;

		public bool twistFollow;

		public NativeArray<ReadWriteTransformHandle> targets;

		public NativeArray<FloatProperty> targetWeights;

		public NativeArray<FloatProperty> targetPushes;

		public NativeArray<Vector3> targetPushDirections;

		public NativeArray<Vector3> targetBindPositions;

		public NativeArray<Quaternion> targetBindRotations;

		public FloatProperty jobWeight { get; set; }

		public void ProcessRootMotion(AnimationStream stream)
		{
		}

		public void ProcessAnimation(AnimationStream stream)
		{
			float num = jobWeight.Get(stream);
			if (num > 0f)
			{
				float angle = BendCorrectionUtils.ExtractBend(sourceInverseBindRotation * source.GetLocalRotation(stream), boneAxis, out var bendAxis, out var twistAngle);
				angle = BendCorrectionUtils.SoftLimit(angle, maxAngle, softRange);
				float num2 = (twistFollow ? 0f : (0f - twistAngle));
				Vector3 lhs = BendCorrectionUtils.AxisAngle(boneAxis, 0f - num2) * bendAxis;
				float num3 = Vector3.Dot(lhs, bendAxis1) * angle / maxAngle;
				float num4 = Vector3.Dot(lhs, bendAxis2) * angle / maxAngle;
				float num5 = (bendFollow - 1f) * angle;
				for (int i = 0; i < targets.Length; i++)
				{
					ReadWriteTransformHandle readWriteTransformHandle = targets[i];
					float num6 = num * Mathf.Clamp01(targetWeights[i].Get(stream));
					if (num6 > 0f)
					{
						int num7 = i * 4;
						float num8 = targetPushes[num7].Get(stream) * Mathf.Max(num3, 0f) + targetPushes[num7 + 1].Get(stream) * Mathf.Max(0f - num3, 0f) + targetPushes[num7 + 2].Get(stream) * Mathf.Max(num4, 0f) + targetPushes[num7 + 3].Get(stream) * Mathf.Max(0f - num4, 0f);
						Quaternion quaternion = BendCorrectionUtils.AxisAngle(bendAxis, num5 * num6) * BendCorrectionUtils.AxisAngle(boneAxis, num2 * num6);
						Vector3 vector = quaternion * targetBindPositions[i];
						Vector3 vector2 = quaternion * targetPushDirections[i];
						readWriteTransformHandle.SetLocalPosition(stream, vector + vector2 * (num8 * num6));
						readWriteTransformHandle.SetLocalRotation(stream, quaternion * targetBindRotations[i]);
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
