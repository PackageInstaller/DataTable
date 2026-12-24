namespace VGame.SGSR2
{
	[CreateAssetMenu(menuName = "VGame/SGSR2/3-Pass CS Options", fileName = "SGSR2CSOptions")]
	public sealed class SGSR2CSOptions : ScriptableObject
	{
		[Tooltip("Enable pixel-lock accumulation for thin feature preservation.")]
		public bool enablePixelLock;

		[Tooltip("Stopped-motion history rejection A/B mode. Changing this option resets history.")]
		public SGSR2CSStoppedHistoryMode stoppedHistory = SGSR2CSStoppedHistoryMode.TightBoxClip;

		[Tooltip("Edge-history motion/color rejection A/B mode. Changing this option resets history.")]
		public SGSR2CSEdgeHistoryMode edgeHistory;

		[Tooltip("Run the optional RCAS sharpening pass after upscaling.")]
		public bool enableSharpening = true;

		[Tooltip("RCAS sharpening strength.")]
		[Range(1f, 1.5f)]
		public float sharpness = 1.12f;

		[Tooltip("Use the faster 5-tap reconstruction kernel instead of 9-tap.")]
		public bool use5Tap;

		[Tooltip("Detect hard camera cuts and reset temporal history.")]
		public bool detectCameraCuts = true;

		[Tooltip("Enable sub-pixel camera jitter for temporal reconstruction.")]
		public bool enableJitter = true;
	}
}
