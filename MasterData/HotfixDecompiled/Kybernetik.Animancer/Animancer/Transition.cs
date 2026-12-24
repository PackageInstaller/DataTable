namespace Animancer
{
	[Serializable]
	public abstract class Transition<TState> : IPolymorphic, ITransition<TState>, ITransition, IHasKey, ITransitionDetailed, ITransitionWithEvents, IHasEvents, ICopyable<Transition<TState>>, ICloneable<Transition<TState>> where TState : AnimancerState
	{
		[Tooltip("The amount of time the transition will take, e.g:\n• 0s = Instant\n• 0.25s = quarter of a second (Default)\n• 0.25x = quarter of the animation length\n• x = Normalized, s = Seconds, f = Frames\n• Middle Click = reset to default value")]
		[SerializeField]
		private float _FadeDuration = AnimancerGraph.DefaultFadeDuration;

		[SerializeField]
		[Tooltip("How fast the animation will play, e.g:\n• 0x = paused\n• 1x = normal speed\n• -2x = double speed backwards\n• Disabled = continue at current speed\n• Middle Click = reset to default value")]
		private float _Speed = 1f;

		[Tooltip("Events which will be triggered as the animation plays")]
		[SerializeField]
		private AnimancerEvent.Sequence.Serializable _Events;

		private TState _State;

		public float FadeDuration
		{
			get
			{
				return _FadeDuration;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "FadeDuration must not be negative");
				}
				_FadeDuration = value;
			}
		}

		public float Speed
		{
			get
			{
				return _Speed;
			}
			set
			{
				_Speed = value;
			}
		}

		public virtual bool IsLooping => false;

		public virtual float NormalizedStartTime
		{
			get
			{
				return float.NaN;
			}
			set
			{
			}
		}

		public abstract float MaximumDuration { get; }

		public virtual AnimancerEvent.Sequence Events
		{
			get
			{
				return (_Events ?? (_Events = new AnimancerEvent.Sequence.Serializable())).Events;
			}
			set
			{
				(_Events ?? (_Events = new AnimancerEvent.Sequence.Serializable())).Events = value;
			}
		}

		public ref AnimancerEvent.Sequence.Serializable SerializedEvents => ref _Events;

		public AnimancerState BaseState { get; private set; }

		public TState State
		{
			get
			{
				return _State ?? (_State = (TState)BaseState);
			}
			protected set
			{
				BaseState = (_State = value);
			}
		}

		public virtual bool IsValid => true;

		public virtual object Key => this;

		public virtual FadeMode FadeMode => FadeMode.FixedSpeed;

		public virtual UnityEngine.Object MainObject { get; }

		public virtual string Name
		{
			get
			{
				UnityEngine.Object mainObject = MainObject;
				if (!(mainObject != null))
				{
					return null;
				}
				return mainObject.name;
			}
		}

		public abstract TState CreateState();

		AnimancerState ITransition.CreateState()
		{
			return CreateAndInitializeState();
		}

		public TState CreateAndInitializeState()
		{
			TState val = (State = CreateState());
			val.SharedEvents = _Events;
			return val;
		}

		public virtual void Apply(AnimancerState state)
		{
			if (_State != state)
			{
				_State = null;
				BaseState = state;
			}
			if (!float.IsNaN(_Speed))
			{
				state.Speed = _Speed;
			}
		}

		public static void ApplyNormalizedStartTime(AnimancerState state, float normalizedStartTime)
		{
			if (!float.IsNaN(normalizedStartTime))
			{
				state.NormalizedTime = normalizedStartTime;
			}
			else if (state.Weight == 0f)
			{
				state.NormalizedTime = AnimancerEvent.Sequence.GetDefaultNormalizedStartTime(state.Speed);
			}
		}

		public override string ToString()
		{
			string fullName = GetType().FullName;
			string name = Name;
			if (name != null)
			{
				return name + " (" + fullName + ")";
			}
			return fullName;
		}

		public abstract Transition<TState> Clone(CloneContext context);

		public virtual void CopyFrom(Transition<TState> copyFrom, CloneContext context)
		{
			if (copyFrom == null)
			{
				_FadeDuration = AnimancerGraph.DefaultFadeDuration;
				_Events = null;
				_Speed = 1f;
			}
			else
			{
				_FadeDuration = copyFrom._FadeDuration;
				_Speed = copyFrom._Speed;
				_Events = copyFrom._Events.Clone();
			}
		}
	}
}
