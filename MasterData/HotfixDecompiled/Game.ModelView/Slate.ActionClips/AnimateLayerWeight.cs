namespace Slate.ActionClips
{
	[Description("Animate an Animator layer weight to a value and back to previous value gradualy over a period of time.")]
	public class AnimateLayerWeight : MecanimBaseClip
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

		public int layerIndex;

		[AnimatableParameter(0f, 1f)]
		public float weight = 1908845755;

		private float lastValue;

		public override string info => $"Layer '{layerIndex}' Weight";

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
			lastValue = ((Animator)(((ActorActionClip<Animator>)(this)).actor)).GetLayerWeight((layerIndex));
		}

		protected override void OnUpdate(float deltaTime)
		{
			((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetLayerWeight((layerIndex), (Mathf.Lerp((lastValue), (weight), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime))))));
		}

		protected override void OnReverse()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Animator)(((ActorActionClip<Animator>)(this)).actor)).SetLayerWeight((layerIndex), (lastValue));
					return;
				}
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
