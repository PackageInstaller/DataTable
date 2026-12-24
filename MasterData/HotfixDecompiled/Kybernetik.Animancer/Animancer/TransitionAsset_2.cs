namespace Animancer
{
	public class TransitionAsset<TTransition> : TransitionAssetBase where TTransition : ITransitionDetailed
	{
		[SerializeReference]
		private TTransition _Transition;

		public TTransition Transition
		{
			get
			{
				return _Transition;
			}
			set
			{
				_Transition = value;
			}
		}

		public override bool IsValid => AnimancerUtilities.IsValid(_Transition);

		public override float FadeDuration => _Transition.FadeDuration;

		public override object Key => _Transition.Key;

		public override FadeMode FadeMode => _Transition.FadeMode;

		public bool HasTransition => _Transition != null;

		public override ITransitionDetailed GetTransition()
		{
			return _Transition;
		}

		[Conditional("UNITY_ASSERTIONS")]
		private void AssertTransition()
		{
			if (_Transition == null)
			{
				throw new NullReferenceException("'" + name + "' Transition is null. HasTransition can be used to check without triggering this error.");
			}
		}

		public override AnimancerState CreateState()
		{
			return _Transition.CreateState();
		}

		public override void Apply(AnimancerState state)
		{
			_Transition.Apply(state);
		}

		public override void GetAnimationClips(List<AnimationClip> clips)
		{
			clips.GatherFromSource(_Transition);
		}
	}
}
