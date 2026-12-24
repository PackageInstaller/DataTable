namespace CriWare.CriTimeline.Atom
{
	public abstract class CriAtomClipBase : PlayableAsset, ITimelineClipAsset
	{
		public bool stopWithoutRelease;

		public bool muted;

		public bool ignoreBlend;

		public bool loopWithinClip;

		public bool stopAtClipEnd = true;

		[SerializeField]
		[HideInInspector]
		private double clipDuration;

		public ClipCaps clipCaps => ClipCaps.Looping | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

		public override double duration
		{
			get
			{
				if (!(clipDuration > 0.0))
				{
					return 2.0;
				}
				return clipDuration;
			}
		}

		public abstract string CueName { get; }

		public abstract string AcbPath { get; }

		public abstract string AwbPath { get; }

		public void SetClipDuration(double clipDuration)
		{
			this.clipDuration = clipDuration;
		}

		public abstract CriAtomExAcb GetAcb();

		public abstract void SetCueFromAtomSource(CriAtomSourceBase atomSource);
	}
}
