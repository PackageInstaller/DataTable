namespace Slate
{
	[Serializable]
	public class TagAliasMapping
	{
		[Tooltip("抽象Tag，例如 好感度1组")]
		public string abstractTag;

		[Tooltip("实际Tag，例如 BodyType163")]
		public string actualTag;
	}
}
