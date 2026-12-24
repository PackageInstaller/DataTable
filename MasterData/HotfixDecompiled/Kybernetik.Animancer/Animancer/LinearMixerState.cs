namespace Animancer
{
	public class LinearMixerState : MixerState<float>, ICopyable<LinearMixerState>
	{
		private bool _ExtrapolateSpeed = true;

		private NodeParameter<float> _ParameterBinding;

		public bool ExtrapolateSpeed
		{
			get
			{
				return _ExtrapolateSpeed;
			}
			set
			{
				if (_ExtrapolateSpeed == value)
				{
					return;
				}
				_ExtrapolateSpeed = value;
				if (!_Playable.IsValid())
				{
					return;
				}
				float num = Speed;
				int childCount = ChildCount;
				if (value && childCount > 0)
				{
					float threshold = GetThreshold(childCount - 1);
					if (Parameter > threshold)
					{
						num *= Parameter / threshold;
					}
				}
				_Playable.SetSpeed(num);
			}
		}

		public float MinThreshold => GetThreshold(0);

		public float MaxThreshold => GetThreshold(ChildCount - 1);

		public override float NormalizedParameter
		{
			get
			{
				return AnimancerUtilities.InverseLerpUnclamped(MinThreshold, MaxThreshold, Parameter);
			}
			set
			{
				Parameter = Mathf.LerpUnclamped(MinThreshold, MaxThreshold, value);
			}
		}

		public StringReference ParameterName
		{
			get
			{
				return _ParameterBinding.Key;
			}
			set
			{
				if (_ParameterBinding.SetKeyCheckNeedsInitialize(value))
				{
					_ParameterBinding.Initialize(this, (float parameter) =>
					{
						Parameter = parameter;
					});
				}
			}
		}

		public override string GetParameterError(float value)
		{
			if (!value.IsFinite())
			{
				return "must not be NaN or Infinity";
			}
			return null;
		}

		public override void SetGraph(AnimancerGraph graph)
		{
			if (Graph != graph)
			{
				_ParameterBinding.UnBindIfInitialized();
				base.SetGraph(graph);
				_ParameterBinding.BindIfInitialized();
			}
		}

		public override void Destroy()
		{
			base.Destroy();
			_ParameterBinding.UnBindIfInitialized();
		}

		public override AnimancerState Clone(CloneContext context)
		{
			LinearMixerState linearMixerState = new LinearMixerState();
			linearMixerState.CopyFrom(this, context);
			return linearMixerState;
		}

		public sealed override void CopyFrom(MixerState<float> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(LinearMixerState copyFrom, CloneContext context)
		{
			_ExtrapolateSpeed = copyFrom._ExtrapolateSpeed;
			ParameterName = copyFrom.ParameterName;
			base.CopyFrom(copyFrom, context);
		}

		public void AssertThresholdsSorted()
		{
			if (!HasThresholds)
			{
				throw new InvalidOperationException("Thresholds have not been initialized");
			}
			float num = float.NegativeInfinity;
			int childCount = ChildCount;
			for (int i = 0; i < childCount; i++)
			{
				if (ChildStates[i] != null)
				{
					float threshold = GetThreshold(i);
					if (!(threshold > num))
					{
						throw new ArgumentException(((threshold == num) ? "Mixer has multiple identical thresholds." : "Mixer has thresholds out of order.") + " They must be sorted from lowest to highest with no equal values.\n" + this.GetDescription());
					}
					num = threshold;
				}
			}
		}

		protected override void ForceRecalculateWeights()
		{
			int childCount = ChildCount;
			int num;
			AnimancerState child;
			float parameter;
			float num2;
			AnimancerState animancerState;
			float threshold;
			if (childCount != 0)
			{
				num = 0;
				child = ChildStates[num];
				parameter = Parameter;
				num2 = GetThreshold(num);
				if (parameter <= num2)
				{
					DisableRemainingStates(num);
					if (num2 >= 0f)
					{
						Playable.SetChildWeight(child, 1f);
						goto IL_00ff;
					}
				}
				else
				{
					while (++num < childCount)
					{
						animancerState = ChildStates[num];
						threshold = GetThreshold(num);
						if (!(parameter > num2) || !(parameter <= threshold))
						{
							Playable.SetChildWeight(child, 0f);
							child = animancerState;
							num2 = threshold;
							continue;
						}
						goto IL_0076;
					}
				}
				Playable.SetChildWeight(child, 1f);
				if (ExtrapolateSpeed)
				{
					_Playable.SetSpeed(Speed * (parameter / num2));
				}
				return;
			}
			goto IL_00ff;
			IL_00ff:
			if (ExtrapolateSpeed && _Playable.IsValid())
			{
				_Playable.SetSpeed(Speed);
			}
			return;
			IL_0076:
			float num3 = (parameter - num2) / (threshold - num2);
			Playable.SetChildWeight(child, 1f - num3);
			Playable.SetChildWeight(animancerState, num3);
			DisableRemainingStates(num);
			goto IL_00ff;
		}

		public LinearMixerState AssignLinearThresholds(float min = 0f, float max = 1f)
		{
			int childCount = ChildCount;
			float[] array = new float[childCount];
			float num = (max - min) / (float)(childCount - 1);
			for (int i = 0; i < childCount; i++)
			{
				array[i] = ((i < childCount - 1) ? (min + (float)i * num) : max);
			}
			SetThresholds(array);
			return this;
		}

		protected override void AppendDetails(StringBuilder text, string separator)
		{
			text.AppendField(separator, "ExtrapolateSpeed", ExtrapolateSpeed);
			base.AppendDetails(text, separator);
		}

		public override void GetParameters(List<StateParameterDetails> parameters)
		{
			parameters.Add(new StateParameterDetails("Parameter", ParameterName, AnimatorControllerParameterType.Float, Parameter));
		}

		public override void SetParameters(List<StateParameterDetails> parameters)
		{
			StateParameterDetails stateParameterDetails = parameters[0];
			ParameterName = stateParameterDetails.name;
			Parameter = (float)stateParameterDetails.value;
		}
	}
}
