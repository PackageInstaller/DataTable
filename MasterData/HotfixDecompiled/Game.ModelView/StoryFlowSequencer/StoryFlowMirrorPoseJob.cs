namespace StoryFlowSequencer
{
	[BurstCompile(FloatMode = FloatMode.Strict)]
	public struct StoryFlowMirrorPoseJob : IAnimationJob
	{
		public NativeArray<TransformStreamHandle> sourceBones;

		public NativeArray<TransformStreamHandle> targetBones;

		public TransformStreamHandle rootBone;

		public NativeArray<int> targetWriteOrder;

		public Quaternion boneBasisCorrection;

		public bool mirrorEnabled;

		public NativeArray<Quaternion> rotationBuffer;

		public NativeArray<Vector3> positionBuffer;

		public void ProcessAnimation(AnimationStream stream)
		{
			int safeEntryCount = GetSafeEntryCount();
			if (!mirrorEnabled || safeEntryCount == 0 || !rootBone.IsValid(stream))
			{
				return;
			}
			rootBone.GetGlobalTR(stream, out var position, out var rotation);
			Quaternion quaternion = Quaternion.Inverse(rotation);
			for (int i = 0; i < safeEntryCount; i++)
			{
				TransformStreamHandle value = sourceBones[i];
				value.GetGlobalTR(stream, out var position2, out var rotation2);
				sourceBones[i] = value;
				positionBuffer[i] = position2;
				rotationBuffer[i] = rotation2;
			}
			for (int j = 0; j < safeEntryCount; j++)
			{
				Vector3 position3 = quaternion * (positionBuffer[j] - position);
				Quaternion rotation3 = quaternion * rotationBuffer[j];
				positionBuffer[j] = rotation * StoryFlowMirrorPoseUtility.MirrorPosition(position3) + position;
				rotationBuffer[j] = rotation * StoryFlowMirrorPoseUtility.MirrorRotation(rotation3, boneBasisCorrection);
			}
			for (int k = 0; k < safeEntryCount; k++)
			{
				int num = targetWriteOrder[k];
				if (num >= 0 && num < safeEntryCount)
				{
					TransformStreamHandle value2 = targetBones[num];
					value2.SetGlobalTR(stream, positionBuffer[num], rotationBuffer[num], useMask: false);
					targetBones[num] = value2;
				}
			}
		}

		public void ProcessRootMotion(AnimationStream stream)
		{
		}

		public void DisposeBuffers()
		{
			if (sourceBones.IsCreated)
			{
				sourceBones.Dispose();
			}
			if (targetBones.IsCreated)
			{
				targetBones.Dispose();
			}
			if (rotationBuffer.IsCreated)
			{
				rotationBuffer.Dispose();
			}
			if (positionBuffer.IsCreated)
			{
				positionBuffer.Dispose();
			}
		}

		private int GetSafeEntryCount()
		{
			if (!sourceBones.IsCreated || !targetBones.IsCreated || !targetWriteOrder.IsCreated || !rotationBuffer.IsCreated || !positionBuffer.IsCreated)
			{
				return 0;
			}
			return Mathf.Min(Mathf.Min(Mathf.Min(Mathf.Min(sourceBones.Length, targetBones.Length), targetWriteOrder.Length), rotationBuffer.Length), positionBuffer.Length);
		}
	}
}
