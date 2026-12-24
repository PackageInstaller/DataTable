namespace StoryFlowSys
{
	[CreateAssetMenu]
	public class AnimTransPlayableConfig : ScriptableObject
	{
		public RuntimeAnimatorController playingOverrideControllerTemplate;

		public RuntimeAnimatorController staticOverrideControllerTemplate;

		public AnimMirrorTable mirrorTable;

		public AvatarMask rightHandMask;

		public AvatarMask leftHandMask;

		public AvatarMask eyebrowBoneMask;

		public AvatarMask eyesBoneMask;

		public AvatarMask mouthBoneMask;

		public BlendShapeCompositionConfig blendShapeCompositionConfig;

		public AnimTransFaceProfile oldFaceProfile;

		public AnimTransFaceProfile newFaceProfile;

		public AvatarMask defaultBreathMask;

		public AvatarMask noHandBreathMask;

		public AvatarMask faceBodyPartitionMask;

		public AvatarMask bodyBoneMask;

		public AnimationClip defaultStandIdleClip;

		public AnimationClip defaultSitIdleClip;

		public AnimTransFaceProfile GetFaceProfile(FaceBindingVersion version)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((version == (FaceBindingVersion)(1)) ? 0 : 3);
					break;
				case 0:
					return oldFaceProfile;
				case 2:
					return newFaceProfile;
				case 3:
					if (version == (FaceBindingVersion)2)
					{
						num = 2;
						break;
					}
					return null;
				}
			}
		}
	}
}
