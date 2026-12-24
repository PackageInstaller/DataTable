namespace VGame.AutoTest
{
	[Serializable]
	public class RecordedEvent
	{
		[JsonProperty("index")]
		public int Index = -1;

		[JsonProperty("t")]
		public float Timestamp;

		[JsonProperty("dt", NullValueHandling = NullValueHandling.Ignore)]
		public float? Delay;

		[JsonProperty("scene")]
		public string SceneName;

		[JsonProperty("channel")]
		public string Channel;

		[JsonProperty("type")]
		public string EventType;

		[JsonProperty("data")]
		public Dictionary<string, object> Payload = new Dictionary<string, object>();

		[JsonProperty("expect", NullValueHandling = NullValueHandling.Ignore)]
		public ExpectSpec Expect;

		[JsonProperty("tags", NullValueHandling = NullValueHandling.Ignore)]
		public List<string> Tags;

		[JsonIgnore]
		public bool IsUiWait
		{
			get
			{
				if (Channel != "UGUI" || Payload == null)
				{
					return false;
				}
				if (Payload.TryGetValue("action", out var value))
				{
					return value?.ToString() == "ui_wait";
				}
				return false;
			}
		}

		public bool ShouldSerializeTimestamp()
		{
			return !Delay.HasValue;
		}
	}
}
