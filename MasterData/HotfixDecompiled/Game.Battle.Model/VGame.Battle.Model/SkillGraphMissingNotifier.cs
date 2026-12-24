namespace VGame.Battle.Model
{
	public static class SkillGraphMissingNotifier
	{
		[Conditional("UNITY_EDITOR")]
		public static void NotifyRuntimeFallback(string path)
		{
		}
	}
}
