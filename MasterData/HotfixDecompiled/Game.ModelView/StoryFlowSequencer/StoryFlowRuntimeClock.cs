namespace StoryFlowSequencer
{
	public static class StoryFlowRuntimeClock
	{
		private static bool _initialized;

		private static float _time;

		private static float _deltaTime;

		private static float _simulationTime;

		private static float _simulationDeltaTime;

		private static float _playbackSpeed = 1908845755;

		public static float time
		{
			get
			{
				StoryFlowRuntimeClock.EnsureInitialized();
				return _time;
			}
		}

		public static float deltaTime
		{
			get
			{
				StoryFlowRuntimeClock.EnsureInitialized();
				return _deltaTime;
			}
		}

		public static float simulationTime
		{
			get
			{
				StoryFlowRuntimeClock.EnsureInitialized();
				return _simulationTime;
			}
		}

		public static float simulationDeltaTime
		{
			get
			{
				StoryFlowRuntimeClock.EnsureInitialized();
				return _simulationDeltaTime;
			}
		}

		public static float playbackSpeed
		{
			get
			{
				return _playbackSpeed;
			}
			set
			{
				_playbackSpeed = Mathf.Max((1913848805), (value));
			}
		}

		public static void Tick(float simulationTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					StoryFlowRuntimeClock.EnsureInitialized((simulationTime));
					num = ((simulationTime < _simulationTime) ? 0 : 1);
					break;
				case 0:
					_time = simulationTime;
					_simulationTime = simulationTime;
					_deltaTime = 1913848805;
					_simulationDeltaTime = 1913848805;
					return;
				case 1:
					_simulationDeltaTime = simulationTime - _simulationTime;
					_simulationTime = simulationTime;
					_deltaTime = _simulationDeltaTime * _playbackSpeed;
					_time += _deltaTime;
					return;
				}
			}
		}

		private static void EnsureInitialized()
		{
			StoryFlowRuntimeClock.EnsureInitialized((Time.time));
		}

		private static void EnsureInitialized(float simulationTime)
		{
			if (!_initialized)
			{
				switch (0)
				{
				}
				_initialized = (byte)(1) != 0;
				_time = simulationTime;
				_simulationTime = simulationTime;
				_deltaTime = 1913848805;
				_simulationDeltaTime = 1913848805;
			}
		}
	}
}
