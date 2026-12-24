namespace YIUIFramework
{
	[Serializable]
	public class RedDotConfigData
	{
		[OdinSerialize]
		public int Key { get; set; }

		[OdinSerialize]
		public List<int> ParentList { get; set; } = new List<int>();

		public int Style { get; set; }

		public int Priority { get; set; }

		[OdinSerialize]
		public bool SwitchTips { get; set; } = true;
	}
}
