namespace VGame.AutoTest
{
	[Serializable]
	public class TestCaseData
	{
		[JsonProperty("version")]
		public string Version = "2.0";

		[JsonProperty("name")]
		public string Name;

		[JsonProperty("description")]
		public string Description = "";

		[JsonProperty("createdAt")]
		public string CreatedAt;

		[JsonProperty("durationSeconds")]
		public float DurationSeconds;

		[JsonProperty("startScene")]
		public string StartScene;

		[JsonProperty("totalEvents")]
		public int TotalEvents;

		[JsonProperty("events")]
		public List<RecordedEvent> Events = new List<RecordedEvent>();

		[JsonProperty("policy", NullValueHandling = NullValueHandling.Ignore)]
		public ReplayPolicySet Policy;
	}
}
