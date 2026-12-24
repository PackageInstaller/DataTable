namespace Animancer
{
	[Serializable]
	public class TransitionAssetReference : IAnimationClipSource, ICopyable<TransitionAssetReference>, IPolymorphic, ITransitionDetailed, ITransition, IHasKey, IWrapper
	{
		[SerializeField]
		private TransitionAssetBase _Asset;

		public ref TransitionAssetBase Asset => ref _Asset;

		object IWrapper.WrappedObject => _Asset;

		public virtual bool IsValid => AnimancerUtilities.IsValid(_Asset);

		public virtual float FadeDuration
		{
			get
			{
				if (!(_Asset != null))
				{
					return 0f;
				}
				return _Asset.FadeDuration;
			}
		}

		public virtual object Key
		{
			get
			{
				if (!(_Asset != null))
				{
					return null;
				}
				return _Asset.Key;
			}
		}

		public virtual FadeMode FadeMode
		{
			get
			{
				if (!(_Asset != null))
				{
					return FadeMode.FixedSpeed;
				}
				return _Asset.FadeMode;
			}
		}

		public bool IsLooping
		{
			get
			{
				if (_Asset != null)
				{
					return _Asset.IsLooping;
				}
				return false;
			}
		}

		public float NormalizedStartTime
		{
			get
			{
				if (!(_Asset != null))
				{
					return float.NaN;
				}
				return _Asset.NormalizedStartTime;
			}
			set
			{
				_Asset.NormalizedStartTime = value;
			}
		}

		public float MaximumDuration
		{
			get
			{
				if (!(_Asset != null))
				{
					return 0f;
				}
				return _Asset.MaximumDuration;
			}
		}

		public float Speed
		{
			get
			{
				if (!(_Asset != null))
				{
					return 1f;
				}
				return _Asset.Speed;
			}
			set
			{
				_Asset.Speed = value;
			}
		}

		public TransitionAssetReference()
		{
		}

		public TransitionAssetReference(TransitionAssetBase asset)
		{
			_Asset = asset;
		}

		public virtual AnimancerState CreateState()
		{
			return _Asset.CreateState();
		}

		public virtual void Apply(AnimancerState state)
		{
			_Asset.Apply(state);
		}

		public virtual void GetAnimationClips(List<AnimationClip> clips)
		{
			clips.GatherFromSource(_Asset);
		}

		public void CopyFrom(TransitionAssetReference copyFrom, CloneContext context)
		{
			if (copyFrom == null)
			{
				_Asset = null;
			}
			else
			{
				_Asset = copyFrom._Asset;
			}
		}

		public override string ToString()
		{
			return string.Format("{0}({1})", "TransitionAssetReference", _Asset);
		}
	}
}
