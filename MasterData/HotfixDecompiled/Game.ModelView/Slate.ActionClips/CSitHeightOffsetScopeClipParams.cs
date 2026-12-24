namespace Slate.ActionClips
{
	[Serializable]
	public class CSitHeightOffsetScopeClipParams
	{
		[SerializeField]
		public float pelvisHeightOffset;

		[SerializeField]
		public float pelvisHeightEnterBlendTime;

		[SerializeField]
		public float pelvisHeightExitBlendTime;

		[SerializeField]
		public bool useIkFootOffset = (byte)(1) != 0;

		[SerializeField]
		public bool useIKFootOffsetWhenBodyUp = (byte)(1) != 0;
	}
}
