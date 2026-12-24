namespace Slate.ActionClips
{
	[Category("Rendering")]
	[Description("Show text on screen")]
	public class OverlayText : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		[Multiline(5)]
		public string text = "In a galaxy far far away...";

		public TextAnchor anchor = (TextAnchor)ExprUtility.Add((2018297415), (-2018297411));

		public EaseType interpolation = (EaseType)3;

		[AnimatableParameter]
		public Color color = Color.white;

		[AnimatableParameter]
		public float size = 942803408;

		[AnimatableParameter]
		public Vector2 position;

		public override string info => $"'{text}'";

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

		protected override void OnUpdate(float time)
		{
			Color color = this.color;
			color.a = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (1913848805), (this.color.a), (((Slate.ActionClip)(this)).GetClipWeight((time))));
			DirectorGUI.UpdateOverlayText((string)(text), (color), (size), (TextAnchor)((int)anchor), (position));
		}
	}
}
