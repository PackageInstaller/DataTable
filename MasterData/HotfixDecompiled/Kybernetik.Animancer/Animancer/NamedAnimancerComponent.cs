namespace Animancer
{
	[AddComponentMenu("Animancer/Named Animancer Component")]
	public class NamedAnimancerComponent : AnimancerComponent
	{
		[Tooltip("If true, the 'Default Animation' will be automatically played by OnEnable")]
		[SerializeField]
		private bool _PlayAutomatically = true;

		[Tooltip("Animations in this array will be automatically registered by Awake as states that can be retrieved using their name")]
		[SerializeField]
		private AnimationClip[] _Animations;

		public ref bool PlayAutomatically => ref _PlayAutomatically;

		public AnimationClip[] Animations
		{
			get
			{
				return _Animations;
			}
			set
			{
				_Animations = value;
				States.CreateIfNew(value);
			}
		}

		public AnimationClip DefaultAnimation
		{
			get
			{
				if (!_Animations.IsNullOrEmpty())
				{
					return _Animations[0];
				}
				return null;
			}
			set
			{
				if (_Animations.IsNullOrEmpty())
				{
					_Animations = new AnimationClip[1] { value };
				}
				else
				{
					_Animations[0] = value;
				}
			}
		}

		protected virtual void Awake()
		{
			if (TryGetAnimator())
			{
				States.CreateIfNew(_Animations);
			}
		}

		protected override void OnEnable()
		{
			if (!TryGetAnimator())
			{
				return;
			}
			base.OnEnable();
			if (_PlayAutomatically && !_Animations.IsNullOrEmpty())
			{
				AnimationClip animationClip = _Animations[0];
				if (animationClip != null)
				{
					Play(animationClip);
				}
			}
		}

		public override object GetKey(AnimationClip clip)
		{
			return clip.name;
		}

		public override void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			base.GatherAnimationClips(clips);
			clips.Gather(_Animations);
		}
	}
}
