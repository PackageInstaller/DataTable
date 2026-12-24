namespace StoryFlowSequencer
{
	public readonly struct StoryFlowRootMotionDelta
	{
		public readonly bool isValid;

		public readonly bool hasPosition;

		public readonly Vector3 deltaPosition;

		public readonly bool hasRotation;

		public readonly Quaternion deltaRotation;

		public readonly StoryFlowTransformSourceInfo sourceInfo;

		public unsafe StoryFlowRootMotionDelta(bool hasPosition, Vector3 deltaPosition, bool hasRotation, Quaternion deltaRotation, StoryFlowTransformSourceInfo sourceInfo)
		{
			int num = 0;
			ref StoryFlowRootMotionDelta reference3 = default;
			ref StoryFlowRootMotionDelta reference = default;
			Quaternion quaternion = default;
			while (true)
			{
				ref StoryFlowRootMotionDelta reference2;
				Quaternion quaternion2;
				switch (num)
				{
				case 1:
					reference2 = ref reference3;
					quaternion2 = Quaternion.identity;
					goto IL_006f;
				case 3:
					reference2 = ref reference3;
					quaternion2 = ((Quaternion*)((nint)(&deltaRotation)))->normalized;
					goto IL_006f;
				case 2:
					{
						reference.deltaRotation = quaternion;
						this.sourceInfo = sourceInfo;
						isValid = hasPosition | hasRotation;
						return;
					}
					IL_006f:
					quaternion = quaternion2;
					reference = ref reference2;
					num = 2;
					continue;
				}
				this.hasPosition = hasPosition;
				this.deltaPosition = deltaPosition;
				this.hasRotation = hasRotation;
				if (!hasRotation)
				{
					reference3 = ref this;
					num = 1;
				}
				else
				{
					reference3 = ref this;
					num = 3;
				}
			}
		}

		public static StoryFlowRootMotionDelta Identity(StoryFlowTransformSourceInfo sourceInfo)
		{
			return new StoryFlowRootMotionDelta((byte)ExprUtility.Multiply((-1691519837), (0)) != 0, default, (byte)(0) != 0, Quaternion.identity, sourceInfo);
		}
	}
}
