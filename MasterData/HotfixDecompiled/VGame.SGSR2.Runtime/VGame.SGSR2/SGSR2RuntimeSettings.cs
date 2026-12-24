namespace VGame.SGSR2
{
	[CreateAssetMenu(menuName = "VGame/SGSR2/Runtime Settings", fileName = "SGSR2RuntimeSettings")]
	public sealed class SGSR2RuntimeSettings : ScriptableObject
	{
		public SGSR2Mode mode;

		[Range(0f, 1f)]
		public float minLerpContribution = 0.3f;

		public bool detectCameraCuts = true;

		public bool enableJitter = true;

		public bool use5Tap = true;

		public bool computeThinFeature;

		public bool enablePixelLock;

		public bool enableSharpening = true;

		[Range(1f, 1.5f)]
		public float sharpness = 1.12f;

		public bool csUse5Tap;

		public SGSR2CSStoppedHistoryMode csStoppedHistory = SGSR2CSStoppedHistoryMode.TightBoxClip;

		public SGSR2CSEdgeHistoryMode csEdgeHistory;

		public bool csDetectCameraCuts = true;

		public bool csEnableJitter = true;
	}
}
