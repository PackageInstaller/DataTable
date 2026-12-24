namespace Animancer
{
	[Serializable]
	public class ClipTransition : Transition<ClipState>, IMotion, IAnimationClipCollection, ICopyable<ClipTransition>
	{
		public const string ClipFieldName = "_Clip";

		[Tooltip("The animation to play")]
		[SerializeField]
		private AnimationClip _Clip;

		[Tooltip("• Enabled = use FadeMode.FromStart and restart at this time.\n• Disabled = use FadeMode.FixedSpeed and continue from the current time if already playing.\n• x = Normalized, s = Seconds, f = Frames")]
		[SerializeField]
		private float _NormalizedStartTime = float.NaN;

		public AnimationClip Clip
		{
			get
			{
				return _Clip;
			}
			set
			{
				_Clip = value;
			}
		}

		public override UnityEngine.Object MainObject => _Clip;

		public override float NormalizedStartTime
		{
			get
			{
				return _NormalizedStartTime;
			}
			set
			{
				_NormalizedStartTime = value;
			}
		}

		public override FadeMode FadeMode
		{
			get
			{
				if (!float.IsNaN(_NormalizedStartTime))
				{
					return FadeMode.FromStart;
				}
				return FadeMode.FixedSpeed;
			}
		}

		public virtual float Length
		{
			get
			{
				if (!IsValid)
				{
					return 0f;
				}
				float normalizedEndTime = Events.NormalizedEndTime;
				normalizedEndTime = ((!float.IsNaN(normalizedEndTime)) ? normalizedEndTime : AnimancerEvent.Sequence.GetDefaultNormalizedEndTime(Speed));
				float num = ((!float.IsNaN(_NormalizedStartTime)) ? _NormalizedStartTime : AnimancerEvent.Sequence.GetDefaultNormalizedStartTime(Speed));
				return _Clip.length * (normalizedEndTime - num);
			}
		}

		public override bool IsValid
		{
			get
			{
				if (_Clip != null)
				{
					return !_Clip.legacy;
				}
				return false;
			}
		}

		public override bool IsLooping
		{
			get
			{
				if (_Clip != null)
				{
					return _Clip.isLooping;
				}
				return false;
			}
		}

		public override float MaximumDuration
		{
			get
			{
				if (!(_Clip != null))
				{
					return 0f;
				}
				return _Clip.length;
			}
		}

		public virtual float AverageAngularSpeed
		{
			get
			{
				if (!(_Clip != null))
				{
					return 0f;
				}
				return _Clip.averageAngularSpeed;
			}
		}

		public virtual Vector3 AverageVelocity
		{
			get
			{
				if (!(_Clip != null))
				{
					return default;
				}
				return _Clip.averageSpeed;
			}
		}

		public override ClipState CreateState()
		{
			return State = new ClipState(_Clip);
		}

		public override void Apply(AnimancerState state)
		{
			Transition<ClipState>.ApplyNormalizedStartTime(state, _NormalizedStartTime);
			base.Apply(state);
		}

		public virtual void GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			clips.Gather(_Clip);
		}

		public override Transition<ClipState> Clone(CloneContext context)
		{
			return new ClipTransition();
		}

		public sealed override void CopyFrom(Transition<ClipState> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(ClipTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_Clip = null;
				_NormalizedStartTime = float.NaN;
			}
			else
			{
				_Clip = copyFrom._Clip;
				_NormalizedStartTime = copyFrom._NormalizedStartTime;
			}
		}

		[TryCreateTransition]
		public static ITransitionDetailed TryCreateTransition(UnityEngine.Object target)
		{
			if (target is AnimationClip clip)
			{
				return new ClipTransition
				{
					Clip = clip
				};
			}
			return null;
		}
	}
}
