namespace VGame.SGSR2
{
	[CreateAssetMenu(menuName = "VGame/SGSR2/2-Pass FS Options", fileName = "SGSR2Options")]
	public sealed class SGSR2Options : ScriptableObject
	{
		[Tooltip("Minimum current-frame contribution during temporal accumulation.")]
		[Range(0f, 1f)]
		public float minLerpContribution = 0.3f;

		[Tooltip("Detect hard camera cuts and reset temporal history.")]
		public bool detectCameraCuts = true;

		[Tooltip("Enable sub-pixel camera jitter for temporal reconstruction.")]
		public bool enableJitter = true;

		[Tooltip("Use the faster 5-tap reconstruction kernel instead of 9-tap.")]
		public bool use5Tap = true;

		[Tooltip("Apply extra processing for thin features such as hair and fine lines.")]
		public bool computeThinFeature;
	}
}
