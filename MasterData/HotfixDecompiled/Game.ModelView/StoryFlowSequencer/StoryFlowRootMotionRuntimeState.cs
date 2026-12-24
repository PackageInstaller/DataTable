namespace StoryFlowSequencer
{
	internal sealed class StoryFlowRootMotionRuntimeState
	{
		public readonly Vector3 originPosition;

		public readonly Quaternion originRotation;

		public bool hasAnchorSample { get; private set; }

		public StoryFlowRootMotionSample anchorSample { get; private set; }

		public bool hasPreviousSample { get; private set; }

		public StoryFlowRootMotionSample previousSample { get; private set; }

		public bool hasResolvedState { get; private set; }

		public StoryFlowTransformState resolvedState { get; private set; }

		public StoryFlowRootMotionRuntimeState(Vector3 originPosition, Quaternion originRotation)
		{
			this.originPosition = originPosition;
			this.originRotation = originRotation;
		}

		public void SetAnchorSample(StoryFlowRootMotionSample sample)
		{
			((StoryFlowRootMotionRuntimeState)(this)).anchorSample = (sample);
			((StoryFlowRootMotionRuntimeState)(this)).hasAnchorSample = (((byte)(1))) != 0;
		}

		public StoryFlowTransformState ResolveSample(StoryFlowRootMotionSample sample)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!((StoryFlowRootMotionRuntimeState)(this)).hasResolvedState)
					{
						goto IL_008e;
					}
					num = 0;
					break;
				case 5:
					return ((StoryFlowRootMotionRuntimeState)(this)).resolvedState;
				case 0:
					num = (Mathf.Approximately((((StoryFlowRootMotionRuntimeState)(this)).previousSample.sampleTime), (sample.sampleTime)) ? 5 : 4);
					break;
				case 7:
					return StoryFlowRootMotionSampleResolver.ResolveFromAnchor((originPosition), (originRotation), (((StoryFlowRootMotionRuntimeState)(this)).anchorSample), (sample));
				case 3:
					((StoryFlowRootMotionRuntimeState)(this)).SetAnchorSample((sample));
					goto IL_00d2;
				default:
					if (!((StoryFlowRootMotionRuntimeState)(this)).hasAnchorSample)
					{
						num = 3;
						break;
					}
					goto IL_00d2;
				case 6:
					if (((StoryFlowRootMotionRuntimeState)(this)).hasPreviousSample)
					{
						num = 2;
						break;
					}
					goto IL_008e;
				case 4:
					{
						return StoryFlowRootMotionSampleResolver.ResolveFromPrevious((originPosition), (originRotation), (((StoryFlowRootMotionRuntimeState)(this)).resolvedState), (((StoryFlowRootMotionRuntimeState)(this)).previousSample), (sample));
					}
					IL_008e:
					num = 7;
					break;
					IL_00d2:
					num = 6;
					break;
				}
			}
		}

		public void CommitSample(StoryFlowRootMotionSample sample, StoryFlowTransformState state)
		{
			((StoryFlowRootMotionRuntimeState)(this)).previousSample = (sample);
			((StoryFlowRootMotionRuntimeState)(this)).hasPreviousSample = (((byte)(1))) != 0;
			((StoryFlowRootMotionRuntimeState)(this)).resolvedState = (state);
			((StoryFlowRootMotionRuntimeState)(this)).hasResolvedState = ((state.isValid ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
