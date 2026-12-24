namespace VGame.AutoTest
{
	[Serializable]
	public class ReplayPolicySet
	{
		[JsonProperty("base", NullValueHandling = NullValueHandling.Ignore)]
		public ReplayPolicy Base;

		[JsonProperty("byAction", NullValueHandling = NullValueHandling.Ignore)]
		public Dictionary<string, ReplayPolicy> ByAction;

		[JsonProperty("byTag", NullValueHandling = NullValueHandling.Ignore)]
		public Dictionary<string, ReplayPolicy> ByTag;

		public ReplayPolicy Resolve(RecordedEvent evt)
		{
			ReplayPolicy replayPolicy = Base;
			if (evt != null && ByAction != null && ByAction.Count > 0 && evt.Payload != null && evt.Payload.TryGetValue("action", out var value))
			{
				string text = value?.ToString();
				if (!string.IsNullOrEmpty(text) && ByAction.TryGetValue(text, out var value2))
				{
					replayPolicy = ((replayPolicy == null) ? value2 : replayPolicy.MergedWith(value2));
				}
			}
			if (evt?.Tags != null && ByTag != null && ByTag.Count > 0)
			{
				for (int i = 0; i < evt.Tags.Count; i++)
				{
					string text2 = evt.Tags[i];
					if (!string.IsNullOrEmpty(text2) && ByTag.TryGetValue(text2, out var value3))
					{
						replayPolicy = ((replayPolicy == null) ? value3 : replayPolicy.MergedWith(value3));
						break;
					}
				}
			}
			return replayPolicy;
		}
	}
}
