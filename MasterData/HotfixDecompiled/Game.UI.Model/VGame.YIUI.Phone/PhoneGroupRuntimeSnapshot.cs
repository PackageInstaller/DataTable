namespace VGame.YIUI.Phone
{
	public sealed class PhoneGroupRuntimeSnapshot
	{
		public readonly Dictionary<int, List<int>> StaticMembers = new Dictionary<int, List<int>>();

		public readonly Dictionary<int, List<int>> DynamicMembers = new Dictionary<int, List<int>>();

		public readonly Dictionary<int, List<int>> TeamGroupSnapshot = new Dictionary<int, List<int>>();
	}
}
