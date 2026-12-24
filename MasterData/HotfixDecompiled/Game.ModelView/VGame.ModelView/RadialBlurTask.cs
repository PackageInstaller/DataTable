namespace VGame.ModelView
{
	public struct RadialBlurTask
	{
		public bool radialBlurEnable;

		public bool radialBlurIntensityEnable;

		public bool radialBlurCenterEnable;

		public bool radialBlurSampleCountEnable;

		public bool radialBlurCharacterMaskEnable;

		public float radialBlurIntensity;

		public Vector2 radialBlurCenter;

		public int radialBlurSampleCount;

		public Ease curve;

		public bool enabled;

		public float duration;

		public float totalTime;
	}
}
