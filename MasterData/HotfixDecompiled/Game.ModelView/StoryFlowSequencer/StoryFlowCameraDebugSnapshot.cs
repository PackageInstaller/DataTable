namespace StoryFlowSequencer
{
	public readonly struct StoryFlowCameraDebugSnapshot
	{
		public readonly string brainName;

		public readonly string mainCameraName;

		public readonly string brainResolutionSource;

		public readonly int managedVirtualCameraCount;

		public readonly int activeVirtualCameraCount;

		public readonly bool hasTimelineCameraOverride;

		public readonly bool jumpTransitionActive;

		public readonly float jumpTransitionNormalizedTime;

		public readonly StoryFlowCameraSubmissionDebugSnapshot lastSubmission;

		public readonly StoryFlowTransitionPipelineDebugSnapshot jumpTransitionRoute;

		public readonly StoryFlowCameraResolvedFrameDebugSnapshot resolvedFrame;

		public readonly StoryFlowCameraJumpTransitionDebugSnapshot jumpTransition;

		public readonly StoryFlowManagedCameraDebugSnapshot[] managedCameras;

		public readonly string[] ownerNames;

		private static readonly StoryFlowManagedCameraDebugSnapshot[] EmptyManagedCameras = new StoryFlowManagedCameraDebugSnapshot[0];

		private static readonly string[] EmptyOwnerNames = new string[ExprUtility.Multiply((-1691519837), (0))];

		public StoryFlowCameraDebugSnapshot(string brainName, string mainCameraName, string brainResolutionSource, int managedVirtualCameraCount, int activeVirtualCameraCount, bool hasTimelineCameraOverride, bool jumpTransitionActive, float jumpTransitionNormalizedTime, StoryFlowCameraSubmissionDebugSnapshot lastSubmission, StoryFlowTransitionPipelineDebugSnapshot jumpTransitionRoute, StoryFlowCameraResolvedFrameDebugSnapshot resolvedFrame, StoryFlowCameraJumpTransitionDebugSnapshot jumpTransition, StoryFlowManagedCameraDebugSnapshot[] managedCameras, string[] ownerNames)
		{
			int num = 0;
			ref StoryFlowCameraDebugSnapshot reference3 = default;
			StoryFlowManagedCameraDebugSnapshot[] array3 = default;
			string[] array = default;
			ref StoryFlowCameraDebugSnapshot reference = default;
			while (true)
			{
				ref StoryFlowCameraDebugSnapshot reference4;
				string[] array4;
				ref StoryFlowCameraDebugSnapshot reference2;
				StoryFlowManagedCameraDebugSnapshot[] array2;
				switch (num)
				{
				case 2:
					reference3.managedCameras = array3;
					reference4 = ref this;
					array4 = ownerNames;
					if (array4 == null)
					{
						array = array4;
						reference = ref reference4;
						num = 4;
						break;
					}
					goto IL_00f1;
				case 4:
					reference4 = ref reference;
					array4 = EmptyOwnerNames;
					goto IL_00f1;
				default:
					this.brainName = brainName;
					this.mainCameraName = mainCameraName;
					this.brainResolutionSource = brainResolutionSource;
					this.managedVirtualCameraCount = managedVirtualCameraCount;
					this.activeVirtualCameraCount = activeVirtualCameraCount;
					this.hasTimelineCameraOverride = hasTimelineCameraOverride;
					this.jumpTransitionActive = jumpTransitionActive;
					this.jumpTransitionNormalizedTime = Mathf.Clamp01((jumpTransitionNormalizedTime));
					this.lastSubmission = lastSubmission;
					this.jumpTransitionRoute = jumpTransitionRoute;
					this.resolvedFrame = resolvedFrame;
					this.jumpTransition = jumpTransition;
					reference2 = ref this;
					array2 = managedCameras;
					if (array2 == null)
					{
						array3 = array2;
						reference3 = ref reference2;
						num = 1;
						break;
					}
					goto IL_00d6;
				case 1:
					reference2 = ref reference3;
					array2 = EmptyManagedCameras;
					goto IL_00d6;
				case 3:
					{
						reference.ownerNames = array;
						return;
					}
					IL_00f1:
					array = array4;
					reference = ref reference4;
					num = 3;
					break;
					IL_00d6:
					array3 = array2;
					reference3 = ref reference2;
					num = 2;
					break;
				}
			}
		}
	}
}
