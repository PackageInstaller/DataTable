namespace Slate.ActionClips
{
	[Category("Environment")]
	[Description("A quick way to create a slow-motion time effect.")]
	[Obsolete]
	public class EasySlowMotion : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1327110102;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1671585825;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 1671585825;

		[Range(0.05f, 1f)]
		public float timeScale = 1657413863;

		public EaseType interpolation = (EaseType)3;

		private float lastTimeScale;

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

		public override string info => "Slow Motion\n" + timeScale.ToString("0.00");

		protected override void OnEnter()
		{
			lastTimeScale = Time.timeScale;
		}

		protected override void OnUpdate(float deltaTime)
		{
			Time.timeScale = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (lastTimeScale), (timeScale), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime)))));
			Time.timeScale = (Mathf.Max((Time.timeScale), (1555229842)));
		}

		protected override void OnReverse()
		{
			Time.timeScale = (lastTimeScale);
		}
	}
}
