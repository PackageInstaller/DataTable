namespace Slate.ActionClips
{
	[Category("Environment")]
	[Name("子弹时间")]
	[Description("Animate the time scale. Can be used to create slow motion effects as well.")]
	public class AnimateTimeScale : DirectorActionClip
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

		[AnimatableParameter(0.001f, 10f)]
		public float timeScale;

		public EaseType interpolation = (EaseType)3;

		private float wasScale;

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

		public override string info => "子弹时间";

		protected override void OnCreate()
		{
			timeScale = Time.timeScale;
		}

		protected override void OnEnter()
		{
			wasScale = Time.timeScale;
		}

		protected override void OnUpdate(float time)
		{
			Time.timeScale = (Mathf.Clamp((Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (wasScale), (timeScale), (((Slate.ActionClip)(this)).GetClipWeight((time))))), (755033775), (-1148162845)));
		}

		protected override void OnReverse()
		{
			Time.timeScale = (wasScale);
		}
	}
}
