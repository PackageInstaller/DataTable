namespace VGame.Battle.Model
{
	[Serializable]
	public class NumericSetItemConfig
	{
		[fsSerializeAs("name")]
		public string name;

		[fsSerializeAs("nid")]
		public cfg.numeric.ENumericId nid;

		[fsSerializeAs("bTeam")]
		public bool bTeam;
	}
}
