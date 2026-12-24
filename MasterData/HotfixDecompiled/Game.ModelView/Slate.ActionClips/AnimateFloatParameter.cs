namespace Slate.ActionClips
{
	[Description("Animate a float Animator parameter to a value and back to previous value gradualy over a period of time.")]
	public class AnimateFloatParameter : MecanimBaseClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		public string parameterName;

		[AnimatableParameter]
		public float value = 1908845755;

		private float lastValue;

		public override bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((MecanimBaseClip)(this)).HasParameter((string)(parameterName));
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((MecanimBaseClip)(this)).isValid) ? 1 : 0);
				}
			}
		}

		public override string info => $"'{parameterName}' Parameter";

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
			lastValue = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).GetFloat((string)(parameterName));
		}

		protected override void OnUpdate(float deltaTime)
		{
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetFloat((string)(parameterName), (Mathf.Lerp((lastValue), (value), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))))));
		}

		protected override void OnReverse()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetFloat((string)(parameterName), (lastValue));
					return;
				}
				num = 1;
			}
		}
	}
}
