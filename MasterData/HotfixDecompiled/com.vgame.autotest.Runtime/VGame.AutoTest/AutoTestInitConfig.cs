namespace VGame.AutoTest
{
	[Serializable]
	public class AutoTestInitConfig
	{
		[JsonProperty("enabled")]
		public int Enabled;

		[JsonProperty("speed")]
		public float Speed = 1f;

		[JsonProperty("servers")]
		public List<string> Servers = new List<string>();

		[JsonProperty("loginToReplayDelay")]
		public float LoginToReplayDelay = 5f;

		[JsonProperty("cases")]
		public List<string> Cases = new List<string>();

		[JsonProperty("qqAutoLogin")]
		public int QqAutoLogin;

		[JsonProperty("qqOpenId")]
		public string QqOpenId = "";

		[JsonProperty("qqToken")]
		public string QqToken = "";

		[JsonProperty("qqChannelId")]
		public int QqChannelId = 2;

		[JsonIgnore]
		public bool IsEnabled => Enabled == 1;

		[JsonIgnore]
		public bool IsQQAutoLoginEnabled => QqAutoLogin == 1;

		public int[] ParseServerZoneIds()
		{
			List<int> list = new List<int>();
			if (Servers != null)
			{
				foreach (string server in Servers)
				{
					if (!string.IsNullOrWhiteSpace(server))
					{
						string text = server.Trim();
						int num = text.IndexOf('_');
						if (int.TryParse((num >= 0) ? text.Substring(0, num) : text, out var result))
						{
							list.Add(result);
						}
					}
				}
			}
			return list.ToArray();
		}
	}
}
