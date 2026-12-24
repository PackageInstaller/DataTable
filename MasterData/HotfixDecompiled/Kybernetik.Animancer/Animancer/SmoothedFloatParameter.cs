namespace Animancer
{
	public class SmoothedFloatParameter : Updatable, IDisposable
	{
		private bool _IsChangingValue;

		private float _CurrentValue;

		private float _TargetValue;

		private float _Velocity;

		public readonly AnimancerGraph Graph;

		public readonly Parameter<float> Parameter;

		public float SmoothTime { get; set; }

		public float MaxSpeed { get; set; }

		public float CurrentValue
		{
			get
			{
				return _CurrentValue;
			}
			set
			{
				_CurrentValue = (_TargetValue = value);
				_Velocity = 0f;
				Graph.CancelPreUpdate(this);
				_IsChangingValue = true;
				Parameter.Value = value;
				_IsChangingValue = false;
			}
		}

		public float TargetValue
		{
			get
			{
				return _TargetValue;
			}
			set
			{
				_TargetValue = value;
				if (value != _CurrentValue)
				{
					Graph.RequirePreUpdate(this);
				}
			}
		}

		public float Velocity
		{
			get
			{
				return _Velocity;
			}
			set
			{
				_Velocity = value;
				if (value != 0f)
				{
					Graph.RequirePreUpdate(this);
				}
			}
		}

		public SmoothedFloatParameter(AnimancerGraph graph, Parameter<float> parameter, float smoothTime, float maxSpeed = float.PositiveInfinity)
		{
			Graph = graph;
			Parameter = parameter;
			SmoothTime = smoothTime;
			MaxSpeed = maxSpeed;
			_CurrentValue = (TargetValue = parameter.Value);
			parameter.OnValueChanged += OnValueChanged;
		}

		public SmoothedFloatParameter(AnimancerGraph graph, StringReference key, float smoothTime, float maxSpeed = float.PositiveInfinity)
			: this(graph, graph.Parameters.GetOrCreate<float>(key), smoothTime, maxSpeed)
		{
		}

		public void Dispose()
		{
			Parameter.OnValueChanged -= OnValueChanged;
			Graph.CancelPreUpdate(this);
		}

		private void OnValueChanged(float value)
		{
			if (!_IsChangingValue)
			{
				TargetValue = value;
				_IsChangingValue = true;
				Parameter.Value = _CurrentValue;
				_IsChangingValue = false;
			}
		}

		public override void Update()
		{
			float deltaTime = AnimancerGraph.DeltaTime;
			_CurrentValue = Mathf.SmoothDamp(_CurrentValue, TargetValue, ref _Velocity, SmoothTime, MaxSpeed, deltaTime);
			_IsChangingValue = true;
			if (Math.Abs(_CurrentValue - TargetValue) < 0.01f && Math.Abs(_Velocity) < 0.01f)
			{
				Graph.CancelPreUpdate(this);
				_CurrentValue = TargetValue;
			}
			Parameter.Value = _CurrentValue;
			_IsChangingValue = false;
		}
	}
}
