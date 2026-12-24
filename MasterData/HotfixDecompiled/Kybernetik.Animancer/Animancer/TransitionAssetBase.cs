namespace Animancer
{
	public abstract class TransitionAssetBase : ScriptableObject, ITransition, IHasKey, IPolymorphic, ITransitionDetailed, IWrapper, IAnimationClipSource
	{
		public const string TransitionField = "_Transition";

		object IWrapper.WrappedObject
		{
			get
			{
				if (!(this != null))
				{
					return null;
				}
				return GetTransition();
			}
		}

		public virtual float FadeDuration => GetTransition().FadeDuration;

		public virtual object Key => GetTransition().Key;

		public virtual FadeMode FadeMode => GetTransition().FadeMode;

		public virtual bool IsValid
		{
			get
			{
				if (this != null)
				{
					return AnimancerUtilities.IsValid(GetTransition());
				}
				return false;
			}
		}

		public bool IsLooping => GetTransition().IsLooping;

		public float NormalizedStartTime
		{
			get
			{
				return GetTransition().NormalizedStartTime;
			}
			set
			{
				GetTransition().NormalizedStartTime = value;
			}
		}

		public float MaximumDuration => GetTransition().MaximumDuration;

		public float Speed
		{
			get
			{
				return GetTransition().Speed;
			}
			set
			{
				GetTransition().Speed = value;
			}
		}

		public abstract ITransitionDetailed GetTransition();

		public virtual AnimancerState CreateState()
		{
			return GetTransition().CreateState();
		}

		public virtual void Apply(AnimancerState state)
		{
			GetTransition().Apply(state);
		}

		public virtual void GetAnimationClips(List<AnimationClip> clips)
		{
			clips.GatherFromSource(GetTransition());
		}
	}
}
