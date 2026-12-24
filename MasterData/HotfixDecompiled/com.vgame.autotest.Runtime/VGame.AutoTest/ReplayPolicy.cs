namespace VGame.AutoTest
{
	[Serializable]
	public class ReplayPolicy
	{
		[JsonProperty("retryInterval", NullValueHandling = NullValueHandling.Ignore)]
		public float? RetryInterval;

		[JsonProperty("retryMaxDuration", NullValueHandling = NullValueHandling.Ignore)]
		public float? RetryMaxDuration;

		[JsonProperty("peekAheadDelay", NullValueHandling = NullValueHandling.Ignore)]
		public float? PeekAheadDelay;

		[JsonProperty("sceneWaitTimeout", NullValueHandling = NullValueHandling.Ignore)]
		public float? SceneWaitTimeout;

		[JsonProperty("verifyWindow", NullValueHandling = NullValueHandling.Ignore)]
		public float? VerifyWindow;

		public ReplayPolicy MergedWith(ReplayPolicy over)
		{
			if (over == null)
			{
				return this;
			}
			return new ReplayPolicy
			{
				RetryInterval = (over.RetryInterval ?? RetryInterval),
				RetryMaxDuration = (over.RetryMaxDuration ?? RetryMaxDuration),
				PeekAheadDelay = (over.PeekAheadDelay ?? PeekAheadDelay),
				SceneWaitTimeout = (over.SceneWaitTimeout ?? SceneWaitTimeout),
				VerifyWindow = (over.VerifyWindow ?? VerifyWindow)
			};
		}
	}
}
