namespace VGame.AutoTest
{
	public readonly struct ReplayContext(RecordedEvent evt, int index, float gameTime, float stuckSeconds, int attemptCount, ReplayPhase phase)
	{
		public readonly RecordedEvent Event = evt;

		public readonly int Index = index;

		public readonly float GameTime = gameTime;

		public readonly float StuckSeconds = stuckSeconds;

		public readonly int AttemptCount = attemptCount;

		public readonly ReplayPhase Phase = phase;

		public string Action
		{
			get
			{
				if (Event?.Payload == null || !Event.Payload.TryGetValue("action", out var value))
				{
					return null;
				}
				return value?.ToString();
			}
		}

		public string TargetPath
		{
			get
			{
				if (Event?.Payload == null || !Event.Payload.TryGetValue("target", out var value))
				{
					return null;
				}
				return value?.ToString();
			}
		}
	}
}
