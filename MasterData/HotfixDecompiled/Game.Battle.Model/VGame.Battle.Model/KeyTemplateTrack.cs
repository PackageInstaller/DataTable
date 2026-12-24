namespace VGame.Battle.Model
{
	[Serializable]
	public class KeyTemplateTrack
	{
		[fsSerializeAs("actor")]
		public string actor = "subject";

		[fsSerializeAs("keys")]
		public string keys = "";

		[fsSerializeAs("inputMode")]
		public string inputMode = "normal";
	}
}
