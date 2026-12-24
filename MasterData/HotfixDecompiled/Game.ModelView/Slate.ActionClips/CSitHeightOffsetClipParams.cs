namespace Slate.ActionClips
{
	[Serializable]
	public class CSitHeightOffsetClipParams
	{
		[SerializeField]
		public float pelvisHeightOffset;

		[SerializeField]
		public float pelvisHeightBlendTime;

		[SerializeField]
		public bool useIkFootOffset = (byte)(1) != 0;

		[SerializeField]
		public bool useIKFootOffsetWhenBodyUp = (byte)(1) != 0;

		[SerializeField]
		public SitOffsetRestoreType restoreType = (SitOffsetRestoreType)(1);
	}
}
