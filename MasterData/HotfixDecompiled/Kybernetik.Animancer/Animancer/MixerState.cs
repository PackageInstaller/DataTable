namespace Animancer
{
	public abstract class MixerState<TParameter> : ManualMixerState, ICopyable<MixerState<TParameter>>
	{
		private TParameter[] _Thresholds = Array.Empty<TParameter>();

		private TParameter _Parameter;

		public bool HasThresholds => _Thresholds.Length >= ChildCount;

		public TParameter Parameter
		{
			get
			{
				return _Parameter;
			}
			set
			{
				_Parameter = value;
				SetWeightsDirty();
			}
		}

		public abstract TParameter NormalizedParameter { get; set; }

		public bool WeightsAreDirty { get; private set; }

		public override double RawTime
		{
			get
			{
				if (_Playable.IsValid())
				{
					RecalculateWeights();
				}
				return base.RawTime;
			}
		}

		public override float Length
		{
			get
			{
				if (_Playable.IsValid())
				{
					RecalculateWeights();
				}
				return base.Length;
			}
		}

		public override Vector3 AverageVelocity
		{
			get
			{
				if (_Playable.IsValid())
				{
					RecalculateWeights();
				}
				return base.AverageVelocity;
			}
		}

		public TParameter GetThreshold(int index)
		{
			return _Thresholds[index];
		}

		public void SetThreshold(int index, TParameter threshold)
		{
			_Thresholds[index] = threshold;
			OnThresholdsChanged();
		}

		public void SetThresholds(params TParameter[] thresholds)
		{
			if (thresholds.Length < ChildCount)
			{
				throw new ArgumentOutOfRangeException("thresholds", $"Threshold count ({thresholds.Length}) must not be less than child count ({ChildCount}).");
			}
			_Thresholds = thresholds;
			OnThresholdsChanged();
		}

		public bool ValidateThresholdCount()
		{
			if (_Thresholds.Length >= ChildCount)
			{
				return false;
			}
			_Thresholds = new TParameter[ChildCapacity];
			return true;
		}

		public virtual void OnThresholdsChanged()
		{
			SetWeightsDirty();
		}

		public void CalculateThresholds(Func<AnimancerState, TParameter> calculate)
		{
			ValidateThresholdCount();
			for (int num = ChildCount - 1; num >= 0; num--)
			{
				_Thresholds[num] = calculate(GetChild(num));
			}
			OnThresholdsChanged();
		}

		public override void RecreatePlayable()
		{
			base.RecreatePlayable();
			SetWeightsDirty();
		}

		public abstract string GetParameterError(TParameter parameter);

		public void SetWeightsDirty()
		{
			if (!WeightsAreDirty)
			{
				WeightsAreDirty = true;
				Graph?.RequirePreUpdate(this);
			}
		}

		public bool RecalculateWeights()
		{
			if (!WeightsAreDirty)
			{
				return false;
			}
			ForceRecalculateWeights();
			WeightsAreDirty = false;
			return true;
		}

		protected virtual void ForceRecalculateWeights()
		{
		}

		protected override void OnSetIsPlaying()
		{
			base.OnSetIsPlaying();
			if (WeightsAreDirty || SynchronizedChildCount > 0)
			{
				Graph?.RequirePreUpdate(this);
			}
		}

		protected override void CreatePlayable(out Playable playable)
		{
			base.CreatePlayable(out playable);
			RecalculateWeights();
		}

		public override void Update()
		{
			RecalculateWeights();
			base.Update();
		}

		protected override void OnChildCapacityChanged()
		{
			Array.Resize(ref _Thresholds, ChildCapacity);
			OnThresholdsChanged();
		}

		public void Add(AnimancerState state, TParameter threshold)
		{
			Add(state);
			SetThreshold(state.Index, threshold);
		}

		public ClipState Add(AnimationClip clip, TParameter threshold)
		{
			ClipState clipState = Add(clip);
			SetThreshold(clipState.Index, threshold);
			return clipState;
		}

		public AnimancerState Add(ITransition transition, TParameter threshold)
		{
			AnimancerState animancerState = Add(transition);
			SetThreshold(animancerState.Index, threshold);
			return animancerState;
		}

		public AnimancerState Add(object child, TParameter threshold)
		{
			if (child is AnimationClip clip)
			{
				return Add(clip, threshold);
			}
			if (child is ITransition transition)
			{
				return Add(transition, threshold);
			}
			if (child is AnimancerState animancerState)
			{
				Add(animancerState, threshold);
				return animancerState;
			}
			throw new ArgumentException($"Unable to add '{AnimancerUtilities.ToStringOrNull(child)}' as child of '{this}'.");
		}

		public sealed override void CopyFrom(ManualMixerState copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(MixerState<TParameter> copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			int childCount = copyFrom.ChildCount;
			if (copyFrom._Thresholds != null)
			{
				if (_Thresholds == null || _Thresholds.Length != childCount)
				{
					_Thresholds = new TParameter[childCount];
				}
				int length = Math.Min(childCount, copyFrom._Thresholds.Length);
				Array.Copy(copyFrom._Thresholds, _Thresholds, length);
			}
			Parameter = copyFrom.Parameter;
		}

		public override string GetDisplayKey(AnimancerState state)
		{
			return $"[{state.Index}] {_Thresholds[state.Index]}";
		}

		protected override void AppendDetails(StringBuilder text, string separator)
		{
			text.Append(separator).Append("Parameter: ");
			AppendParameter(text, Parameter);
			text.Append(separator).Append("Thresholds: ");
			int num = Math.Min(ChildCapacity, _Thresholds.Length);
			for (int i = 0; i < num; i++)
			{
				if (i > 0)
				{
					text.Append(", ");
				}
				AppendParameter(text, _Thresholds[i]);
			}
			base.AppendDetails(text, separator);
		}

		public virtual void AppendParameter(StringBuilder description, TParameter parameter)
		{
			description.Append(parameter);
		}
	}
}
