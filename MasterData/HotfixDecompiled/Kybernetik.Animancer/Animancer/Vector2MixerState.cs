namespace Animancer
{
	public abstract class Vector2MixerState : MixerState<Vector2>, ICopyable<Vector2MixerState>
	{
		private NodeParameter<float> _ParameterBindingX;

		private NodeParameter<float> _ParameterBindingY;

		public float ParameterX
		{
			get
			{
				return Parameter.x;
			}
			set
			{
				Parameter = new Vector2(value, Parameter.y);
			}
		}

		public float ParameterY
		{
			get
			{
				return Parameter.y;
			}
			set
			{
				Parameter = new Vector2(Parameter.x, value);
			}
		}

		public StringReference ParameterNameX
		{
			get
			{
				return _ParameterBindingX.Key;
			}
			set
			{
				if (_ParameterBindingX.SetKeyCheckNeedsInitialize(value))
				{
					_ParameterBindingX.Initialize(this, (float parameter) =>
					{
						ParameterX = parameter;
					});
				}
			}
		}

		public StringReference ParameterNameY
		{
			get
			{
				return _ParameterBindingY.Key;
			}
			set
			{
				if (_ParameterBindingY.SetKeyCheckNeedsInitialize(value))
				{
					_ParameterBindingY.Initialize(this, (float parameter) =>
					{
						ParameterY = parameter;
					});
				}
			}
		}

		public override Vector2 NormalizedParameter
		{
			get
			{
				GetThresholdBounds(out var min, out var max);
				Vector2 parameter = Parameter;
				return new Vector2(AnimancerUtilities.InverseLerpUnclamped(min.x, max.x, parameter.x), AnimancerUtilities.InverseLerpUnclamped(min.y, max.y, parameter.y));
			}
			set
			{
				GetThresholdBounds(out var min, out var max);
				Parameter = new Vector2(Mathf.LerpUnclamped(min.x, max.x, value.x), Mathf.LerpUnclamped(min.y, max.y, value.y));
			}
		}

		public override void SetGraph(AnimancerGraph graph)
		{
			if (Graph != graph)
			{
				_ParameterBindingX.UnBindIfInitialized();
				_ParameterBindingY.UnBindIfInitialized();
				base.SetGraph(graph);
				_ParameterBindingX.BindIfInitialized();
				_ParameterBindingY.BindIfInitialized();
			}
		}

		public override void Destroy()
		{
			base.Destroy();
			_ParameterBindingX.UnBindIfInitialized();
			_ParameterBindingY.UnBindIfInitialized();
		}

		public sealed override void CopyFrom(MixerState<Vector2> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(Vector2MixerState copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			ParameterNameX = copyFrom.ParameterNameX;
			ParameterNameY = copyFrom.ParameterNameY;
		}

		public void GetThresholdBounds(out Vector2 min, out Vector2 max)
		{
			int num = ChildCount - 1;
			min = (max = GetThreshold(num));
			for (num--; num >= 0; num--)
			{
				Vector2 threshold = GetThreshold(num);
				if (min.x > threshold.x)
				{
					min.x = threshold.x;
				}
				if (min.y > threshold.y)
				{
					min.y = threshold.y;
				}
				if (max.x < threshold.x)
				{
					max.x = threshold.x;
				}
				if (max.y < threshold.y)
				{
					max.y = threshold.y;
				}
			}
		}

		public override string GetParameterError(Vector2 value)
		{
			if (!value.IsFinite())
			{
				return "value.x and value.y must not be NaN or Infinity";
			}
			return null;
		}

		public override void AppendParameter(StringBuilder text, Vector2 parameter)
		{
			text.Append('(').Append(parameter.x).Append(", ")
				.Append(parameter.y)
				.Append(')');
		}

		public override void GetParameters(List<StateParameterDetails> parameters)
		{
			parameters.Add(new StateParameterDetails("Parameter X", ParameterNameX, AnimatorControllerParameterType.Float, ParameterX));
			parameters.Add(new StateParameterDetails("Parameter Y", ParameterNameY, AnimatorControllerParameterType.Float, ParameterY));
		}

		public override void SetParameters(List<StateParameterDetails> parameters)
		{
			StateParameterDetails stateParameterDetails = parameters[0];
			ParameterNameX = stateParameterDetails.name;
			ParameterX = (float)stateParameterDetails.value;
			stateParameterDetails = parameters[1];
			ParameterNameY = stateParameterDetails.name;
			ParameterY = (float)stateParameterDetails.value;
		}
	}
}
