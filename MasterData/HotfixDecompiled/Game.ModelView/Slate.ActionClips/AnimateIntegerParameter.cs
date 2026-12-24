namespace Slate.ActionClips
{
	[Description("Animate an integer Animator parameter to a value and back to previous value gradualy over a period of time.")]
	public class AnimateIntegerParameter : MecanimBaseClip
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
		public int value;

		private int lastValue;

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((MecanimBaseClip)(this)).HasParameter((string)(parameterName));
					case 0:
						return (byte)(0) != 0;
					}
					num = ((!((MecanimBaseClip)(this)).isValid) ? 0 : 2);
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
			lastValue = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).GetInteger((string)(parameterName));
		}

		protected override void OnUpdate(float deltaTime)
		{
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetInteger((string)(parameterName), ((int)Mathf.Lerp((lastValue), (value), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))))));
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
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetInteger((string)(parameterName), (lastValue));
					return;
				}
				num = 1;
			}
		}
	}
}
