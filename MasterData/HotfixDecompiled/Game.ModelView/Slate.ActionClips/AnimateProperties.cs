namespace Slate.ActionClips
{
	[Description("Animate any number of properties on any component of the actor, or within it's hierarchy.\nYou can use the clip's Blend In/Out to optionally smooth blend from current property values over to the keyframed ones and back.")]
	[Attachable(new System.Type[]
	{
		typeof(ActorActionTrack),
		typeof(DirectorActionTrack)
	})]
	public class AnimateProperties : ActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -2146324607;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[SerializeField]
		protected string _name;

		public EaseType interpolation = (EaseType)3;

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
						return ((Slate.AnimationDataCollection)(((Slate.ActionClip)(this)).animationData)).isValid;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((Slate.ActionClip)(this)).animationData != null) ? 2 : 0);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _name;
					case 1:
						num = (string.IsNullOrEmpty(_name) ? 3 : 2);
						continue;
					case 3:
						return ((Slate.ActionClip)(this)).animationData.ToString();
					}
					if (((Slate.ActionClip)(this)).isValid)
					{
						num = 1;
						continue;
					}
					return "No Properties Added";
				}
			}
		}

		public override object animatedParametersTarget => ((Slate.ActionClip)(this)).actor;

		public override EaseType animatedParametersInterpolation => interpolation;

		public override bool useWeightInParameters => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
