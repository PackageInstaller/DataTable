namespace Animancer
{
	public class SmoothedVector2Parameter : IDisposable
	{
		public readonly SmoothedFloatParameter X;

		public readonly SmoothedFloatParameter Y;

		public float SmoothTime
		{
			get
			{
				return X.SmoothTime;
			}
			set
			{
				X.CurrentValue = value;
				Y.CurrentValue = value;
			}
		}

		public float MaxSpeed
		{
			get
			{
				return X.MaxSpeed;
			}
			set
			{
				X.MaxSpeed = value;
				Y.MaxSpeed = value;
			}
		}

		public Vector2 CurrentValue
		{
			get
			{
				return new Vector2(X.CurrentValue, Y.CurrentValue);
			}
			set
			{
				X.CurrentValue = value.x;
				Y.CurrentValue = value.y;
			}
		}

		public Vector2 TargetValue
		{
			get
			{
				return new Vector2(X.TargetValue, Y.TargetValue);
			}
			set
			{
				X.TargetValue = value.x;
				Y.TargetValue = value.y;
			}
		}

		public Vector2 Velocity
		{
			get
			{
				return new Vector2(X.Velocity, Y.Velocity);
			}
			set
			{
				X.Velocity = value.x;
				Y.Velocity = value.y;
			}
		}

		public SmoothedVector2Parameter(SmoothedFloatParameter x, SmoothedFloatParameter y)
		{
			X = x;
			Y = y;
		}

		public SmoothedVector2Parameter(AnimancerGraph graph, StringReference keyX, StringReference keyY, float smoothTime, float maxSpeed = float.PositiveInfinity)
		{
			X = new SmoothedFloatParameter(graph, keyX, smoothTime, maxSpeed);
			Y = new SmoothedFloatParameter(graph, keyY, smoothTime, maxSpeed);
		}

		public void Dispose()
		{
			X.Dispose();
			Y.Dispose();
		}
	}
}
