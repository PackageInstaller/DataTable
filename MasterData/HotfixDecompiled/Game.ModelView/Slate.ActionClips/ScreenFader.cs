namespace Slate.ActionClips
{
	[Category("Rendering")]
	[Description("An alternative way to fade the screen. Fade out/in can also be done through the Camera Shot clip in the Camera Track, but with this clip, more effects can be achieved.")]
	public class ScreenFader : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 454113491;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 1908845755;

		[AnimatableParameter(0f, 1f)]
		public float fade = 1908845755;

		[AnimatableParameter("Color")]
		public Color outColor = Color.black;

		public EaseType interpolation = (EaseType)3;

		private Color lastColor;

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

		protected override void OnEnter()
		{
			lastColor = DirectorGUI.lastFadeColor;
		}

		protected override void OnUpdate(float deltaTime)
		{
			Color color = outColor;
			color.a = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (1913848805), (1908845755), (ExprUtility.Multiply((((Slate.ActionClip)(this)).GetClipWeight((deltaTime))), (fade))));
			DirectorGUI.UpdateFade((color));
		}

		protected override void OnReverse()
		{
			DirectorGUI.UpdateFade((lastColor));
		}
	}
}
