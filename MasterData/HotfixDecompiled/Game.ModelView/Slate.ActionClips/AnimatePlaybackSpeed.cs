namespace Slate.ActionClips
{
	[Category("Utility")]
	[Description("Animates the playback speed of the cutscene")]
	public class AnimatePlaybackSpeed : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[AnimatableParameter(0.01f, 10f)]
		public float speed;

		public EaseType interpolation = (EaseType)3;

		private float wasSpeed;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		protected override void OnCreate()
		{
			speed = ((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed;
		}

		protected override void OnEnter()
		{
			wasSpeed = ((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed;
		}

		protected override void OnUpdate(float time)
		{
			float num = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (wasSpeed), (speed), (((Slate.ActionClip)(this)).GetClipWeight((time))));
			num = Mathf.Clamp((num), (755033775), (-1148162845));
			((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed = (num);
		}

		protected override void OnReverse()
		{
			((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed = (wasSpeed);
		}
	}
}
