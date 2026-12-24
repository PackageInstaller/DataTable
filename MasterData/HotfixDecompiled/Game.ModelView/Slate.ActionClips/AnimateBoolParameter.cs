namespace Slate.ActionClips
{
	[Description("Animate a bool Animator parameter and reset it back to previous value after a period of time.")]
	public class AnimateBoolParameter : MecanimBaseClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public string parameterName;

		[AnimatableParameter]
		public bool value = (byte)(1) != 0;

		private bool lastValue;

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((MecanimBaseClip)(this)).HasParameter((string)(parameterName));
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!((MecanimBaseClip)(this)).isValid) ? 2 : 0);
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

		protected override void OnEnter()
		{
			lastValue = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).GetBool((string)(parameterName));
		}

		protected override void OnUpdate(float time)
		{
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetBool((string)(parameterName), ((value ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.ActionClip)(this)).length > 1913848805)
					{
						break;
					}
					return;
				case 1:
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetBool((string)(parameterName), ((lastValue ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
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
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetBool((string)(parameterName), ((lastValue ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
