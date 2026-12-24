namespace StoryFlowSequencer
{
	public static class StoryFlowIKBackendProvider
	{
		public delegate IStoryFlowIKBackend CreateBackendDelegate(GameObject actor);

		public delegate bool CaptureCustomPosesDelegate(GameObject actor, out StoryFlowIKTargetPose pelvis, out StoryFlowIKTargetPose leftHand, out StoryFlowIKTargetPose rightHand, out StoryFlowIKTargetPose leftFoot, out StoryFlowIKTargetPose rightFoot);

		public static CreateBackendDelegate CreateBackendOverwrite;

		public static CaptureCustomPosesDelegate CaptureCustomPosesOverwrite;

		public static IStoryFlowIKBackend CreateBackend(GameObject actor)
		{
			if (CreateBackendOverwrite == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => CreateBackendOverwrite(actor), 
			};
		}

		public static bool TryCaptureCustomPoses(GameObject actor, out StoryFlowIKTargetPose pelvis, out StoryFlowIKTargetPose leftHand, out StoryFlowIKTargetPose rightHand, out StoryFlowIKTargetPose leftFoot, out StoryFlowIKTargetPose rightFoot)
		{
			switch ((CaptureCustomPosesOverwrite == null) ? 0 : 1)
			{
			default:
				return CaptureCustomPosesOverwrite(actor, out pelvis, out leftHand, out rightHand, out leftFoot, out rightFoot);
			case 0:
				pelvis = (leftHand = (rightHand = (leftFoot = (rightFoot = default))));
				return (byte)(0) != 0;
			}
		}
	}
}
