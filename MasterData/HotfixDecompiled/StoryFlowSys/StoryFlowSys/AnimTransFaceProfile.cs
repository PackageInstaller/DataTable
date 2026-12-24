namespace StoryFlowSys
{
	[CreateAssetMenu(menuName = "StoryFlowSys/AnimTrans Face Profile", fileName = "AnimTransFaceProfile")]
	public class AnimTransFaceProfile : ScriptableObject
	{
		public AnimationClip eyebrowMaskAnimClip;

		public AnimationClip eyesMaskAnimClip;

		public AnimationClip mouthMaskAnimClip;

		public AnimationClip blankFaceAnimClip;

		public AnimationClip faceBSLayerMask;

		public AnimationClip faceBoneLayerMask;

		public AnimationClip faceBSBoneBlankClip;

		public AnimationClip defaultCloseEyeClip;

		public AnimationClip defaultCloseEyeHalfClip;

		public StoryFlowSysEyeBlinkProfile eyeBlinkProfile;
	}
}
