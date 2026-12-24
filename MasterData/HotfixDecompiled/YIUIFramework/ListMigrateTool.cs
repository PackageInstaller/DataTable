public static class ListMigrateTool
{
	public static void MigrateFromOdin<T>(List<T> source, List<T> target)
	{
		if (source != null && source.Count != 0)
		{
			target.Clear();
			target.AddRange(source);
		}
	}

	public static void RestoreToOdin<T>(List<T> source, List<T> target)
	{
		if (source != null && source.Count != 0)
		{
			target.Clear();
			target.AddRange(source);
		}
	}
}
