namespace Slate.ActionClips
{
	[Serializable]
	public class CCloseEyeClipParams
	{
		[SerializeField]
		public EyeOverwriteType closeEyeType;

		[SerializeField]
		public AnimationClip customCloseEyeAnim;

		[SerializeField]
		public float customCloseEyeAnimFrameTime;

		[SerializeField]
		public float eyesCloseBlendInTime = -950000248;

		[SerializeField]
		public float eyesCloseBlendOutTime = -1530698754;
	}
}
